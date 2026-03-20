using Beetle;
using Hnbc.DSMain.Print;
using Hnbc.DSMain.Views.OCRVision;
using Hnbc.Models;
using Hnbc.Protocol.SerialCode.DS;
using Hnbc.Tools.Logs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Ink;

namespace Hnbc.DSMain.Common
{
    public class LabelQueueProc
    {
        //切换科室
        public Func<DsPrescriptionDetail, bool, bool> OnOrgCateGoryChange;
        //切换主药
        public Action<DsPrescriptionDetail> OnMainDrugChange;

        // 贴标完成
        public Action<DsPrescriptionDetail> OnBatchCompleteArgs;
        // 贴标中
        public Action<DsPrescriptionDetail> OnBatchLabelingArgs;
        //识别NG
        public Action<DsPrescriptionDetail> OnBatchNGArgs;
        //识别NG
        public Action<DsPrescriptionDetail> OnBatchTDArgs;
        // 模板路径
        // 当前需要贴标的数据
        private DsPrescriptionDetail _currentDsPrescriptionDetaile = new DsPrescriptionDetail();
        /// 当前需要贴标的处方详情信息
        public List<DsPrescriptionDetail> CurrentDsPrescriptionDetailDatas = new List<DsPrescriptionDetail>();
        // 接收当前PLC返回指令信息时间
        private DateTime _receivePLCTime = DateTime.Now;
        /// 接收PLC返回指令时间差
        private double _receivePLCTimeDiff = 0;
        #region  单例
        private static LabelQueueProc instance;
        // 单例
        public static LabelQueueProc Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new LabelQueueProc();
                }
                return instance;
            }
            set { instance = value; }
        }
        #endregion
        //消息队列，用于存储接收到的消息
        private Queue msgQueue = Queue.Synchronized(new Queue());
        private Queue msgQueueOld = Queue.Synchronized(new Queue());

        int sendTimes = 1;
        int okTimes = 1;
        /// <summary>
        /// 队列数据
        /// </summary>
        public int QueueCount
        {
            get { return this.msgQueue.Count; }
        }

        string IsVision = ConfigUtil.Instance.IsVision;//System.Configuration.ConfigurationManager.AppSettings["IsVision"];
        private LabelQueueProc()
        {
            SerialAgrMian.Instance.OnReceivePlcProtocolArgs = OnReceivePLCProtocolArgs;
        }

       
        // PLC接收到可以贴标
        public void OnReceivePLCProtocolArgs(object sender, ReceiveProtocol args)
        {
            ServerLog.Instance.MainLog.Error("感应.");
            //接收信息处，定时器时间进行赋值
            SysMemory.Instance.ReceiveInfoTime = DateTime.Now;
            try
            {
                bool isLastData = false;
                bool result = false;

                //首先判断是否是最后一条数据，如果是最后一条数据，该流程最后结束后需要更新溶媒贴标完成事件
                if (msgQueue.Count == 1)
                {
                    isLastData = true;
                }
                int zsdTime = ConfigUtil.Instance.ZsdTime;
                TimeSpan timeDiff1 = DateTime.Now - _receivePLCTime;
                if (timeDiff1.TotalMilliseconds <= zsdTime)//小于时间差内再次接收到PLC信号，默认丢弃
                {
                    ServerLog.Instance.MainLog.Info("溶媒间距太小:" + _currentDsPrescriptionDetaile.DrugGYZZ + "-" + _currentDsPrescriptionDetaile.PrescriptionID);
                    if (null != OnBatchTDArgs)
                        OnBatchTDArgs(_currentDsPrescriptionDetaile);
                    return;
                }
                //获取队列中的消息，该方法按照先进先出原则返回消息对象
                _currentDsPrescriptionDetaile = msgQueue.Count > 0 ? msgQueue.Dequeue() as DsPrescriptionDetail : null;
                if (_currentDsPrescriptionDetaile != null)
                {
                    bool containsElementOld = msgQueueOld.Contains(_currentDsPrescriptionDetaile);
                    if (containsElementOld)
                        return;
                    #region 给打印流水号赋值

                    _currentDsPrescriptionDetaile.PrintNum = SysMemory.Instance.PrintNum;
                    //打印时间
                    _currentDsPrescriptionDetaile.PrintDateTime = DateTime.Now.ToString();
                    #endregion
                    //发送规格指令
                    DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(x => x.MenstruumDrugID == _currentDsPrescriptionDetaile.DrugID);
                    //改溶媒接收时间差
                    _receivePLCTimeDiff = Convert.ToInt32(setting.ResponseDelayed) / 20;
                    //打印机的打印延时
                    Thread.Sleep(Convert.ToInt32(setting.PrintTime));
                    TimeSpan timeDiff = DateTime.Now - _receivePLCTime;
                    if (timeDiff.TotalSeconds < _receivePLCTimeDiff)//小于时间差内再次接收到PLC信号，默认丢弃
                        return;
                    //接收
                    _receivePLCTime = DateTime.Now;
                    //换主药的提示
                    if (OnMainDrugChange != null)
                        OnMainDrugChange(_currentDsPrescriptionDetaile);
                    bool IsPass = false;
                    if (_currentDsPrescriptionDetaile.IsVision == 1)
                    {
                        ServerLog.Instance.MainLog.Error("感应" + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                        //if (SysMemory.Instance.CurrentList != null && SysMemory.Instance.CurrentList.Count > 0)
                        //{
                        //    StringMessage resultmessage = new StringMessage();
                        //    for (int i = 0; i < SysMemory.Instance.CurrentList.Count; i++)
                        //    {
                        //        resultmessage.Value = setting.DrugGYZZ + "|" + setting.GuoYaoJuLi + "|" + setting.PiDaiSuDu + "|" + setting.BaoZhuangCaiZhi + "|" + setting.ChuFaWeiJu + "|" + setting.PanDuanWeiShu + "|" + setting.FuZhuPanDuan1 + "|" + setting.FuZhuPanDuan2 + "|||" + DateTime.Now.Ticks.ToString(); //+ "," + _currentDsPrescriptionDetaile.ExtendDetail6;
                        //        //SysMemory.Instance.CurrentList[i].EventArgs.Channel.Send(resultmessage);
                        //        //ServerLog.Instance.MainLog.Error("发送第 [" + sendTimes + "] 次:" + resultmessage.Value + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                        //        //sendTimes++;

                        //        //触发字符识别
                        //        var image = CameraTriggetGanage.Instance.ReadImage();
                        //        result = CameraTriggetGanage.Instance.RunOCRDetect(setting.DrugGYZZ, setting.GuoYaoJuLi, image);
                        //        sendTimes++;
                        //    }
                        //}
                        StringMessage resultmessage = new StringMessage();
                        //for (int i = 0; i < SysMemory.Instance.CurrentList.Count; i++)
                        //{
                        resultmessage.Value = setting.DrugGYZZ + "|" + setting.GuoYaoJuLi + "|" + setting.PiDaiSuDu + "|" + setting.BaoZhuangCaiZhi + "|" + setting.ChuFaWeiJu + "|" + setting.PanDuanWeiShu + "|" + setting.FuZhuPanDuan1 + "|" + setting.FuZhuPanDuan2 + "|||" + DateTime.Now.Ticks.ToString(); //+ "," + _currentDsPrescriptionDetaile.ExtendDetail6;
                                                                                                                                                                                                                                                                                                                  //SysMemory.Instance.CurrentList[i].EventArgs.Channel.Send(resultmessage);
                        ServerLog.Instance.MainLog.Info("国药准字:" + setting.DrugGYZZ);                                                                                                                                                                                                                                                                                    //ServerLog.Instance.MainLog.Error("发送第 [" + sendTimes + "] 次:" + resultmessage.Value + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                                                                                                                                                                                                                                                                                                                                                                        //sendTimes++;
                        var chufajuli = Convert.ToInt32(setting.GuoYaoJuLi) + Convert.ToInt32(setting.ChuFaWeiJu);
                        var sudu = Convert.ToInt32(setting.PiDaiSuDu);
                        var digit = Convert.ToInt32(setting.PanDuanWeiShu);
                        //触发字符识别
                        var image = CameraTriggetGanage.Instance.ReadImage(sudu, Convert.ToInt32(setting.ChuFaWeiJu));
                        result = CameraTriggetGanage.Instance.RunOCRDetect(setting.DrugGYZZ, setting.GuoYaoJuLi, setting.RotateAngle, setting.BrightnessValue, setting.ZoomValue, setting.CutLeft, setting.CutRight, setting.CutUp, setting.CutDown, setting.FuZhuPanDuan1, digit, image);
                        image.Dispose();
                        sendTimes++;
                        //}
                        DateTime cdt = DateTime.Now;
                        if (result)
                        {
                            IsPass = true;
                            ServerLog.Instance.MainLog.Error("成功第 【" + okTimes + "】 次");
                            okTimes++;
                        }
                    }
                    
                    if (_currentDsPrescriptionDetaile.IsVision == 0)
                    {
                        IsPass = true;
                    }
                    if (IsPass)
                    {
                        if (_currentDsPrescriptionDetaile != null)
                        {
                            ServerLog.Instance.MainLog.Info("print: " + _currentDsPrescriptionDetaile.PrescriptionID);
                        }
                        else
                        {
                            ServerLog.Instance.MainLog.Info("print");
                        }
                        #region  打印信息
                        SysMemory.Instance.PrintNum++;
                        if (_currentDsPrescriptionDetaile.IsHistory == "")
                        {
                            SysMemory.Instance.FzPrintNum++;
                            SysMemory.Instance.FzPrintNumAll++;
                            _currentDsPrescriptionDetaile.Printnums = SysMemory.Instance.FzPrintNum.ToString() + "/" + _currentDsPrescriptionDetaile.Printnums;
                            _currentDsPrescriptionDetaile.PrintNumsAll = SysMemory.Instance.FzPrintNumAll.ToString() + "/" + SysMemory.Instance.allQty;
                            _currentDsPrescriptionDetaile.Nos = _currentDsPrescriptionDetaile.Printnums;
                            _currentDsPrescriptionDetaile.AllNos = SysMemory.Instance.FzPrintNumAll.ToString();
                        }
                        else
                        {
                            _currentDsPrescriptionDetaile.Printnums = _currentDsPrescriptionDetaile.Nos;
                            _currentDsPrescriptionDetaile.PrintNumsAll = _currentDsPrescriptionDetaile.AllNos + "/" + SysMemory.Instance.allQty;
                        }
                        _currentDsPrescriptionDetaile.PrintNum = SysMemory.Instance.PrintNum;
                        PrintLabel printLabel = new PrintLabel(_currentDsPrescriptionDetaile);
                        printLabel.Print();
                        msgQueueOld.Enqueue(_currentDsPrescriptionDetaile);//加入已打队列 
                        #endregion
                        //更新内存数据
                        if (OnBatchLabelingArgs != null)
                        {
                            OnBatchLabelingArgs(_currentDsPrescriptionDetaile);
                            msgQueueOld.Clear();
                        }
                        //贴标到最后一条数据了，需要更换溶媒了
                        if (isLastData && OnBatchCompleteArgs != null)
                        {
                            ServerLog.Instance.MainLog.Fatal("贴标到最后一条数据了，需要更换溶媒了:" + _currentDsPrescriptionDetaile.DrugGYZZ + "-" + _currentDsPrescriptionDetaile.PrescriptionID);
                            OnBatchCompleteArgs(_currentDsPrescriptionDetaile);
                        }
                    }
                    else
                    {
                        if (_currentDsPrescriptionDetaile != null)
                        {
                            ServerLog.Instance.MainLog.Info("未处理准字号:" + _currentDsPrescriptionDetaile.DrugGYZZ + "-" + _currentDsPrescriptionDetaile.PrescriptionID);
                            if (!msgQueue.Contains(_currentDsPrescriptionDetaile))
                                msgQueue.Enqueue(_currentDsPrescriptionDetaile);
                            if (null != OnBatchNGArgs)
                                OnBatchNGArgs(_currentDsPrescriptionDetaile);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
            }
        }
        public void TaskProc(object msg)
        {
            try
            {
                if (!msgQueue.Contains(msg))
                    msgQueue.Enqueue(msg);
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
            }
        }
        /// <summary>
        /// 清楚队列
        /// </summary>
        public void ClearQueue()
        {
            try
            {
                this.msgQueue.Clear();
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
            }
        }
    }
}
