using Hnbc.DSMain.GroupModel;
using Hnbc.Protocol.SerialCode;
using Hnbc.Protocol.SerialCode.DS;
using Hnbc.Tools.Logs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Xceed.Wpf.Toolkit;
namespace Hnbc.DSMain.ViewsHandle
{
    public static class SmallPrinterPrint
    {
        #region 小打印机打印
        //小打印机打印条码
        public static void PrintDrugInfo(MainDrugGroupCount mainDrugInfo, MenstruumGroup menstruumGroup)
        {
            try
            {
                SmallPrint.Instance.Close();
                //打印机串口打开
                SmallPrint.Instance.Open();
                //设置对其方式
                SmallPrint.Instance.SetAlignment(Alignment.CENTER_ALIGN);
                //设置字体
                SmallPrint.Instance.SetAlignment(Alignment.LEFT_ALIGN);
                //设置字体
                SmallPrint.Instance.PrintString("****************");
                SmallPrint.Instance.SetFontSize(1, 0);
                SmallPrint.Instance.PrintString("批次：" + menstruumGroup.ScheduleName);
                SmallPrint.Instance.PrintString("----------------");
                SmallPrint.Instance.PrintString("溶媒：" + menstruumGroup.MenstruumDrugName);
                SmallPrint.Instance.PrintString("溶媒数量：" + mainDrugInfo.MenstruumCount);
                SmallPrint.Instance.PrintString("----------------");
                SmallPrint.Instance.PrintString("主药：" + mainDrugInfo.MainDrugName);
                SmallPrint.Instance.PrintString("主药数量：" + mainDrugInfo.MenstruumCount);
                SmallPrint.Instance.PrintString("****************");
                ////切纸,半切纸
                SmallPrint.Instance.CutPaper(0);
                ////让纸往前面推一段时间，将上一张纸推出来；
                //设置自动返回
                SmallPrint.Instance.SetAutoReturnState();
                //回调结果没来之前我就等待
                int n = 0;
                //等待回调
                while (!SmallPrint.Instance.IsCallBackComple)
                {
                    Thread.Sleep(100);
                    n++;
                    //2s还没有完成，那就应该跳出来了；不然要卡界面了;用户体验不好
                    if (n > 20)
                    {
                        break;
                    }
                }
                //这是把回调状态重置为false
                SmallPrint.Instance.IsCallBackComple = false;
                //如果这时候有状态（），那么就将状态打印出来；缺纸
                if (!string.IsNullOrEmpty(SmallPrint.Instance.receivStatus))
                {
                    MessageBox.Show(SmallPrint.Instance.receivStatus);
                    //缺纸状态重置为空；
                    SmallPrint.Instance.receivStatus = "";
                    //为空，就不再继续往下执行
                    return;
                }
                //关闭打印机串口
                SmallPrint.Instance.Close();
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(Util.GetFunctionName() + message);
            }
        }
        #endregion
    }
}
