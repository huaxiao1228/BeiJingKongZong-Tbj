using Hnbc.DSMain.GroupModel;
using Hnbc.Models;
using Hnbc.Protocol.SerialCode;
using Hnbc.Tools.Analy;
using Hnbc.Tools.Logs;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Hnbc.DSMain.ViewsHandle
{
    //小鹏显示
    public static class ShowSmallScream
    {
        #region 小屏幕显示
        //小屏幕显示
        public static void ShowScream(Dictionary<MenstruumGroup, List<DsPrescriptionDetail>> _currentGroupDsPrescriptionDetail, List<MenstruumGroup> CurrentMenstruumGroup, DsPrescriptionDetail temp)
        {
            MenstruumGroup nowMenstruumInfo = _currentGroupDsPrescriptionDetail.Keys.First();
            //如果该框状态为0的个数是0，则应该是true；该换框，否则为false
            bool isChangeBasket = _currentGroupDsPrescriptionDetail[nowMenstruumInfo].Select(p => p.PrescriptionStatus == "0").ToList().Count == 0;
            MenstruumGroup nextMenstruumInfo = CurrentMenstruumGroup.FirstOrDefault(p => p.Index == (Util.TryInt(nowMenstruumInfo.Index) + 1).ToString());
            if (nextMenstruumInfo != null)
            {
                SendSmallDisplay(nowMenstruumInfo.MenstruumDrugName, _currentGroupDsPrescriptionDetail[nowMenstruumInfo].Where(p => p.IsMenstruum == 0).ToList().Count().ToString(), nowMenstruumInfo.ScheduleName, (_currentGroupDsPrescriptionDetail[nowMenstruumInfo].Where(p => p.IsMenstruum == 0).ToList().Count() - nowMenstruumInfo.CurrentCountQty).ToString(), isChangeBasket, nextMenstruumInfo.MenstruumDrugName, nextMenstruumInfo.TotalCountQty.ToString(), nextMenstruumInfo.ScheduleName, nextMenstruumInfo.TotalCountQty.ToString(), temp.MainDrugName, nextMenstruumInfo.MenstruumDrugName, "", "");
            }
            else
            {
                SendSmallDisplay(nowMenstruumInfo.MenstruumDrugName, _currentGroupDsPrescriptionDetail[nowMenstruumInfo].Where(p => p.IsMenstruum == 0).ToList().Count().ToString(), nowMenstruumInfo.ScheduleName, (_currentGroupDsPrescriptionDetail[nowMenstruumInfo].Where(p => p.IsMenstruum == 0).ToList().Count() - nowMenstruumInfo.CurrentCountQty).ToString(), isChangeBasket, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "", string.Empty);
            }
        }
        /// 修改小屏的参数数据信息
        public static void SendSmallDisplay(string currentName, string currentCount, string currentBatch, string currentWaitCount,
            bool isChange, string nextName, string nextCount, string nextBatch, string nextWaitCount, string currentDrugName, string nextDrugName, string currentColor, string nextColor)
        {
            byte[] buffName = ConvertUtil.StrToGB(string.Format("t0.txt=\"{0}\"", "溶媒：" + currentName));
            SmallDisPlaySerialPortService.Instance.SendContent(buffName);
            byte[] buffCount = ConvertUtil.StrToGB(string.Format("t1.txt=\"{0}\"", "总贴标数：" + currentCount));
            SmallDisPlaySerialPortService.Instance.SendContent(buffCount);
            byte[] buffWaitCount = ConvertUtil.StrToGB(string.Format("t2.txt=\"{0}\"", "待贴标数：" + currentWaitCount));
            SmallDisPlaySerialPortService.Instance.SendContent(buffWaitCount);
            byte[] buffBatch = ConvertUtil.StrToGB(string.Format("t3.txt=\"{0}\"", "批次名称：" + currentBatch));
            SmallDisPlaySerialPortService.Instance.SendContent(buffBatch);
            byte[] buffDrugName = ConvertUtil.StrToGB(string.Format("t4.txt=\"{0}\"", "药品名称：" + currentDrugName));
            SmallDisPlaySerialPortService.Instance.SendContent(buffDrugName);
            byte[] buffIsChange = ConvertUtil.StrToGB(string.Format("t5.txt=\"{0}\"", "是否换筐：" + isChange));
            SmallDisPlaySerialPortService.Instance.SendContent(buffIsChange);
            byte[] buffNextName = ConvertUtil.StrToGB(string.Format("t6.txt=\"{0}\"", "下一溶媒：" + nextName));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextName);
            byte[] buffNextCount = ConvertUtil.StrToGB(string.Format("t7.txt=\"{0}\"", "总贴标数：" + nextCount));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextCount);
            byte[] buffNextWaitCount = ConvertUtil.StrToGB(string.Format("t8.txt=\"{0}\"", "待贴标数：" + nextWaitCount));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextWaitCount);
            byte[] buffNextBatch = ConvertUtil.StrToGB(string.Format("t9.txt=\"{0}\"", "批次名称：" + nextBatch));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextBatch);
            byte[] buffNextDrugName = ConvertUtil.StrToGB(string.Format("t10.txt=\"{0}\"", "溶媒名称：" + nextDrugName));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextDrugName);
            byte[] buffCurrColor = ConvertUtil.StrToGB(string.Format("t0.pco={0}", currentColor));
            SmallDisPlaySerialPortService.Instance.SendContent(buffCurrColor);
            byte[] buffNextColor = ConvertUtil.StrToGB(string.Format("t6.pco={0}", nextColor));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextColor);
        }
        //显示小屏幕信息
        public static void SendSmallDisplay(List<MainDrugGroupCount> mainDrugCountList, MenstruumGroup menstruumGroup)
        {
            //主药信息
            MainDrugGroupCount mainDrugInfo = new MainDrugGroupCount();
            if (mainDrugCountList.Count() > 0)
                mainDrugInfo = mainDrugCountList[0];
            SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t0.txt=\"{0}\"", "溶媒：" + menstruumGroup.MenstruumDrugName)));
            SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t1.txt=\"{0}\"", "主药：" + mainDrugInfo.MainDrugName)));
            SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t2.txt=\"{0}\"", "对应溶媒数量：" + mainDrugInfo.MenstruumCount)));
            if (mainDrugCountList.Count() > 1)
                mainDrugInfo = mainDrugCountList[1];
            SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t3.txt=\"{0}\"", "溶媒：" + menstruumGroup.MenstruumDrugName)));
            SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t4.txt=\"{0}\"", "主药：" + mainDrugInfo.MainDrugName)));
            SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t5.txt=\"{0}\"", "对应溶媒数量：" + mainDrugInfo.MenstruumCount)));
        }
        #endregion
    }
}
