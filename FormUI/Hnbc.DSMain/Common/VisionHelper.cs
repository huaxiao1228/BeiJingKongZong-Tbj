using Beetle;
using Hnbc.DSMain.Common;
using Hnbc.Tools.Logs;
using Hnbc.Tools.Tcp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hnbc.DSMain
{
    public class VisionHelper
    {

        public BeetleServer visionService { set; get; }
        public bool IsRunning = false;
        public void InitVision()
        {
            if (!IsRunning)
            {
                try
                {
                    visionService = new BeetleServer();
                    visionService.OnChannelConnected = OnChannelConnected;
                    visionService.OnChannelDisposed = OnChannelDisposed;
                    visionService.OnChannelError = OnChannelError;
                    visionService.OnDataReceive = OnDataReceive;
                    IsRunning = true;
                    ServerLog.Instance.MainLog.Error("initvision ");
                }
                catch (Exception ex)
                {
                    ServerLog.Instance.MainLog.Error("initvision " + ex.ToString());
                }
            }
        }

        #region 视觉处理
        /// <summary>
        /// 链接成功
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void OnChannelConnected(object sender, ChannelEventArgs e)
        {
            SysMemory.Instance.CurrentList.Clear();
            BeetleServer.ChannelEventArgsKeys channelEventArgsKeys = new BeetleServer.ChannelEventArgsKeys();
            channelEventArgsKeys.EventArgs = e;
            SysMemory.Instance.CurrentList.Add(channelEventArgsKeys);
            ServerLog.Instance.MainLog.Error("conn. " + SysMemory.Instance.CurrentList.Count);
        }
        /// <summary>
        /// 接受数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void OnDataReceive(object sender, ChannelReceiveEventArgs e)
        {
            string data = e.Channel.Coding.GetString(e.Data.Array, e.Data.Offset, e.Data.Count);
            ServerLog.Instance.MainLog.Error("rec. " + data);
            if (data != "==")
            {
                SysMemory.Instance.curQueue.Enqueue(data);
            }
        }
        ///// <summary>
        ///// 委托：链接主动断开
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        public void OnChannelDisposed(object sender, ChannelDisposedEventArgs e)
        {
            SysMemory.Instance.CurrentList.Clear();
            ServerLog.Instance.MainLog.Error("disconn. " + SysMemory.Instance.CurrentList.Count);
        }
        ///// <summary>
        ///// 委托：客户端链接出问题了
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        public void OnChannelError(object sender, ChannelErrorEventArgs e)
        {
            ServerLog.Instance.MainLog.Info(e.Exception.ToString());
        }
        #endregion

    }
}
