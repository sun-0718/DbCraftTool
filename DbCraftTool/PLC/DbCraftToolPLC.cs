using DbCraftTool.PLC.Vo;
using HslCommunication.ModBus;
using HslCommunication.Profinet.Melsec;
using HslCommunication.Profinet.Omron; 
using S7.Net;
using System;
using System.Timers;

namespace DbCraftTool
{
    public class DbCraftToolPLC
    {
        /// <summary>
        /// 监听连接状态 
        /// </summary>
        public event Action<bool> OnListenInStatus;
        /// <summary>
        /// 监听连接状态间隔时间 毫秒  3000
        /// </summary>
        public int ListenInStatusTime = 3000;

        /// <summary>
        /// 读取定时器
        /// </summary>
        Timer timer;
        private void StartTimeStatus()
        {
            if (timer != null) return;
            timer = new Timer();
            timer.Elapsed += (e1, e2) =>
            {
                try
                {
                    if (!IsConnectedStatus) Connect();
                }
                catch (Exception)
                {

                }
                finally
                {
                    OnListenInStatus?.Invoke(IsConnectedStatus);
                }
            };
            timer.Interval = ListenInStatusTime;
            timer.Start();
        }

        /// <summary>
        /// 停止监控
        /// </summary>
        public void StopMonitor()
        {
            if (timer == null) return;
            OnListenInStatus?.Clone();
            timer.Close();
            timer.Dispose();
        }



        /// <summary>
        /// 创建静态实例 
        /// </summary>
        private static readonly object objLock = new object();
        private static DbCraftToolPLC singleton = null;
        public static DbCraftToolPLC CreateInstance
        {
            get
            {
                if (singleton == null)
                {
                    lock (objLock)
                    {
                        if (singleton == null)
                        {
                            singleton = new DbCraftToolPLC();
                        }
                    }
                }
                return singleton;
            }
        }


        /// <summary>
        /// PLCType
        /// </summary>
        public PLCType pLCType;
        /// <summary>
        /// IP
        /// </summary>
        public string IP = "192.168.1.10";
        /// <summary>
        /// 端口
        /// </summary>
        public int Port = 102;

        /// <summary>
        /// ModbusTcp
        /// 汇川
        /// </summary>
        ModbusTcpNet modbusTcpNet = null;

        /// <summary>
        /// 三菱
        /// </summary>
        MelsecMcNet melsecMcNet = null;

        /// <summary>
        /// 欧姆龙
        /// </summary>
        OmronCipNet omronCipNet = null;

        /// <summary>
        /// 西门子
        /// </summary>
        Plc s7net = null;

        /// <summary>
        /// 连接状态
        /// </summary>
        public bool IsConnectedStatus = false;

        /// <summary>
        /// 连接
        /// </summary>
        /// <returns></returns>
        public bool Connect()
        {
            try
            {
                var isConnected = false;
                switch (pLCType)
                {
                    case PLCType.ModbusTcp:
                        modbusTcpNet = new ModbusTcpNet(IP, Port, 1);
                        modbusTcpNet.AddressStartWithZero = true;
                        modbusTcpNet.IsStringReverse = false;
                        modbusTcpNet.DataFormat = HslCommunication.Core.DataFormat.CDAB;
                        modbusTcpNet.ConnectTimeOut = 1000;
                        var m = modbusTcpNet.ConnectServer();
                        isConnected = m.IsSuccess;
                        break;
                    case PLCType.Melsec:
                        melsecMcNet = new MelsecMcNet(IP, Port); 
                        var m1 = melsecMcNet.ConnectServer();
                        isConnected = m1.IsSuccess;
                        break;
                    case PLCType.Omron:
                        omronCipNet = new OmronCipNet(IP, Port); 
                        var m2 = omronCipNet.ConnectServer();
                        isConnected = m2.IsSuccess;
                        break;
                    case PLCType.S7200:
                    case PLCType.Logo0BA8:
                    case PLCType.S7200Smart:
                    case PLCType.S7300:
                    case PLCType.S7400:
                    case PLCType.S71200:
                    case PLCType.S71500:
                        s7net = new Plc((CpuType)pLCType, IP, 0, 1);
                        s7net.Open();
                        isConnected = s7net.IsConnected;
                        break;
                    default:
                        isConnected = false;
                        break;
                }
                if (OnListenInStatus != null)
                {
                    StartTimeStatus();
                }
                IsConnectedStatus = isConnected;
                return isConnected;
            }
            catch (Exception)
            {
                IsConnectedStatus = false;
                return false;
            }
        }

