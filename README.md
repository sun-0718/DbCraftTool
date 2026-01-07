# DbCraftTool

## Camera
- DbCraftTool.Camera.JJTakeAPhotoCamera
	- 构造(IP,Port)

|    | 说明 |
| ----- | -- |
| CameraConnected   | 相机拍照返回 Bitmap 事件   | 
| path   | 默认保存路径   | 
| Connect   | 连接 |
| SendCommand   | 发送命令 |
| GetImage   | 保存图像到path |
| Dispose   | 关闭连接 |

- DbCraftTool.Camera.ScanHome 

|    | 说明 |
| ----- | -- | 
| Connect   | 连接 |
| DisConnect   | 关闭连接 |
| GetScan   | 发送扫码命令 |
| SendAndReceive   | 发送指令 |

## Database
- DbCraftTool.Database.General

|    | 说明 |
| ----- | -- |
| DbCraftIgnoreFieldAttribute   | 标记要忽略的字段   | 
| DbCraftTableAttribute   | 标记表名 （默认类名）   | 
| DbType   | 数据库类型   |

- DbCraftTool.DatabaseSQL

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| SetDbCraft   | 生成sql前需要设置Type | 类型  |
| CreateTableMySQL   | 返回建表语句 | |
| Insert   | 返回插入语句 |   |
| Update   | 返回更新语句 | 默认值  id = @id |
| Delete   | 返回删除语句 | 默认值  id = @id |
| Select   | 返回查询语句 |   |

- DbCraftTool.Database

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| SQLConn   | 数据库链接字符串 |   |
| DbSQLType   | 数据库类型 |General.DbType.MYSQL |
| SelRunSQL   | 执行指定查询语句 | 语句,参数 |
| ExRunSQL   | 执行指定增加/修改/删除 | 语句,参数 |
| Add   | 插入 | 参数 |
| Del   | 删除 | 参数,条件 |
| Update   | 修改 | 参数,条件 |
| Select   | 查询 | 条件，参数 |
| TranV1   | 事务操作 | 语句集合，参数集合（只执行增加/修改/删除） |

PS: SQLServer 
- 需自行在NuGet中下载 Microsoft.Data.SqlClient 
- 初始化时候需要设置 
	- DbCraftTool.Database.SqlServerType = typeof(Microsoft.Data.SqlClient.SqlConnection);

PS: SQLite 依赖 e_sqlite3 需自行下载放入运行目录

## DateTimeTool

- DbCraftTool.DateTimeTool

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| DateTimeSecondDifference   | 计算差  s | 开始时间,结束时间 |
| DateTimeDaysDifference   | 获取与当前日期相差多少天 | 时间 |
| DateTimeCurrentUnixTimestamp   |  获取当前时间戳（Unix时间戳）   |   |
| DateTimeUnixTimestampToDateTime   | 将Unix时间戳转换为DateTime  | 时间戳（Unix时间戳） | 




## DbCraftDocument

- DbCraftTool.DbCraftDocument.General

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| DocAttribute   | DOC 特性 | 标题,排序,列名 |
| ExcelEnum   |  Excel 文件格式枚举 |   |
| VoDocGet   |  类中获取文档需要的对象   |   | 

- DbCraftTool.DbCraftDocument.General.VoDocGet

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| GetFieldValuesByReflection   | 获取指定字段的值 | 类,指定字段 |
| GetClassName   |  获取标题 | 类型  |
| GetTableNames   |  获取字段集合 | 类型  |

- DbCraftTool.DbCraftDocument.Excel.ExcelTool

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| GenerateExcel   | 生成文件 | 集合,文件存放路径，文件类型 |

- DbCraftTool.DbCraftDocument.PDF.PDFTool

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| GeneratePdf   | 生成文件 | 集合,文件存放路径，操作人 | 



## DomainController
- DbCraftTool.Vo.DomainControllerVo
	- 域控功能使用类

- DbCraftTool.DomainController

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| WinYK   | 登录域控，获取角色 | 域控功能使用类 | 

## EasyDarwin

- DbCraftTool.EasyDarwin

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| EasyDarwinISRun   | 是否运行 |  false  | 
| EasyDarwinDLTime   | 间隔多久登录一次,1=30s |  121  | 
| EasyDarwinJKTime   | 间隔多久激活一次 |  30  | 
| EasyDarwinUserName   | 账号 |     | 
| EasyDarwinPass   | 密码 |     | 
| EasyDarwinISRun   | 是否运行 |  false  | 
| EasyDarwinStart   | 运行 |  id 集合,前缀  | 
| EasyDarwinStop   | 停止 |     | 


