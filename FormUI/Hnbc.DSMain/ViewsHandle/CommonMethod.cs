using Hnbc.Access.BusinessServer.DS;
using Hnbc.DSMain.Common;
using Hnbc.Models;
using Hnbc.Models.DS;
using Hnbc.Protocol.SerialCode;
using Hnbc.Protocol.SerialCode.DS;
using Hnbc.Tools.FastJson;
using Hnbc.Tools.Logs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Xceed.Wpf.Toolkit;
namespace Hnbc.DSMain.ViewsHandle
{
    //公共方法
    public  class CommonMethod
    {
        #region 单例模式
        static CommonMethod _instance;
        static object _lock = new object();
        public static CommonMethod Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new CommonMethod();
                        }
                    }
                }
                return _instance;
            }
        }
        #endregion 
        #region 全局变量
        public DsPrintSerialNumBusiness _dsPrintSerialNumBusiness = new DsPrintSerialNumBusiness();
        #endregion 
        #region 静配中心设备通讯
        //发送消息给针剂
        public static void SendZJKBMsg(List<DsPrescriptionDetail> detailDatas, string _currentPrintSerial, string startTime, string endTime, List<DsPrescriptionDetail> _currentPrescriptionDetail, DsPrintSerialNum _dsPrintSerial)
        {
            try
            {
                #region 针剂头
                TCPSendZJCommand command = new TCPSendZJCommand();
                command.MessageType = "2";
                command.IsCrowd = true;
                command.SendTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                command.SendToMachineType = "9";
                command.SendToIP = "127.0.0.1";
                #endregion
                #region 空包头
                TCPSendZJCommand commandKb = new TCPSendZJCommand();
                commandKb.MessageType = "2";
                commandKb.IsCrowd = true;
                commandKb.SendTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                //发送给空包打印机
                commandKb.SendToMachineType = "15";
                commandKb.SendToIP = "127.0.0.1";
                #endregion
                //获得所有处方的ID
                string[] list = new string[detailDatas.Count];
                for (int i = 0; i < detailDatas.Count; i++)
                {
                    list[i] = detailDatas[i].PrescriptionID;
                }
                #region 得到所有数量
                List<DsPrescriptionDetail> czDrugInfos = new List<DsPrescriptionDetail>();
                foreach (string prescriptionId in list)
                {
                    //得到所有处方的非溶媒子信息
                    List<DsPrescriptionDetail> presDatas = _currentPrescriptionDetail.Where(p => p.PrescriptionID == prescriptionId && p.IsMenstruum != 0).ToList();
                    czDrugInfos.AddRange(presDatas);
                }
                #endregion
                //去掉只发送主药 p.DrugID == _currentSelectMainDrug;
                List<DsPrescriptionDetail> lstTemp = czDrugInfos.Where(p => p.PrescriptionID.In<string>(list)).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(ss => new DsPrescriptionDetail
                {
                    Qty = ss.Sum(z => Util.TryInt(z.Quality)),
                    PrescriptionStatus = ss.First().PrescriptionStatus,
                    DrugName = ss.First().DrugName,
                    DrugID = ss.First().DrugID,
                    DrugSpec = ss.First().DrugSpec,
                    IsMenstruum = ss.First().IsMenstruum,
                    ScheduleName = ss.First().ScheduleName,
                    ScheduleID = ss.First().ScheduleID,
                    Diagnostic = ss.First().Diagnostic
                }).ToList();
                foreach (DsPrescriptionDetail item in lstTemp)
                {
                    if (item.IsMenstruum != 0)
                    {
                        #region 针剂内容
                        Data d = new Data();
                        d.DrugId = item.DrugID;
                        d.ScheduleId = item.ScheduleName;
                        d.DrugName = item.DrugName;
                        if (!string.IsNullOrWhiteSpace(item.DrugAttribute))
                        {
                            d.DrugAttribute = item.DrugAttribute;
                        }
                        else
                        {
                            d.DrugAttribute = "0";
                        }
                        d.SendMachineType = "TBJ";
                        d.PrintNum = _currentPrintSerial;
                        command.Datas.Add(d);
                        #endregion
                        #region 空包内容
                        if (item.IsMenstruum == 1)
                        {
                            Data kb = new Data();
                            kb.DrugId = item.DrugID;
                            kb.ScheduleName = item.ScheduleName;
                            kb.ScheduleId = item.ScheduleID;
                            kb.DrugName = item.DrugName;
                            kb.SendMachineType = "TBJ";
                            kb.MachineChildType = "KB";
                            kb.StartTime = startTime;
                            kb.FinishTime = endTime;
                            commandKb.Datas.Add(kb);
                        }
                        #endregion
                    }
                }
                #region 发送针剂内容
                string msg = JSON.ToJSON(command);
                TCPClientManage.Instance.SendMsg(msg);
                #endregion
                #region 发送给空包内容
                string msgKb = JSON.ToJSON(commandKb);
                TCPClientManage.Instance.SendMsg(msgKb);
                #endregion
                czDrugInfos = new List<DsPrescriptionDetail>();
                //打印
                StartSmallPrint(lstTemp, _currentPrintSerial);
                //保存本序号
                int printSerial = int.Parse(_currentPrintSerial);
                printSerial++;
                _currentPrintSerial = printSerial.ToString();
                _dsPrintSerial.PrintNum = printSerial.ToString();
                CommonMethod.Instance._dsPrintSerialNumBusiness.UpdatePrintSerialNum(_dsPrintSerial);
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("针剂发送失败：{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }
        #endregion
        #region 小打印机打印
        //小打印机
        public static void PrintSamll(string currentScheduleID, string _currentPrintSerial, List<DsPrescriptionDetail> _currentPrescriptionDetail, DsPrintSerialNum _dsPrintSerial)
        {
            List<DsPrescriptionDetail> tempList = _currentPrescriptionDetail.Where(p => p.ScheduleID == currentScheduleID).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(ss => new DsPrescriptionDetail
            {
                Qty = ss.Sum(z => Util.TryInt(z.Quality)),
                PrescriptionStatus = ss.First().PrescriptionStatus,
                DrugName = ss.First().DrugName,
                DrugID = ss.First().DrugID,
                DrugSpec = ss.First().DrugSpec,
                IsMenstruum = ss.First().IsMenstruum,
                ScheduleName = ss.First().ScheduleName,
                ScheduleID = ss.First().ScheduleID,
                Diagnostic = ss.First().Diagnostic
            }).ToList();
            //保存本序号
            int printSerial = int.Parse(_currentPrintSerial);
            printSerial++;
            _currentPrintSerial = printSerial.ToString();
            _dsPrintSerial.PrintNum = printSerial.ToString();
            CommonMethod.Instance._dsPrintSerialNumBusiness.UpdatePrintSerialNum(_dsPrintSerial);
            //打印小标签
        }
        //小打印机打印条码
        public static void StartSmallPrint(List<DsPrescriptionDetail> labelInfoDatas, string _currentPrintSerial)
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
                foreach (DsPrescriptionDetail item in labelInfoDatas)
                {
                    SmallPrint.Instance.SetFontSize(0, 0);
                    SmallPrint.Instance.PrintString("********************************");
                    SmallPrint.Instance.SetFontSize(1, 0);
                    SmallPrint.Instance.PrintString("序列号：" + _currentPrintSerial);
                    SmallPrint.Instance.SetFontSize(0, 0);
                    SmallPrint.Instance.PrintString("批次：" + item.ScheduleName);
                    SmallPrint.Instance.PrintString("名称：" + item.DrugName);
                    SmallPrint.Instance.PrintString("规格：" + item.DrugSpec);
                    SmallPrint.Instance.PrintString("数量：" + item.UseQty);
                    SmallPrint.Instance.PrintString("********************************");
                }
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
                    //3s还没有完成，那就应该跳出来了；不然要卡界面了;用户体验不好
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
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
            }
        }
        #endregion
        #region 获得药理分类
        public static string GetPharmacology(string Pharmacology)
        {
            string tempStr = "";
            switch (Pharmacology)
            {
                case "1":
                    tempStr = "普通药";
                    break;
                case "2":
                    tempStr = "抗生素";
                    break;
                case "3":
                    tempStr = "化疗药";
                    break;
                case "4":
                    tempStr = "营养液";
                    break;
            }
            return tempStr;
        }
        #endregion 
        #region 语音提示
        public void MentionOrgnizationChange(DsPrescriptionDetail temp, ref bool isStop)
        {
            string strNewpharmacology = GetPharmacology(temp.Pharmacology);
            string strNewOrgCateGory = temp.Extended2;
            if (SysMemory.Instance.strOldPharmacology == "" && SysMemory.Instance.strOldOrgCateGory == "")
            {
                SysMemory.Instance.strOldPharmacology = strNewpharmacology;
                SysMemory.Instance.strOldOrgCateGory = strNewOrgCateGory;
            }
            string strVoice = "";
            if (SysMemory.Instance.strOldPharmacology != strNewpharmacology)
            {
                isStop = true;
                strVoice = string.Format("开始由{0}切换到{1}", SysMemory.Instance.strOldPharmacology, strNewpharmacology);
                SysMemory.Instance.strOldPharmacology = strNewpharmacology;
                //语音播报
                MainToolUtil.VoiceMessage(strVoice);
                if (SysMemory.Instance.strOldOrgCateGory != strNewOrgCateGory)
                {
                    SysMemory.Instance.strOldOrgCateGory = strNewOrgCateGory;
                    strVoice = "科室切换啦";
                    MainToolUtil.VoiceMessage(strVoice);
                }
            }
            else
            {
                if (SysMemory.Instance.strOldOrgCateGory != strNewOrgCateGory)
                {
                    isStop = true;
                    SysMemory.Instance.strOldOrgCateGory = strNewOrgCateGory;
                    strVoice = "科室切换啦";
                    MainToolUtil.VoiceMessage(strVoice);
                }
            }
        }
        public void MentionDrugChange(DsPrescriptionDetail temp,ref bool isChangeDrug)
        {
            string strNewMainDrug = temp.MainDrugName;
            if (SysMemory.Instance.strOldMainDrug == "")
            {
                SysMemory.Instance.strOldMainDrug = strNewMainDrug;
            }
            string strVoice = "";
            if (SysMemory.Instance.strOldMainDrug != strNewMainDrug)
            {
                strVoice = "请换筐";
                if (temp.ScheduleID == "XS")//针对于宿迁的XS批次处理
                    strVoice = "换科室啦";
                SysMemory.Instance.strOldMainDrug = strNewMainDrug;
                //语音播报
                MainToolUtil.VoiceMessage(strVoice);
                isChangeDrug = true;
            }
        }
        #endregion 
    }
}
