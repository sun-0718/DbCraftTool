using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection; 

namespace DbCraftTool.DbCraftDocument.General
{
    /// <summary>
    /// 类中获取文档需要的对象
    /// </summary>
    public static class VoDocGet
    {


        /// <summary>
        /// 动态提取字段值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public static string GetFieldValuesByReflection<T>(this T t, string fieldName)
        {
            PropertyInfo property = typeof(T).GetProperty(fieldName);
            if (property == null) return "";

            var type = property.PropertyType;
            var val = property.GetValue(t);

            if (val == null) return "";
            if (type == typeof(decimal)) return ((decimal)val) + "";
            if (type == typeof(double)) return ((double)val) + "";
            if (type == typeof(float)) return ((float)val) + "";
            if (type == typeof(int)) return ((int)val) + "";
            if (type == typeof(string)) return (string)val;
            if (type == typeof(DateTime)) return ((DateTime)val).ToString("yyyy-MM-dd HH:mm:ss");
            if (type == typeof(bool)) return ((bool)val).ToString();
            if (type == typeof(decimal?)) return ((decimal?)val) + "";
            if (type == typeof(double?)) return ((double?)val) + "";
            if (type == typeof(float?)) return ((float?)val) + "";
            if (type == typeof(int?)) return ((int?)val) + "";
            if (type == typeof(DateTime?)) return ((DateTime?)val).Value.ToString("yyyy-MM-dd HH:mm:ss");
            if (type == typeof(bool?)) return ((bool?)val).ToString();
            return "";
        }

        /// <summary>
        /// 获取标题
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string GetClassName(Type type)
        {
            string result = type.Name;
            object[] customAttributes = type.GetCustomAttributes(typeof(DocAttribute), inherit: true);
            if (customAttributes != null && customAttributes.Length != 0)
            {
                DocAttribute myIsStructureAttribute = (DocAttribute)customAttributes.First();
                result = myIsStructureAttribute.name;
            }

            return result;
        }

        /// <summary>
        /// 获取需要打印的列
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static List<DocAttribute> GetTableNames(Type type)
        {
            List<DocAttribute> list = new List<DocAttribute>();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
            if (properties.Length != 0)
            {
                PropertyInfo[] array = properties;
                foreach (PropertyInfo propertyInfo in array)
                {
                    if (!propertyInfo.CanWrite || !propertyInfo.CanRead)
                    {
                        continue;
                    }

                    object[] customAttributes = propertyInfo.GetCustomAttributes(typeof(DocAttribute), inherit: true);

                    if (customAttributes != null && customAttributes.Length != 0)
                    {
                        DocAttribute my = (DocAttribute)customAttributes.First();
                        my.column = propertyInfo.Name;
                        list.Add(my);
                    }
                }
            }

            if (list.Any()) list = list.OrderBy(x => x.sort).ToList();

            return list;
        }


    }
}

