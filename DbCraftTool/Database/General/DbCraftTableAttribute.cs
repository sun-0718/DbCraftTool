using System; 

namespace DbCraftTool.General
{
    /// <summary>
    /// 标记表名
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class DbCraftTableAttribute : Attribute
    {
        public string Name { get; set; }

        public DbCraftTableAttribute(string name)
        {
            Name = name;
        }
    }
}
