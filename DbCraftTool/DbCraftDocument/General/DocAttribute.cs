using System; 

namespace DbCraftTool.DbCraftDocument.General
{

    /// <summary>
    /// DOC 特性
    /// </summary>
    public class DocAttribute : Attribute
    {
        /// <summary>
        /// 排序
        /// </summary>
        public int sort { get; }

        /// <summary>
        /// 标题    
        /// </summary>
        public string name { get; }

        /// <summary>
        /// 列名
        /// </summary>
        public string column { get; set; }


        /// <summary>
        /// 名称  排序
        /// </summary> 
        public DocAttribute(string t1, int t2 = 0)
        {
            name = t1;
            sort = t2;
        }
    }
}
