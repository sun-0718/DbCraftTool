using System; 

namespace DbCraftTool.General
{
    /// <summary>
    /// 标记要忽略的字段
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class DbCraftIgnoreFieldAttribute : Attribute
    {
    }
}
