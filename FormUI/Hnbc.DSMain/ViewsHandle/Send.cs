using Hnbc.DSMain.Common;
using Hnbc.Models;
using Hnbc.Protocol.SerialCode.DS;
using System.Linq;
using Xceed.Wpf.Toolkit;
namespace Hnbc.DSMain.ViewsHandle
{
    //发送下位机指令
    public static class Send
    {
        //发送开始贴标的命令
        public static void SendStartUpProtocol(string menstruumDrugId)
        {
            DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.MenstruumDrugID == menstruumDrugId);
            if (setting == null)
            {
                MessageBox.Show("该溶媒不存在，请进行设置");
                return;
            }
            // 现在的逻辑03（位置）=》02(高度)=》 01(启动)
            //左，右标签位置 03（位置）
            byte[] buffTime = FactoryCommand.SpecWidthCmd(setting);
            SerialAgrMian.Instance.AddSendQueue(buffTime);
            //贴标高度，贴标延时，感应延时02(高度)
            byte[] buffHeght = FactoryCommand.SpecCmd(setting);
            SerialAgrMian.Instance.AddSendQueue(buffHeght);
            //01(启动) 
            byte[] buff = FactoryCommand.StartCmd();
            SerialAgrMian.Instance.AddSendQueue(buff);
        }
        //发送暂停贴标命令
        public static void SendStopProtocol()
        {
            //如果队列不为空，则清空队列
            if (LabelQueueProc.Instance.QueueCount > 0)
            {
                LabelQueueProc.Instance.ClearQueue();
            }
            byte[] buff = FactoryCommand.StopCmd();
            SerialAgrMian.Instance.AddSendQueue(buff);
        }
    }
}