## EncryptionAndDecryption

- DbCraftTool.EncryptionAndDecryption

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| passPhrase   | 密钥 |     | 
| Encrypt   | 加密 |  需要加密的字符串  | 
| Decrypt   | 解密 |  需要解密的字符串  | 


## GitHubUpdateIP

- DbCraftTool.GitHubUpdateIP

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| UpdateGitHubIP   | 更新IP |     |  


## HTTP

- DbCraftTool.HTTP

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| HttpRequest   |  请求方法 |   url,请求方式,请求参数,传输类型,请求头,Remove Accept-Encoding  |  


## JSON

- DbCraftTool.JSON

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| Copy   |  请求方法 | 深拷贝  |  
| SerializeObject   |  请求方法 |   将对象序列化为JSON格式 |  
| DeserializeJsonToObject   |  请求方法 |    解析JSON字符串生成对象实体  |  




## KeyDisabled

- DbCraftTool.KeyDisabled.KeyDisabledListener

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| Keys   |   默认禁用的按键列表 |  Key.LWin, Key.RWin  |  
| CreateInstance   |  开启按键禁用监听器单例 |  |  
| Dispose   |  取消 |    |  




## LogTool

- DbCraftTool.Vo.LogRes

|    | 说明 | 
| ----- | -----  |  
| TypeStr   |   类型 |  
| Text   |  内容 |  
| LogTime   |  时间 |  

- DbCraftTool.LogTool

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| BeforeLogText   |   日志委托 | DbCraftTool.Vo.LogRes  |  
| LogPath   |  日志路径 | D:\\DbCraftLogs |  
| logNet   |  日志 |    |  
| Dispose   |  关闭 |    |  
| Write。。。   |  日志写入方法 |    |   



## PLC

- DbCraftTool.DbCraftToolPLC

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| OnListenInStatus   | 监听连接状态 |     |  
| ListenInStatusTime   | 监听连接状态间隔时间 毫秒   |   3000  |  
| StopMonitor   | 停止监听 |     |  
| CreateInstance   | 单例  |     |  
| pLCType   | plc 类型 |     |  
| IP   | IP |     |  
| Port   | Port |     |  
| IsConnectedStatus   | 连接状态 |     |  
| Connect   | 连接 |     |  
| DisConnect   | 断开连接 |     |  
| Read   | 读取  |     |  
| Write   | 写入 |     |  

## Print 

- DbCraftTool.Print

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| path   | 文件路径 |     |   
| CreateInstance   | 单例  |     |  
| Close   | 关闭  |     |  
| InitPrint   | 初始化 |     |  
| RunPrint   | 打印运行 |  模板参数    |  

## RFID 

- DbCraftTool.RFID.RFIDLF

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| OnEncapedTagEpcInfo   | 回调获取AntId，Epc，Tid等信息 |     |   
| OnEncapedTagEpcMsgOver   | if(null != msg) logover  |     |  
| Status   | 状态  |     |  
| Start   | 开启 |     |  
| Stop   | 停止 |      |   


## StringTool
- DbCraftTool.StringTool

|    | 说明 | 参数 |
| ----- | -----  | --------  |
| StringMD5Hash   |   MD5加密方法 | 需要加密的字符串  |  
| StringIsMD5Hash   |  判断当前字符串与MD5加密后的字符串是否一致的方法 | 未加密字符串,加密字符串 |  
| StringIsValid   |  判断字符串是否包含大小写字母和数字，且长度大于7  |    |  
| StringIsValidUrl   |  判断字符串是否为url |    |  
| StringIsPossibleUrlWithIpAndPort   |  判断字符串是否为url |    |  
| StringIsValidIPv4   |  匹配IPv4地址  |    |  
| StringIsValidPath   |  判断字符串是否为路径 |    |  
| GetNumbersAtStart   |  截取字符串前缀为数字(包含小数点) |    |  
| CanPingIp   |  判断ip是否通讯 |    |  
| ExtractIpAndPortFromUrl   |  获取ip 端口 |    |  
| GetIpAddresses   |  获取IP数组 |  要解析的域名（例如 "example.com"）  |  



## TypeTool 

- DbCraftTool.TypeTool

|    | 说明 | 
| ----- | -----  |  
| InstantiationType   |   传入需要实例化的类型,及构造函数所需的参数 / 返回实例化后的对象 |   

