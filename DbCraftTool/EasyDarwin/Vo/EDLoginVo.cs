 

namespace DbCraftTool.Vo
{

    /// <summary>
    /// EasyDarwin 登录参数
    /// </summary>
    class EDLoginVo
    {
        public string token { get; set; }
        public object expired_at { get; set; }
        public object timeout_s { get; set; }
        public object user { get; set; }
        public object is_reset_account { get; set; }
    }
}
