using DbCraftTool.Vo;
using System;
using System.Collections.Generic; 
using System.Threading;
using System.Threading.Tasks;

namespace DbCraftTool
{
    public class EasyDarwin
    {

        /// <summary>
        /// EasyDarwin 是否运行
        /// </summary>
        public static bool EasyDarwinISRun = false;

        /// <summary>
        /// EasyDarwin 间隔多久登录一次,1=30s
        /// </summary>
        public static int EasyDarwinDLTime = 121;
        /// <summary>
        /// EasyDarwin 间隔多久激活一次
        /// </summary>
        public static int EasyDarwinJKTime = 30;

        /// <summary>
        /// EasyDarwin 账号
        /// </summary>
        public static string EasyDarwinUserName = "admin";
        /// <summary>
        /// EasyDarwin 密码
        /// </summary>
        public static string EasyDarwinPass = "8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918";

        /// <summary>
        /// EasyDarwin 循环登录及激活
        /// </summary>
        /// <param name="list">监控 id 集合</param>
        /// <param name="qz">前缀</param>
        public static void EasyDarwinStart(List<string> list = null, string qz = "http://10.1.1.100:10086")
        {
            if (EasyDarwinISRun) return;
            EasyDarwinISRun = true;

            Task.Run(() =>
            {
                var token = "";
                var cNum = EasyDarwinDLTime;

                while (true)
                {
                    if (!EasyDarwinISRun) break;


                    if (cNum < 1 || cNum == EasyDarwinDLTime)
                    {
                        try
                        {
                            // 登录接口
                            var str = HTTP.HttpRequest<EDLoginVo>(qz + "/api/v1/login", "POST", "{\"username\": \"" + EasyDarwinUserName + "\",\"password\": \"" + EasyDarwinPass + "\",\"captcha\": \"\",\"captcha_id\": 0}");

                            token = str.token;
                            // 登录接口成功 
                            cNum = EasyDarwinDLTime - 1;
                        }
                        catch (Exception)
                        {
                            // 登录接口失败 
                            cNum = EasyDarwinDLTime;
                            token = "";
                        }
                    }

                    if (!EasyDarwinISRun) break;

                    if (cNum != EasyDarwinDLTime) cNum--;

                    Thread.Sleep(1000);

                    if (!EasyDarwinISRun) break;

                    if (!string.IsNullOrEmpty(token))
                    {
                        try
                        {
                            // 回调接口
                            if (list == null || list.Count == 0)
                            {
                                HTTP.HttpRequest<object>(qz + "/api/v1/live/play/start/1", "GET", "", "", new Dictionary<string, string>()
                                {
                                    {"Authorization","Bearer " + token }
                                });
                            }
                            else
                            {
                                foreach (var item in list)
                                {
                                    HTTP.HttpRequest<object>(qz + "/api/v1/live/play/start/" + item, "GET", "", "", new Dictionary<string, string>()
                                {
                                    {"Authorization","Bearer " + token }
                                });
                                }
                            }
                            // 激活接口成功 
                        }
                        catch (Exception)
                        {
                            // 激活接口失败
                        }
                    }

                    if (!EasyDarwinISRun) break;

                    Thread.Sleep(EasyDarwinJKTime * 1000);

                    if (!EasyDarwinISRun) break;

                }

            });


        }

        /// <summary>
        /// EasyDarwin 停止
        /// </summary>
        public static void EasyDarwinStop()
        {
            if (!EasyDarwinISRun) return;
            EasyDarwinISRun = false;
        }
    }
}
