using Newtonsoft.Json; 
using System.IO; 

namespace DbCraftTool
{
    /// <summary>
    /// JSON操作类
    /// </summary>
    public class JSON
    {

        /// <summary>
        /// 深拷贝
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="o"></param>
        /// <returns></returns>
        public static T Copy<T>(T o) where T : class
        {
            string json = JsonConvert.SerializeObject(o);
            return DeserializeJsonToObject<T>(json);
        }

        /// <summary>
        /// 将对象序列化为JSON格式
        /// </summary> 
        public static string SerializeObject(object o)
        {
            string json = JsonConvert.SerializeObject(o);
            return json;
        }

        /// <summary>
        /// 解析JSON字符串生成对象实体
        /// </summary> 
        public static T DeserializeJsonToObject<T>(string json) where T : class
        {
            if (typeof(T) == typeof(string)) return json as T; 
            JsonSerializer serializer = new JsonSerializer();
            StringReader sr = new StringReader(json);
            object o = serializer.Deserialize(new JsonTextReader(sr), typeof(T));
            T t = o as T;
            return t;
        }
    }
}
