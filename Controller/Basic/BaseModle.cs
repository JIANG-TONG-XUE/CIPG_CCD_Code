using Lib.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace EvtApp.Controller
{
    public enum DriverStatus
    {
        NG = -1,
        Offline = 0,
        OK = 1
    }

    public abstract class BaseModel : IBaseModel
    {

        public BaseModel()
        {
            this.Initialize();
        }

        /// <summary>
        /// initialize the model such as the default value of properties
        ///
        /// the propety should be marked with DefaultValueAttribute
        /// </summary>
        protected virtual void Initialize()
        {
            PropertyInfo[] props = this.GetType().GetProperties();
            foreach (var prop in props)
            {
                var attr = prop.GetCustomAttribute<DefaultValueAttribute>();
                if (null != attr && null != prop.SetMethod)
                    prop.SetValue(this, attr.Value);
            }
        }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }

        public T Parser<T>(string json) where T : IBaseModel
        {
            return JsonConvert.DeserializeObject<T>(json);
        }
    }
    public static class IBaseModelExtenstion
    {

        public static string ToJson(this IBaseModel model)
        {
            return JsonConvert.SerializeObject(model);
        }

    }
    public abstract class ObserverModel : BaseModel, IBaseModel, INotifyPropertyChanged, IValidateModel
    {

        public event PropertyChangedEventHandler PropertyChanged;

        private Dictionary<string, string> Errors { get; }

        [JsonIgnore]
        [NotMapped]
        public virtual bool IsValidated
        {
            get
            {
                return Errors.Count == 0;
            }
        }

        [JsonIgnore]
        [NotMapped]
        public string Error { get; private set; }


        public ObserverModel()
        {
            Errors = new Dictionary<string, string>();
        }

        #region properties changed observer methods

        protected void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            RaisePropertyChanged(propertyName);
        }

        #endregion

        #region properties validate methods

        [JsonIgnore]
        public string this[string columnName]
        {
            get
            {
                var validateCtx = new ValidationContext(this, null, null);
                validateCtx.MemberName = columnName;
                var validateResults = new List<ValidationResult>();
                var result = Validator.TryValidateProperty(this.GetType().GetProperty(columnName).GetValue(this, null), validateCtx, validateResults);
                if (!result)
                {
                    var message = string.Join(Environment.NewLine, validateResults.Select(r => r.ErrorMessage).ToArray());
                    AddError(validateCtx.MemberName, message);
                    return message;
                }
                RemoveError(validateCtx.MemberName);
                return null;
            }
        }

        /// <summary>
        /// remove error by identify
        /// </summary>
        /// <param name="identify"></param>
        public void RemoveError(string identify)
        {
            Errors.Remove(identify);
            if (Errors.Count > 0)
            {
                Error = Errors.Values.Last();
            }
            else
            {
                Error = string.Empty;
            }
        }

        /// <summary>
        /// add error message of identify
        /// </summary>
        /// <param name="identify"></param>
        /// <param name="message"></param>
        public void AddError(string identify, string message)
        {
            if (!Errors.ContainsKey(identify))
            {
                Errors.Add(identify, message);
                Error = message;
            }
        }

        #endregion
    }

    public interface IDeviceDriver {
        string Name { get; }
        DriverType DriverType { get; }
        bool Connected { get; }
        
        void Connect();
        void Disconnect();
        void Initialize(IDriverModel model);
        void Dispose();
    }
    public abstract class DeviceDriver : IDeviceDriver
    {
        public static LogMgr Log = new LogMgr(LogType.Driver);
        public DriverType DriverType { protected set; get; }

        public IList<DriverHandler> Handlers { get; }
        public string Name { get; private set; }
        public bool Connected { set; get; }
        
        public DeviceDriver()
        {
            this.Handlers = new List<DriverHandler>();
        }
        public abstract void Connect();

        public abstract void Disconnect();

        public abstract void Dispose();

        public abstract void EmcStop();

        public virtual void Initialize(IDriverModel model) {

            this.Name = model.Identify;
            this.Handlers.Clear();

            foreach (var handlerMethod in this.GetType().GetMethods())
            {
                var handlerAttr = handlerMethod.GetCustomAttribute<DriverHandlerAttribute>();
                if (null == handlerAttr)
                {
                    continue;
                }

                var handlerName = handlerAttr.Identify ?? handlerMethod.Name;
                var handler = new DriverHandler(model.Identify, this, handlerName, handlerMethod);
                this.Handlers.Add(handler);
            }
        }
    }

    public class ParamModel: ObserverModel, IObserverModel
    {
        public string Identify { set; get; }
        public string Description { set; get; }
        public DataType DataType { set; get; }
        public string Value { set; get; }
        public string Mapping { set; get; }

        public ParamModel() { }

        public ParamModel(string identify, DataType type, object value, string mapping = "",string desc = "")
        {
            this.Identify = identify;
            this.DataType = type;
            this.Mapping = mapping;
            this.Value = (value is string) ? (string)value : $"{value}";
            this.Description = desc;
        }
        public override int GetHashCode() { return 0; }
        public override  bool Equals(object obj)
        {
            return obj is ParamModel model && Identify == model.Identify;
        }
    }

    public interface IDriverModel : IObserverModel
    {
        string Description { get; }
        string MetaInfo { get; }
        DriverType Type { get; }
        IDeviceDriver DeviceDriver { set; get; }
        ParamValue Param(string key);
    }

    public class DriverModel : IDriverModel
    {
        public string Identify { get; set; }
        public string Description { get; set; }

        public string MetaInfo { get; set; }

        public DriverType Type { get; set; }
        public ObserverModelList<ParamModel> Params { get; set; }
        public IDeviceDriver DeviceDriver { set; get; }
        public DriverStatus Status { get; set; }

        public DriverModel() { }

        public DriverModel(string identify, Type type, DriverType classify)
        {
            this.Identify = identify;
            this.MetaInfo = $"{type.Assembly}:{type.FullName}";
            this.Type = classify;
            this.Params = new ObserverModelList<ParamModel>();
        }

        public DriverModel(string identify, string driver, DriverType classify)
        {
            this.Identify = identify;
            this.MetaInfo = driver;
            this.Type = classify;
            this.Params = new ObserverModelList<ParamModel>();
        }

        public override string ToString()
        {
            return Identify;
        }

        public ParamValue Param(string key)
        {
            return Params.First(p => p.Identify.Equals(key));
        }

        public override int GetHashCode() { return 0; }
        public override  bool Equals(object obj)
        {
            return obj is DriverModel model && Identify == model.Identify;
        }
    }

    public interface IBaseModel { }

    public interface IObserverModel : IBaseModel
    {

        string Identify { set; get; }

    }

    public interface IValidateModel :IDataErrorInfo
    {

        bool IsValidated { get; }

    }

    public interface IObserverModelList<T> : IList<T>, IObserverModel, INotifyCollectionChanged where T : IObserverModel
    {

        T this[string name] { get; }

    }

    public class ObserverModelList<T> : ObservableCollection<T>, IObserverModelList<T> where T : IObserverModel
    {

        public string Identify { set; get; }

        public T this[string identify] => this.FirstOrDefault(t => !string.IsNullOrEmpty(identify) && t.Identify == identify);

        public ObserverModelList() : base() { }

        public ObserverModelList(IList<T> list) : base(list) { }

        public ObserverModelList(IEnumerable<T> collection) : base(collection) { }

    }
}