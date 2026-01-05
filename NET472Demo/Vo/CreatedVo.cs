using DbCraftTool.DbCraftDocument.General;
using DbCraftTool.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET472Demo.Vo
{
    [DbCraftTable("cs")]
    [DocAttribute("测试111")]
    public class CreatedVo
    {
        [DocAttribute("编号",2)]
        public int id { get; set; }
        [DocAttribute("名称", 1)]
        public string name { get; set; }

        [DbCraftIgnoreField]
        public List<CreatedVo> childrens { get; set; }
    }
}
