using DbCraftTool;
using DbCraftTool.DbCraftDocument.Excel;
using DbCraftTool.DbCraftDocument.General;
using DbCraftTool.DbCraftDocument.PDF;
using DbCraftTool.KeyDisabled;
using DbCraftTool.PLC;
using NET472Demo.Vo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace NET472Demo
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            main.Children.Clear();
            text.Text = string.Empty;
            
            List<CreatedVo> vos = new List<CreatedVo>
            {
                new CreatedVo { name = "Database",childrens=new List<CreatedVo>(){
                    new CreatedVo { name = "初始化" },
                    new CreatedVo { name = "MYSQL 建表语句" },
                    new CreatedVo { name = "SQLSERVER 建表语句" },
                    new CreatedVo { name = "插入语句" },
                    new CreatedVo { name = "删除语句" },
                    new CreatedVo { name = "更新语句" },
                    new CreatedVo { name = "查询语句" },
                    new CreatedVo { name = "MYSQL 初始化" },
                    new CreatedVo { name = "SQLServer 初始化" },
                    new CreatedVo { name = "PostgreSQL 初始化" },
                    new CreatedVo { name = "SQLite 初始化" },
                    new CreatedVo { name = "执行指定查询SQL" },
                    new CreatedVo { name = "执行指定增加/修改/删除SQL" },
                    new CreatedVo { name = "执行插入语句" },
                    new CreatedVo { name = "执行删除语句" },
                    new CreatedVo { name = "执行更新语句" },
                    new CreatedVo { name = "执行查询语句" },
                    new CreatedVo { name = "执行事务语句" }
                    }
                },
                new CreatedVo { name = "DateTimeTool",childrens = new List<CreatedVo>(){
                    new CreatedVo { name = "时间差 秒" },
                    new CreatedVo { name = "时间差 天" },
                    new CreatedVo { name = "当前时间戳" },
                    new CreatedVo { name = "时间戳转时间" },
                } },
                new CreatedVo { name = "DbCraftDocument",childrens = new List<CreatedVo>(){
                    new CreatedVo { name = "PDF" },
                    new CreatedVo { name = "XLS" },
                    new CreatedVo { name = "XLXS" }
                } },
                new CreatedVo { name = "DomainController",childrens = new List<CreatedVo>(){
                    new CreatedVo { name = "域控" },
                }
                },
                new CreatedVo { name = "EasyDarwin" ,childrens = new List<CreatedVo>(){
                    new CreatedVo { name = "开启监听" },
                    new CreatedVo { name = "停止监听" },
                }},
                new CreatedVo { name = "EncryptionAndDecryption",childrens = new List<CreatedVo>(){
                    new CreatedVo { name = "加密" },
                    new CreatedVo { name = "解密" },
                } },
                new CreatedVo { name = "HTTP",childrens = new List<CreatedVo>(){
                    new CreatedVo { name = "请求" }
                } },
                new CreatedVo { name = "JSON",childrens = new List<CreatedVo>(){
                    new CreatedVo { name = "深拷贝" },
                    new CreatedVo { name = "转JSON字符串" },
                    new CreatedVo { name = "转对象" },
                } },
                new CreatedVo { name = "KeyDisabled",childrens = new List<CreatedVo>(){
                    new CreatedVo { name = "开启禁用WIN" },
                    new CreatedVo { name = "停止禁用WIN" }, 
                } },
                new CreatedVo { name = "LogTool",childrens = new List<CreatedVo>(){
                    new CreatedVo { name = "初始化" },
                    new CreatedVo { name = "写入测试" }, 
                } },
                new CreatedVo { name = "StringTool",childrens = new List<CreatedVo>(){
                    new CreatedVo { name = "MD5加密" },
                    new CreatedVo { name = "字符串与MD5加密是否一致" },
                    new CreatedVo { name = "字符串是否包含大小写字母和数字，且长度大于7" },
                    new CreatedVo { name = "字符串是否为url" },
                    new CreatedVo { name = "字符串是否为url2" },
                    new CreatedVo { name = "IP4" },
                    new CreatedVo { name = "路径" },
                    new CreatedVo { name = "截取字符串前的数字及小数" },
                    new CreatedVo { name = "ip是否通讯" },
                    new CreatedVo { name = "根据域名获取ip" }, 
                } },
                new CreatedVo { name = "TypeTool",childrens = new List<CreatedVo>(){
                    new CreatedVo { name = "实例化" },
                } }
            };
            foreach (var item in vos)
            {
                CreateDynamicUI(item.name, item.childrens);
            }
        }

        private void CreateDynamicUI(string name, List<CreatedVo> createdVos)
        {
            var groupBox = new GroupBox
            {
                BorderBrush = Brushes.Green,
                BorderThickness = new Thickness(3),
                Header = name,
                FontSize = 18,
                Margin = new Thickness(10),
                Padding = new Thickness(10)
            };
            var stackPanel = new StackPanel();
            if (createdVos != null && createdVos.Count() > 0)
            {
                foreach (var item in createdVos)
                {
                    var btn = new Button
                    {
                        Content = item.name,
                        Margin = new Thickness(10),
                        Padding = new Thickness(8),
                        FontSize = 16,
                        DataContext = name + "-" + item.name
                    };
                    btn.Click += Btn_Click;
                    stackPanel.Children.Add(btn);
                }
            }
            groupBox.Content = stackPanel;
            main.Children.Add(groupBox);
        }




        LogTool log = null;

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var btn = sender as Button;
                var data = btn.DataContext as string;


                if (!string.IsNullOrEmpty(data))
                {
                    string[] parts = data.Split('-');
                    if (parts.Length != 2)
                    {
                        MessageBox.Show("不匹配的内容");
                        return;
                    }
                    if (data.StartsWith("Database"))
                    {
                        switch (parts[1])
                        {
                            case "初始化":
                                DbCraftTool.DatabaseSQL.SetDbCraft(typeof(CreatedVo));
                                text.Text = "初始化完成";
                                break;
                            case "MYSQL 建表语句":
                                text.Text = DbCraftTool.DatabaseSQL.CreateTableMySQL();
                                break;
                            case "SQLSERVER 建表语句":
                                text.Text = DbCraftTool.DatabaseSQL.CreateTableSQLServer();
                                break;
                            case "插入语句":
                                text.Text = DbCraftTool.DatabaseSQL.Insert();
                                break;
                            case "删除语句":
                                text.Text = DbCraftTool.DatabaseSQL.Delete();
                                break;
                            case "更新语句":
                                text.Text = DbCraftTool.DatabaseSQL.Update();
                                break;
                            case "查询语句":
                                text.Text = DbCraftTool.DatabaseSQL.Select();
                                break;

                            case "MYSQL 初始化":
                                DbCraftTool.Database.SQLConn = @"Database=s1;Data Source=localhost;Port=3306;User Id=root;Password=123456;SslMode = none;Charset=utf8;";
                                DbCraftTool.Database.DbSQLType = DbCraftTool.General.DbType.MYSQL;
                                text.Text = "MYSQL 初始化完成";
                                break;
                            case "SQLServer 初始化":
                                DbCraftTool.Database.SQLConn = @"data source=localhost;initial catalog=s1;user id=sa;password=123456;connection timeout=5;TrustServerCertificate=True";
                                DbCraftTool.Database.DbSQLType = DbCraftTool.General.DbType.SQLServer;
                                DbCraftTool.Database.SqlServerType = typeof(Microsoft.Data.SqlClient.SqlConnection);
                                text.Text = "SQLServer 初始化完成";
                                break;
                            case "PostgreSQL 初始化":
                                DbCraftTool.Database.SQLConn = @"Host=localhost;Username=postgres;Password=123456;Database=s1;Pooling=true;Minimum Pool Size=5;Maximum Pool Size=20;Connection Idle Lifetime=300;";
                                DbCraftTool.Database.DbSQLType = DbCraftTool.General.DbType.PostgreSQL;
                                text.Text = "PostgreSQL 初始化完成";
                                break;
                            case "SQLite 初始化":
                                DbCraftTool.Database.SQLConn = @"Data Source=D:\eman_qita\1.db;Version=3;";
                                DbCraftTool.Database.DbSQLType = DbCraftTool.General.DbType.SQLite;
                                text.Text = "SQLite 初始化完成";
                                break;
                            case "执行指定查询SQL":
                                var d = DbCraftTool.Database.SelRunSQL<CreatedVo>("select * from cs where id=@id", new { id = 1 });
                                text.Text = d.Count() + "";
                                break;
                            case "执行指定增加/修改/删除SQL":
                                var d1 = DbCraftTool.Database.ExRunSQL("INSERT INTO cs (`name`) VALUES ('cs111测试111')", null);
                                text.Text = d1 + "";
                                break;
                            case "执行插入语句":
                                var d2 = DbCraftTool.Database.Add<CreatedVo>(new CreatedVo() { name = "UU测111" });
                                text.Text = d2 + "";
                                break;
                            case "执行删除语句":
                                var d3 = DbCraftTool.Database.Del<CreatedVo>(new { id = 1 }, null);
                                text.Text = d3 + "";
                                break;
                            case "执行更新语句":
                                var d4 = DbCraftTool.Database.Update<CreatedVo>(new { id = 3, name = "修改后333" }, null);
                                text.Text = d4 + "";
                                break;
                            case "执行查询语句":
                                var d5 = DbCraftTool.Database.Select<CreatedVo>();
                                text.Text = d5.Count() + "";
                                break;
                            case "执行事务语句":
                                DbCraftTool.DatabaseSQL.SetDbCraft(typeof(CreatedVo));
                                List<string> sql1 = new List<string>()
                                {
                                    DbCraftTool.DatabaseSQL.Delete(),
                                    DbCraftTool.DatabaseSQL.Delete()
                                };
                                List<object> sql2 = new List<object>()
                                {
                                   new {id=8},
                                   new {id=9}
                                };

                                var d6 = DbCraftTool.Database.TranV1<CreatedVo>(sql1, sql2);
                                text.Text = d6 + "";
                                break;

                            default:
                                text.Text = "未知操作";
                                break;
                        }
                    }
                    else if (data.StartsWith("DateTimeTool"))
                    {

                        switch (parts[1])
                        {
                            case "时间差 秒":
                                var d = DbCraftTool.DateTimeTool.DateTimeSecondDifference(DateTime.Now.AddHours(-1), DateTime.Now);
                                text.Text = d + " 秒";
                                break;
                            case "时间差 天":
                                var d1 = DbCraftTool.DateTimeTool.DateTimeDaysDifference(DateTime.Now.AddDays(-100));
                                text.Text = d1 + " 天";
                                break;
                            case "当前时间戳":
                                text.Text = DbCraftTool.DateTimeTool.DateTimeCurrentUnixTimestamp() + " ";
                                break;
                            case "时间戳转时间": 
                                text.Text = DbCraftTool.DateTimeTool.DateTimeUnixTimestampToDateTime(1767446282) + " ";
                                break;
                            default:
                                text.Text = "未知操作";
                                break;
                        }

                    }
                    else if (data.StartsWith("DbCraftDocument")) {

                        var arr = new List<CreatedVo>();
                        for (int i = 1; i <= 100; i++)
                        {
                            arr.Add(new CreatedVo
                            {
                                id = i,
                                name = "名称" + i
                            });
                        }

                        switch (parts[1])
                        {
                            case "PDF":

                                PDFTool.GeneratePdf(arr, "D:\\eman_qita\\xx\\1\\DbCraftTool\\1", "测试用户");
                                text.Text = "完成";
                                break;
                            case "XLS":
                                ExcelTool.GenerateExcel(arr, "D:\\eman_qita\\xx\\1\\DbCraftTool\\1", ExcelEnum.XLS);
                                text.Text = "完成";
                                break;
                            case "XLXS":
                                ExcelTool.GenerateExcel(arr, "D:\\eman_qita\\xx\\1\\DbCraftTool\\1");
                                text.Text = "完成";
                                break; 
                            default:
                                text.Text = "未知操作";
                                break;
                        }

                    }
                    else if (data.StartsWith("DomainController")) {

                        switch (parts[1])
                        {
                            case "域控":

                                var u1 = DomainController.WinYK(new DbCraftTool.Vo.DomainControllerVo()
                                {
                                    YKName="CS",
                                    UserName="1",
                                    PassWord="123456",
                                    YKRoleList= new List<string>()
                                    {
                                        "QA", "MA", "OP", "AU", "admin" 
                                    },
                                    RoleList=new Dictionary<string,string>()
                                    {
                                        {"QA","质量员" },
                                        {"MA","维修员" },
                                        {"OP","操作员" },
                                        {"AU","审核员" },
                                        {"admin","管理员" } 
                                    }
                                });
                                text.Text = u1.IsLogin?"登录成功:"+u1.RoleName : "登录失败";
                                break; 
                            default:
                                text.Text = "未知操作";
                                break;
                        }

                    }
                    else if (data.StartsWith("EasyDarwin")) {
                        switch (parts[1])
                        {
                            case "开启监听":
                                EasyDarwin.EasyDarwinStart(new List<string>() { "1"});
                                text.Text = "开启";
                                break;
                            case "停止监听":
                                EasyDarwin.EasyDarwinStop();
                                text.Text = "停止";
                                break;
                            default:
                                text.Text = "未知操作";
                                break;
                        }
                    }
                    else if (data.StartsWith("EncryptionAndDecryption")) {
                        switch (parts[1])
                        {
                            case "加密": 
                                text.Text = EncryptionAndDecryption.Encrypt("123456");
                                break;
                            case "解密":
                                text.Text = EncryptionAndDecryption.Decrypt("U9l78rzd2NMzAf1Yec3bGF+XRg8YsFo6bOScSMEw7N0=");
                                break;
                            default:
                                text.Text = "未知操作";
                                break;
                        }
                    }
                    else if (data.StartsWith("HTTP")) {
                        switch (parts[1])
                        {
                            case "请求":
                                text.Text = HTTP.HttpRequest<string>("https://cnodejs.org/api/v1/topics");
                                break; 
                            default:
                                text.Text = "未知操作";
                                break;
                        }
                    }
                    else if (data.StartsWith("JSON"))
                    {
                        switch (parts[1])
                        {
                            case "深拷贝":
                                var d = new CreatedVo();
                                var d1 = JSON.Copy(d);
                                text.Text = "成功";
                                break;
                            case "转JSON字符串":
                                var d2 = new CreatedVo(); 
                                text.Text = JSON.SerializeObject(d2);
                                break;
                            case "转对象":
                                var d3 = JSON.DeserializeJsonToObject<CreatedVo>("{\"id\":0,\"name\":null,\"childrens\":null}");
                                text.Text = "成功";
                                break;
                            default:
                                text.Text = "未知操作";
                                break;
                        }
                    }
                    else if (data.StartsWith("KeyDisabled"))
                    {
                        KeyDisabledListener U = new KeyDisabledListener("UU");
                        switch (parts[1])
                        {
                            case "开启禁用WIN":
                                U= KeyDisabledListener.CreateInstance;
                                text.Text = "成功";
                                break;
                            case "停止禁用WIN": 
                                U.Dispose();
                                text.Text = "成功";
                                break; 
                            default:
                                text.Text = "未知操作";
                                break;
                        }
                    }
                    else if (data.StartsWith("LogTool"))
                    {
                        switch (parts[1])
                        {
                            case "初始化":
                                log = new LogTool();
                                text.Text = "成功";
                                break;
                            case "写入测试":
                                log.WriteDescrition("1111测试111111");
                                text.Text = "成功";
                                break;
                            default:
                                text.Text = "未知操作";
                                break;
                        }
                    }
                    else if (data.StartsWith("StringTool"))
                    {
                        switch (parts[1])
                        {
                            case "MD5加密":
                                text.Text = StringTool.StringMD5Hash("123456");
                                break;
                            case "字符串与MD5加密是否一致":
                                text.Text = StringTool.StringIsMD5Hash("123456", "123456") + "";
                                break;
                            case "字符串是否包含大小写字母和数字，且长度大于7":
                                text.Text = StringTool.StringIsValid("123456") + "";
                                break;
                            case "字符串是否为url":
                                text.Text = StringTool.StringIsValidUrl("123456") + "";
                                break;
                            case "字符串是否为url2":
                                text.Text = StringTool.StringIsPossibleUrlWithIpAndPort("123456") + "";
                                break;
                            case "IP4":
                                text.Text = StringTool.StringIsValidIPv4("123456") + "";
                                break;
                            case "路径":
                                text.Text = StringTool.StringIsValidPath("123456") + "";
                                break;
                            case "截取字符串前的数字及小数":
                                text.Text = StringTool.GetNumbersAtStart("123456") + "";
                                break;
                            case "ip是否通讯":
                                text.Text = StringTool.CanPingIp("http://199.1.1.1:8080/api") + "";
                                break;
                            case "根据域名获取ip":
                                text.Text = string.Join("-", StringTool.GetIpAddresses("github.com").ToArray()) + "";
                                break;
                            default:
                                text.Text = "未知操作";
                                break;
                        }
                    }
                    else if (data.StartsWith("TypeTool")) {
                        switch (parts[1])
                        {
                            case "实例化":
                                var t1 = TypeTool.InstantiationType(typeof(CreatedVo));
                                text.Text = "成功";
                                break; 
                            default:
                                text.Text = "未知操作";
                                break;
                        }
                    }
                    else
                    {
                        MessageBox.Show("未匹配前缀");
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
