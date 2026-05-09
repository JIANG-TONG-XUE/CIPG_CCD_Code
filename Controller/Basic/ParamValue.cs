using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller
{

    public enum LifeTime
    {
        Singleton,
        Transient,
        ThreadLocal
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
    public class ProcessHandlerAttribute : ProcessControllerAttribute
    {
        public ProcessHandlerAttribute() { }

        public ProcessHandlerAttribute(string name, string desc = "") : base(name, desc) { }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class BeanAttribute : Attribute
    {
        public string Name { set; get; }
        public Type Type { set; get; }
        public LifeTime LifeTime { set; get; }
    }
    public class ControllerAttribute : BeanAttribute { }
    public class ServiceAttribute : BeanAttribute { }


    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
    public class ParamAttribute : Attribute
    {

        /// <summary>
        /// the identified name of the param
        /// </summary>
        public string Identify { set; get; }

        /// <summary>
        /// param that mapped to
        /// </summary>
        public string Mapping { set; get; }

        /// <summary>
        /// datatype of the value
        /// </summary>
        public DataType ValueType { set; get; }

        /// <summary>
        /// expected value to read or value to be write
        /// </summary>
        public object DefaultValue { set; get; }

        /// <summary>
        /// param description
        /// </summary>
        public string Description { set; get; }

        public ParamAttribute(string identify, DataType type, object defaultValue, string mapping = "")
        {
            this.Identify = identify;
            this.Mapping = mapping;
            this.ValueType = type;
            this.DefaultValue = defaultValue;
        }
    }
    public class ParamValue
    {

        private static readonly string _valueSeperator = "&";
        private static readonly string[] _valueSplietor = new string[] { _valueSeperator };

        /// <summary>
        /// identification name the the param
        /// </summary>
        public string Identify { set; get; }

        /// <summary>
        /// the mapped resource of the param value
        ///
        /// 1. plc register address
        /// 2. formart of datetime
        /// </summary>
        public string Mapping { set; get; }

        /// <summary>
        /// the type of the param value
        /// </summary>
        public DataType DataType { private set; get; }

        /// <summary>
        /// the byte length of the dataType
        /// </summary>
        public int TypeSize { private set; get; }

        /// <summary>
        /// param value as string
        /// </summary>
        public string Value { set; get; }

        /// <summary>
        /// the size of the value
        ///
        /// default the length is 1
        /// if value is array, length is array size
        /// </summary>
        public int Length { private set; get; }

        #region constructors

        /// <summary>
        /// create with raw string value
        /// </summary>
        /// <param name="name"></param>
        /// <param name="rawVal">if value is array, items must seperated by char 127</param>
        /// <param name="type"></param>
        /// <param name="mapping"></param>
        public ParamValue(string name, string rawVal, DataType type, string mapping = "")
        {
            this.Identify = name;
            this.Mapping = mapping;
            this.DataType = type;
            this.TypeSize = GetTypeSizeByType(type);
            Val(ParserValues(rawVal, this.DataType));
            UpdateTypeSize(this.DataType);
        }

        public ParamValue(string name, object realVal, string mapping = "")
        {
            this.Identify = name;
            this.Mapping = mapping;
            this.DataType = ParserDataType(realVal.GetType());
            this.TypeSize = GetTypeSizeByType(this.DataType);
            Val(realVal);
            UpdateTypeSize(this.DataType);
        }

        public ParamValue(string name, object[] realVals, string mapping = "")
        {
            this.Identify = name;
            this.Mapping = mapping;
            this.DataType = ParserDataType(realVals[0].GetType());
            this.TypeSize = GetTypeSizeByType(this.DataType);
            Val(realVals);
            UpdateTypeSize(this.DataType);
        }

        public static implicit operator ParamModel(ParamValue value)
        {
            return new ParamModel()
            {
                Identify = value.Identify,
                Mapping = value.Mapping,
                DataType = value.DataType,
                Value = value.Value
            };
        }

        public static implicit operator ParamValue(ParamModel model)
        {
            return new ParamValue(model.Identify, rawVal: model.Value, model.DataType, model.Mapping);
        }

        public static ParamValue Param(string paramName, object rawValue)
        {
            return new ParamValue(paramName, rawValue);
        }

        public static ParamValue Param(string paramName, object rawValue, string mapping)
        {
            return new ParamValue(paramName, rawValue, mapping);
        }

        #endregion


        #region overrides

        public override bool Equals(object obj)
        {
            return obj is ParamValue model && this.Identify.Equals(model.Identify);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return Value;
        }

        #endregion


        #region generic value access

        /// <summary>
        /// get the real value of type T
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public virtual T Val<T>()
        {
            AssertEmpty(Value);
            var type = ParserDataType(typeof(T));
            AssertTypeEquel(type);
            return (T)ParserValues(this.Value, DataType)[0];
        }

        /// <summary>
        /// get the real value of type T at index
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="index"></param>
        /// <returns></returns>
        public virtual T Val<T>(int index)
        {
            AssertEmpty(Value);
            var dataType = ParserDataType(typeof(T));
            AssertTypeEquel(dataType);
            if (index >= Length)
            {
                throw new ArgumentException($"{index} is out of size {Length}");
            }
            return (T)ParserValues(this.Value, DataType)[index];
        }

        /// <summary>
        /// get real value array of type T
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public virtual T[] Vals<T>()
        {
            AssertEmpty(Value);
            var type = ParserDataType(typeof(T));
            AssertTypeEquel(type);
            var arr = ParserValues(this.Value, DataType);
            var vals = new T[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                vals[i] = (T)arr[i];
            }
            return vals;
        }

        /// <summary>
        /// set param values with raw string value
        /// </summary>
        /// <param name="rawVal">values must seperated by </param>
        public virtual void Val(string rawVal)
        {
            Val(ParserValues(rawVal, this.DataType));
        }

        /// <summary>
        /// set real values of the param
        /// </summary>
        /// <param name="realVals"></param>
        public virtual void Val(params object[] realVals)
        {
            this.Value = string.Empty;

            if (null == realVals)
            {
                this.Length = 0;
                return;
            }

            string strVals = string.Empty;
            for (int i = 0; i < realVals.Length; i++)
            {
                var strval = $"{realVals[i]}";
                if (string.IsNullOrEmpty(strval))
                {
                    throw new ArgumentException($"{this.Identify}:param value invalid");
                }

                strVals += $"{strval}{_valueSeperator}";
            }

            this.Value = strVals.Remove(strVals.Length - _valueSeperator.Length);
            this.Length = realVals.Length;
        }

        #endregion


        #region auto exchange methods

        public static implicit operator bool(ParamValue value)
        {
            return value.Val<bool>();
        }

        public static implicit operator bool[](ParamValue value)
        {
            return value.Vals<bool>();
        }

        public static implicit operator byte(ParamValue value)
        {
            return value.Val<byte>();
        }

        public static implicit operator byte[](ParamValue value)
        {
            return value.Vals<byte>();
        }

        public static implicit operator short(ParamValue value)
        {
            return value.Val<short>();
        }

        public static implicit operator short[](ParamValue value)
        {
            return value.Vals<short>();
        }

        public static implicit operator ushort(ParamValue value)
        {
            return value.Val<ushort>();
        }

        public static implicit operator ushort[](ParamValue value)
        {
            return value.Vals<ushort>();
        }

        public static implicit operator int(ParamValue value)
        {
            return value.Val<int>();
        }

        public static implicit operator int[](ParamValue value)
        {
            return value.Vals<int>();
        }

        public static implicit operator uint(ParamValue value)
        {
            return value.Val<uint>();
        }

        public static implicit operator uint[](ParamValue value)
        {
            return value.Vals<uint>();
        }

        public static implicit operator float(ParamValue value)
        {
            return value.Val<float>();
        }

        public static implicit operator float[](ParamValue value)
        {
            return value.Vals<float>();
        }

        public static implicit operator double(ParamValue value)
        {
            return value.Val<double>();
        }

        public static implicit operator double[](ParamValue value)
        {
            return value.Vals<double>();
        }

        public static implicit operator string(ParamValue value)
        {
            return value.Value;
        }

        public static implicit operator string[](ParamValue value)
        {
            return value.Vals<string>();
        }

        public static implicit operator DateTime(ParamValue value)
        {
            return value.Val<DateTime>();
        }

        public static implicit operator DateTime[](ParamValue value)
        {
            return value.Vals<DateTime>();
        }
        #endregion


        #region extend methods

        private void UpdateTypeSize(DataType type)
        {
            if (type == DataType.String)
            {
                if (string.IsNullOrEmpty(this.Value))
                {
                    this.TypeSize = 0;
                }
                else
                {
                    this.TypeSize = this.Value.Split(_valueSplietor, StringSplitOptions.RemoveEmptyEntries).Max(v => v.Length);
                }
            }
        }

        private void AssertEmpty(string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("param value is empty");
        }

        private void AssertTypeEquel(DataType dataType)
        {
            if (this.DataType != dataType)
                throw new ArgumentException($"data type mismatch, expected {this.DataType}");
        }

        private object[] ParserValues(string value, DataType type)
        {
            if (string.IsNullOrEmpty(value))
            {
                return new object[0];
            }

            string[] values = value.Split(_valueSplietor, StringSplitOptions.RemoveEmptyEntries);
            if (value.Length == 1)
            {
                var val = ParserValue(value, DataType);
                return new object[] { val };
            }
            else
            {
                object[] vals = new object[values.Length];
                for (int i = 0; i < vals.Length; i++)
                {
                    vals[i] = ParserValue(values[i], type);
                }
                return vals;
            }
        }

        private object ParserValue(string value, DataType type)
        {
            var result = true;
            object obj = null;
            if (type == DataType.Bool) {
                result = bool.TryParse(value, out bool val);
                obj = val;
            } else if (type == DataType.Byte) {
                result = byte.TryParse(value, out byte val);
                obj = val;
            } else if (type == DataType.Int16) {
                result = short.TryParse(value, out short val);
                obj = val;
            } else if (type == DataType.UInt16) {
                result = ushort.TryParse(value, out ushort val);
                obj = val;
            } else if (type == DataType.Int32) {
                result = int.TryParse(value, out int val);
                obj = val;
            } else if (type == DataType.UInt32) {
                result = uint.TryParse(value, out uint val);
                obj = val;
            } else if (type == DataType.Int64) {
                result = long.TryParse(value, out long val);
                obj = val;
            } else if (type == DataType.UInt64) {
                result = ulong.TryParse(value, out ulong val);
                obj = val;
            } else if (type == DataType.Single) {
                result = float.TryParse(value, out float val);
                obj = val;
            } else if (type == DataType.Double) {
                result = double.TryParse(value, out double val);
                obj = val;
            } else if (type == DataType.String) {
                result = true;
                obj = value;
            } else if (type == DataType.DateTime) {
                result = DateTime.TryParseExact(value, Mapping,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime val);
                obj = val;
            }
            else {
                result = false;
            }

            if (!result)
            {
                throw new ArgumentException($"{value} is not type of {type}");
            }

            return obj;
        }

        private DataType ParserDataType(Type type)
        {
            if (typeof(bool).IsAssignableFrom(type))
            {
                return DataType.Bool;
            }
            else if (typeof(byte).IsAssignableFrom(type) || typeof(char).IsAssignableFrom(type))
            {
                return DataType.Byte;
            }
            else if (typeof(short).IsAssignableFrom(type))
            {
                return DataType.Int16;
            }
            else if (typeof(ushort).IsAssignableFrom(type))
            {
                return DataType.UInt16;
            }
            else if (typeof(int).IsAssignableFrom(type) || type.IsEnum)
            {
                return DataType.Int32;
            }
            else if (typeof(uint).IsAssignableFrom(type))
            {
                return DataType.UInt32;
            }
            else if (typeof(long).IsAssignableFrom(type))
            {
                return DataType.Int64;
            }
            else if (typeof(ulong).IsAssignableFrom(type))
            {
                return DataType.UInt64;
            }
            else if (typeof(float).IsAssignableFrom(type))
            {
                return DataType.Single;
            }
            else if (typeof(double).IsAssignableFrom(type))
            {
                return DataType.Double;
            }
            else if (typeof(DateTime).IsAssignableFrom(type))
            {
                return DataType.DateTime;
            }
            else
            {
                return DataType.String;
            }
        }

        private int GetTypeSizeByType(DataType type)
        {
            switch (type)
            {
                case DataType.Int16:
                case DataType.UInt16:
                    return 2;
                case DataType.Int32:
                case DataType.UInt32:
                case DataType.Single:
                    return 4;
                case DataType.UInt64:
                case DataType.Int64:
                case DataType.Double:
                    return 8;
                case DataType.String:
                    return 128;
                case DataType.DateTime:
                    return 32;
                default:
                    return 1;
            }
        }

        #endregion

    }
}