        /// <summary>
        /// 断开
        /// </summary>
        /// <returns></returns>
        public bool DisConnect()
        {
            try
            {
                IsConnectedStatus = false;
                modbusTcpNet?.Dispose();
                melsecMcNet?.Dispose();
                omronCipNet?.Dispose();
                s7net?.Close();
                StopMonitor();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
         



        /// <summary>
        /// 读取PLC信息
        /// </summary> 
        public T Read<T>(object o) where T : class
        {
            try
            { 
                var type = typeof(T);
                switch (pLCType)
                {
                    case PLCType.ModbusTcp:
                        if (type == typeof(short))
                        {
                            var d1 = modbusTcpNet.ReadInt16((string)o);
                            return d1.IsSuccess ? (T)(object)d1.Content : null;
                        }
                        else if (type == typeof(float))
                        {
                            var d1 = modbusTcpNet.ReadFloat((string)o);
                            return d1.IsSuccess ? (T)(object)d1.Content : null;
                        }
                        break;
                    case PLCType.Melsec:
                        if (type == typeof(short))
                        {
                            var d1 = melsecMcNet.ReadInt16((string)o);
                            return d1.IsSuccess ? (T)(object)d1.Content : null;
                        }
                        else if (type == typeof(float))
                        {
                            var d1 = melsecMcNet.ReadFloat((string)o);
                            return d1.IsSuccess ? (T)(object)d1.Content : null;
                        }
                        break;
                    case PLCType.Omron:
                        if (type == typeof(short)){
                            var d1 = omronCipNet.ReadInt16((string)o);
                            return d1.IsSuccess? (T)(object)d1.Content : null;
                        }
                        else if (type == typeof(float))
                        {
                            var d1 = omronCipNet.ReadFloat((string)o);
                            return d1.IsSuccess ? (T)(object)d1.Content : null;
                        }
                        break;
                    case PLCType.S7200:
                    case PLCType.Logo0BA8:
                    case PLCType.S7200Smart:
                    case PLCType.S7300:
                    case PLCType.S7400:
                    case PLCType.S71200:
                    case PLCType.S71500:
                        return (T)s7net.Read(DataType.DataBlock, 1, (int)o, VarType.Real, 1);
                    default: 
                        throw new Exception("未实现的类型");
                }
                IsConnectedStatus = false;
                return null;
            }
            catch (Exception)
            {
                IsConnectedStatus = false;
                return null;
            }
        }
        /// <summary>
        /// 写入PLC信息
        /// </summary> 
        public bool Write<T>(string name,T o) where T : class
        {
            try
            {
                var type = typeof(T);
                switch (pLCType)
                {
                    case PLCType.ModbusTcp:
                        if (type == typeof(short))
                        {
                            var d1 = modbusTcpNet.Write(name,(short)(object)o);
                            return d1.IsSuccess;
                        }
                        else if (type == typeof(float))
                        {
                            var d1 = modbusTcpNet.Write(name,(float)(object)o);
                            return d1.IsSuccess;
                        }
                        break;
                    case PLCType.Melsec:
                        if (type == typeof(short))
                        {
                            var d1 = melsecMcNet.Write(name, (short)(object)o);
                            return d1.IsSuccess;
                        }
                        else if (type == typeof(float))
                        {
                            var d1 = melsecMcNet.Write(name, (float)(object)o);
                            return d1.IsSuccess;
                        }
                        break;
                    case PLCType.Omron:
                        if (type == typeof(short))
                        {
                            var d1 = omronCipNet.Write(name, (short)(object)o);
                            return d1.IsSuccess;
                        }
                        else if (type == typeof(float))
                        {
                            var d1 = omronCipNet.Write(name, (float)(object)o);
                            return d1.IsSuccess;
                        }
                        break;
                    case PLCType.S7200:
                    case PLCType.Logo0BA8:
                    case PLCType.S7200Smart:
                    case PLCType.S7300:
                    case PLCType.S7400:
                    case PLCType.S71200:
                    case PLCType.S71500:
                        s7net.Write(DataType.DataBlock, 1, Convert.ToInt32(name), o);
                        return true;
                    default:
                        throw new Exception("未实现的类型");
                }
                IsConnectedStatus = false;
                return false;
            }
            catch (Exception)
            {
                IsConnectedStatus = false;
                return false;
            }
        }
    }
}
