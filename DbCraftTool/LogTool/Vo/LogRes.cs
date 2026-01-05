using System; 
namespace DbCraftTool.Vo
{
    public class LogRes
    { 
        /// <summary>
        /// 类型
        /// </summary>
        public string TypeStr { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public DateTime LogTime { get; set; }
    }
}
