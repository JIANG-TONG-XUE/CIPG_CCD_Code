using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller
{
    public static class BeanSupport
    {

        /// <summary>
        /// create target Type object and copy source to target
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <returns></returns>
        public static T DeepCopy<T>(this object source)
        {
            return (T)DeepCopy(source, typeof(T));
        }

        

        private static object DeepCopy(this object source, Type targetType)
        {
            if (source is string || source.GetType().IsValueType)
                return source;

            object target = Activator.CreateInstance(targetType);
            FieldInfo[] fields = source.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
            foreach (var field in fields)
            {
                try
                {
                    object value = field.GetValue(source);
                    field.SetValue(target, DeepCopy(value, value.GetType()));
                }
                catch { }
            }

            return target;
        }


        /// <summary>
        /// copy source properties to target by property name
        /// be careful, this is not deep copy
        /// </summary>
        /// <typeparam name="D"></typeparam>
        /// <param name="source"></param>
        /// <param name="target"></param>
        /// <param name="excludes"></param>
        public static void Copy<S, T>(this S source, T target, params string[] excludes) where S : class where T : class
        {
            foreach (PropertyInfo tarProp in source.GetType().GetProperties())
            {
                if (excludes.Contains(tarProp.Name))
                    continue;
                PropertyInfo destProp = typeof(T).GetProperty(tarProp.Name);
                if (null == destProp)
                    continue;
                if (tarProp.PropertyType != destProp.PropertyType)
                    continue;
                if (null != destProp.SetMethod && null != tarProp.GetMethod)
                {
                    destProp.SetValue(target, tarProp.GetValue(source));
                }
            }
        }

        /// <summary>
        /// create target type object and copy source to target by property name
        /// target Type must have constructor with empty params
        /// !!! be careful, this is not deep copy
        /// </summary>
        /// <typeparam name="D"></typeparam>
        /// <param name="source"></param>
        /// <param name="excludes"></param>
        /// <returns></returns>
        public static T Copy<S, T>(this S source, params string[] excludes) where S : class where T : class
        {
            if (null == source)
            {
                return default(T);
            }

            var target = (T)Activator.CreateInstance(typeof(T));
            Copy(source, target, excludes);
            return target;
        }

        /// <summary>
        /// create dictionary and copy source object properties to it
        /// </summary>
        /// <param name="source"></param>
        /// <param name="excludes"></param>
        /// <returns></returns>
        public static IDictionary<string, object> ToDictionary(this object source, params string[] excludes)
        {
            var dict = new Dictionary<string, object>();
            foreach (PropertyInfo tarProp in source.GetType().GetProperties())
            {
                if (excludes.Contains(tarProp.Name))
                    continue;

                dict.Add(tarProp.Name, tarProp.GetValue(source));
            }
            return dict;
        }

        /// <summary>
        /// get the key value of the source object
        /// </summary>
        /// <param name="source"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static object Property(this object source, string key)
        {
            var prop = source.GetType().GetProperty(key);
            return prop.GetValue(key);
        }
    }
    public static class CollectionUtil
    {
        /// <summary>
        /// check is collection null or empty
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collect"></param>
        /// <returns></returns>
        public static bool IsNullOrEmpty<T>(this ICollection<T> collect)
        {
            return null == collect || collect.Count == 0;
        }

        private static ICollection<T> Duplicate<S, T>(this ICollection<S> sources, ICollection<T> targets) where S : class where T : class
        {
            foreach (S source in sources)
            {
                var target = source.Copy<S, T>();
                targets.Add(target);
            }
            return targets;
        }

        public static ICollection<T> Duplicate<S, T>(this ICollection<S> source) where S : class where T : class
        {
            List<T> list = new List<T>();
            return Duplicate(source, list);
        }

        public static void Adds<T>(this ICollection<T> soruce, IEnumerable<T> items)
        {
            foreach (var item in items)
            {
                soruce.Add(item);
            }
        }

        public static void Removes<T>(this ICollection<T> source, IEnumerable<T> items)
        {
            foreach (var item in items)
            {
                source.Remove(item);
            }
        }

        public static int Index<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        {
            int index = -1;
            for (int i = 0; i < source.Count(); i++)
            {
                if (predicate.Invoke(source.ElementAt(i)))
                {
                    index = i;
                    break;
                }
            }
            return index;
        }

        public static void Foreach<T>(this IEnumerable<T> source, Action<int, T> operate)
        {
            int index = -1;
            for (int i = 0; i < source.Count(); i++)
            {
                operate.Invoke(index, source.ElementAt(i));
            }
        }
    }
}
