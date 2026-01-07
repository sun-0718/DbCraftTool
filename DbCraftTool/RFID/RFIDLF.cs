using GDotnet.Reader.Api.DAL;
using GDotnet.Reader.Api.Protocol.Gx;
using System;
using System.Collections.Generic;
using System.Text;

namespace DbCraftTool.RFID
{
    /// <summary>
    /// RFID 朗帆
    /// </summary>
    public class RFIDLF
    {
        GClient clientConn = new GClient();

        /// <summary>
        ///回调获取AntId，Epc，Tid等信息
        /// </summary>
        public event Action<string> OnEncapedTagEpcInfo;

        /// <summary>
        /// if(null != msg) logover
        /// </summary>
        public event Action<string> OnEncapedTagEpcMsgOver;

        eConnectionAttemptEventStatusType status;

        /// <summary>
        /// RFID状态,OK = 0,Repeat = 1,AuthFailed = 2,Timeout = 8,NoResponse = 9
        /// </summary>
        public eConnectionAttemptEventStatusType Status
        {
            get { return status; }
        }

        /// <summary>
        /// IP（地址需与RFID本体在同一个网段），端口号，超时时间
        /// </summary>
        /// <param name="ipport"></param> 
        /// <param name="timeout"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public bool Start(string ipport, int timeout = 3000)
        {
            try
            {
                string readname = ipport.ToString();
                if (clientConn.OpenTcp(readname, timeout, out status))
                { 
                    clientConn.OnEncapedTagEpcLog += new delegateEncapedTagEpcLog(OnEncapedTagEpcLog);
                    clientConn.OnEncapedTagEpcOver += new delegateEncapedTagEpcOver(OnEncapedTagEpcOver);
                     
                    MsgBaseInventoryEpc msgBaseInventoryEpc = new MsgBaseInventoryEpc();
                    msgBaseInventoryEpc.AntennaEnable = (uint)(eAntennaNo._1 | eAntennaNo._2 | eAntennaNo._3 | eAntennaNo._4);
                    msgBaseInventoryEpc.InventoryMode = (byte)eInventoryMode.Inventory;
                    msgBaseInventoryEpc.ReadTid = new ParamEpcReadTid();                // tid Param
                    msgBaseInventoryEpc.ReadTid.Mode = (byte)eParamTidMode.Auto;
                    msgBaseInventoryEpc.ReadTid.Len = 6;
                    clientConn.SendSynMsg(msgBaseInventoryEpc);
                    if (0 == msgBaseInventoryEpc.RtCode)
                    {
                        return true;
                    }
                    else
                    { 
                        throw new Exception("START RFID ERROR");
                    }
                }
                else
                { 
                    throw new Exception("START RFID ERROR");
                }
            }
            catch
            { 
                throw new Exception("START RFID ERROR");
            }
        }

        public bool Stop()
        {
            try
            { 
                MsgBaseStop msgBaseStop = new MsgBaseStop();
                clientConn.SendSynMsg(msgBaseStop);
                if (0 == msgBaseStop.RtCode)
                {
                    return true;
                }
                else
                { 
                    throw new Exception("START RFID ERROR");
                }
            }
            catch
            { 
                throw new Exception("STOP RFID ERROR");
            }

        }

        #region API事件

        public void OnEncapedTagEpcLog(EncapedLogBaseEpcInfo msg)
        { 
            if (this.OnEncapedTagEpcInfo != null)
            {
                this.OnEncapedTagEpcInfo.Invoke(msg.logBaseEpcInfo.Epc);
            }
        }

        public void OnEncapedTagEpcOver(EncapedLogBaseEpcOver msg)
        { 
            if (this.OnEncapedTagEpcMsgOver != null)
            {
                this.OnEncapedTagEpcMsgOver.Invoke(msg.logBaseEpcOver.RtMsg);
            }
        }

        #endregion
    }
}
