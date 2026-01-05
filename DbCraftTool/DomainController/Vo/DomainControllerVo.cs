using System.Collections.Generic; 

namespace DbCraftTool.Vo
{
    /// <summary>
    /// 域控功能使用类
    /// </summary>
    public class DomainControllerVo
    {

        /// <summary>
        /// 域控名称
        /// </summary>
        public string YKName { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string PassWord { get; set; }

        /// <summary>
        /// 是否登录成功
        /// </summary>
        public bool IsLogin { get; set; }

        /// <summary>
        /// 查询到的角色
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// 定义好的角色列表
        /// new List<string>() { "QA", "MA", "OP", "AU", "admin" }
        /// </summary>
        public List<string> YKRoleList { get; set; }

        /// <summary>
        /// 定义好的角色对应的列表
        /// new Dictionary<string, string>{{ "QA", "质量监督人员" },{ "MA", "维护人员" },{ "OP", "操作员" },{ "AU", "高级用户" },{ "admin", "管理员" }};
        /// </summary>
        public Dictionary<string, string> RoleList { get; set; }
    }
}
