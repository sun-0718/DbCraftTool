using System; 

namespace DbCraftTool
{
    /// <summary>
    /// 类型工具类
    /// </summary>
    public class TypeTool
    {

        /// <summary>
        /// 传入需要实例化的类型
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static object InstantiationType(Type type, params object[] args)
        {
            return Activator.CreateInstance(type,args);
        }

    }
}
