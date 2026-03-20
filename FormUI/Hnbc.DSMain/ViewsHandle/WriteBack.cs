using Hnbc.Access.BusinessServer;
using Hnbc.DSMain.Common;
using Hnbc.DSMain.GroupModel;
using Hnbc.Models;
using Hnbc.Tools.Logs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
namespace Hnbc.DSMain.ViewsHandle
{
    //数据回传，添加贴标记录
    public class WriteBack
    {
        #region 单例模式
        static object _lock = new object();
        static WriteBack _instance;
        public static WriteBack Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new WriteBack();
                        }
                    }
                }
                return _instance;
            }
        }
        #endregion
        // 启动线程 异步回传数据给Pivas
        public void StartThread()
        {
            Thread callBackThread = new Thread(CallBackStatus) { IsBackground = true };
            callBackThread.Start();
        }
        #region 构造函数
        #endregion
        private DsRecordBusiness _dsRecordBusiness = new DsRecordBusiness();
        //存储需要更新的处方信息队列
        private Queue CallBackQueue = Queue.Synchronized(new Queue());
        //添加回传队列
        public void AddQueue(object queue)
        {
            try
            {
                CallBackQueue.Enqueue(queue);
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
            }
        }
        //数据回传
        public void CallBackStatus()
        {
            while (true)
            {
                switch (Config.Instance.HospitalType)
                {
                    case HospitalType.Default:
                        DefaultCallBack();
                        break;
                    case HospitalType.SuQian:
                        SuQianCallBack();
                        break;
                    case HospitalType.XuChang:
                        XuChangCallBack();
                        break;
                    case HospitalType.ShunDe:
                        ShunDeCallBack();
                        break;
                    case HospitalType.ZhangZhouSY:
                        ZhangZhouCallBack();
                        break;
                    case HospitalType.SheYang:
                        SheYangCallBack();
                        break;
                    case HospitalType.ZheJiangZL:
                        ZheJiangZLCallBack();
                        break;
                    case HospitalType.ZhuMaDian:
                        ZhuMadianCallBack();
                        break;
                    default:
                        break;
                }
                //否则就发生死锁
                Thread.Sleep(500); //暂时定位500ms
            }
        }
        /// <summary>
        /// 保存贴标记录
        /// </summary>
        /// <param name="detail"></param>
        private void SaveLabelRecord(DsPrescriptionDetail detail)
        {
            DsRecord record = new DsRecord();
            record.RecordID = Guid.NewGuid().ToString("N");
            record.OpUserID = OwnerUser.Instance.CurrentLoginUser.UserID;
            record.LabelID = detail.PrescriptionID;
            record.LabelState = detail.PrescriptionStatus;
            record.CreateTime = DateTime.Now;
            record.DrugID = detail.DrugID;
            record.PrescriptionID = detail.PrescriptionID;
            record.BatchName = detail.ScheduleName;
            record.PrintNum = detail.PrintNum.ToString();
            _dsRecordBusiness.AddRecord(record);
            ServerLog.Instance.MainLog.Info(string.Format("保存贴标记录：{0}；结果：{1}", detail.PrescriptionID, detail.PrescriptionStatus));
        }
        //宿迁回传
        void SuQianCallBack()
        {
            try
            {
                Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail> keyValue = CallBackQueue.Count > 0 ? (Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail>)CallBackQueue.Dequeue() : null;
                string callBackUrl = "http://172.17.14.43:8089/api/pivas/PivasService?MethodName=UpdateLabelPrintStatus&JsonObject={\"AuthorKey\":\"HaiChuan\",\"AuthorValue\":\"ef773ba39dda82d748f317dcc8575b2c\",\"OrderID\": \"PrescriptionID\",\"PrintBatch\":\"PrintBatchNum\",\"PrintIndex\":PrintIndexNum,\"PrintUser\":\"PrintUserId\",\"User1\":\"\",\"User2\":\"\"}";
                if (keyValue != null)
                {
                    Dictionary<MenstruumGroup, List<DsPrescriptionDetail>> _currentGroupDsPrescriptionDetail = keyValue.Keys.First();
                    DsPrescriptionDetail modityDetail = keyValue[_currentGroupDsPrescriptionDetail];
                    //处方ID，对应 OrderID
                    string PrescriptionID = modityDetail.PrescriptionID;
                    //打印顺序  对应 PrintIndex
                    string PrintIndexNum = modityDetail.PrintNum.ToString();
                    //打印人 对应 PrintUser
                    string PrintUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
                    //打印标识 对应PrintBatchNum  机器标识+当前日期+一批开始打印的随时数
                    string printBatch = string.Format("{0}_{1}_{2}_{3}", ConfigUtil.Instance.MachineNo, DateTime.Now.ToString("yyyy-MM-dd"), _currentGroupDsPrescriptionDetail.Keys.First().ScheduleId, _currentGroupDsPrescriptionDetail.Keys.First().MenstruumDrugId);
                    //回传url
                    string url = callBackUrl.Replace("PrescriptionID", PrescriptionID).Replace("PrintIndexNum", PrintIndexNum).Replace("PrintUserId", PrintUserId).Replace("PrintBatchNum", printBatch);
                    string strReturn = DbHelperWebServer.GetJsonResult(url);
                    //成功就返回一个“OK”
                    if (strReturn != "\"ok\"")
                    {
                        string message = string.Format("调用回传接口处错误，返回值{0},处方ID是：{1}", strReturn, PrescriptionID);
                        ServerLog.Instance.MainLog.Info(string.Format("{0} {1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
                    }
                    //保存贴标记录
                    SaveLabelRecord(modityDetail);
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }
        //默认回传方法
        void DefaultCallBack()
        {
        }
        //许昌市立医院回传
        void XuChangCallBack()
        {
            try
            {
                Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail> keyValue = CallBackQueue.Count > 0 ? (Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail>)CallBackQueue.Dequeue() : null;
                string callBackUrl = "http://128.128.128.37:8001/api/pivas/PivasService?MethodName=UpdateLabelPrintStatus&JsonObject={\"AuthorKey\":\"HaiChuan\",\"AuthorValue\":\"2179af9b5088cfdf7259951774f3746e\",\"OrderID\": \"PrescriptionID\",\"PrintBatch\":\"PrintBatchNum\",\"PrintIndex\":PrintIndexNum,\"PrintUser\":\"PrintUserId\",\"User1\":\"\",\"User2\":\"\"}";
                if (keyValue != null)
                {
                    Dictionary<MenstruumGroup, List<DsPrescriptionDetail>> _currentGroupDsPrescriptionDetail = keyValue.Keys.First();
                    DsPrescriptionDetail modityDetail = keyValue[_currentGroupDsPrescriptionDetail];
                    //处方ID，对应 OrderID
                    string PrescriptionID = modityDetail.PrescriptionID;
                    //打印顺序  对应 PrintIndex
                    string PrintIndexNum = modityDetail.PrintNum.ToString();
                    //打印人 对应 PrintUser
                    string PrintUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
                    //打印标识 对应PrintBatchNum  机器标识+当前日期+一批开始打印的随时数
                    string printBatch = string.Format("{0}_{1}_{2}_{3}", ConfigUtil.Instance.MachineNo, DateTime.Now.ToString("yyyy-MM-dd"), _currentGroupDsPrescriptionDetail.Keys.First().ScheduleId, _currentGroupDsPrescriptionDetail.Keys.First().MenstruumDrugId);
                    //回传url
                    string url = callBackUrl.Replace("PrescriptionID", PrescriptionID).Replace("PrintIndexNum", PrintIndexNum).Replace("PrintUserId", PrintUserId).Replace("PrintBatchNum", printBatch);
                    string strReturn = DbHelperWebServer.GetJsonResult(url);
                    //成功就返回一个“OK”
                    if (strReturn != "\"ok\"")
                    {
                        string message = string.Format("调用回传接口处错误，返回值{0},处方ID是：{1}", strReturn, PrescriptionID);
                        ServerLog.Instance.MainLog.Info(string.Format("{0} {1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
                    }
                    //保存贴标记录
                    SaveLabelRecord(modityDetail);
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }
       

        /// <summary>
        /// 空总回传
        /// </summary>
        void ZhuMadianCallBack()
        {
            try
            {
                DsPrescriptionDetail pre = CallBackQueue.Count > 0 ? CallBackQueue.Dequeue() as DsPrescriptionDetail : null;
                if (pre != null)
                {
                    //保存贴标记录
                    SaveLabelRecord(pre);
                    string callBackUrl = ConfigurationManager.AppSettings["callBackUrl"].ToString();

                    string data = "<Root><MethodName>Hc_callback</MethodName><JsonObject><AuthorKey>HaiChuan</AuthorKey><AuthorValue>2179af9b50XXXXXX</AuthorValue><Type>1</Type><UserName>" + OwnerUser.Instance.CurrentLoginUser.EmployeeName + "</UserName><ExecDateTime>" + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "</ExecDateTime><PrescriptionID>" + pre.PrescriptionID + "</PrescriptionID></JsonObject></Root>";
                    string jsonString = "";
                    jsonString = DbHelperWebServer.PostJsonResult(callBackUrl, data);
                    jsonString = jsonString.Replace("null", "\"\"");
                    ServerLog.Instance.MainLog.Info(string.Format("回传返回结果：{0}", jsonString));
                    CallBackResult result = new CallBackResult();
                    result = (CallBackResult)DbHelperWebServer.JsonToObject(jsonString, result);
                 
                    if (null != result)
                    {
                        if (result.code == "0")
                            _dsRecordBusiness.UpdateIsBack(pre.LabelBarCode);
                       
                    }
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                OwnerLog.Instance.MainLog.Error(string.Format("{0}{1}",
                    System.Reflection.MethodBase.GetCurrentMethod().Name, message));
            }
        }
        /// <summary>
        /// 顺德回传
        /// </summary>
        void ShunDeCallBack()
        {
            try
            {
                DsPrescriptionDetail pre = CallBackQueue.Count > 0 ? CallBackQueue.Dequeue() as DsPrescriptionDetail : null;
              //  Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail> keyValue = CallBackQueue.Count > 0 ? (Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail>)CallBackQueue.Dequeue() : null;
                if (pre != null)
                {
                    //Dictionary<MenstruumGroup, List<DsPrescriptionDetail>> _currentGroupDsPrescriptionDetail = keyValue.Keys.First();
                    //DsPrescriptionDetail modityDetail = keyValue[_currentGroupDsPrescriptionDetail];
                    string Result2;
                    string Msg;
                    string BarCode = pre.LabelBarCode;
                    string PrintUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;

                    //保存贴标记录
                    SaveLabelRecord(pre);

                    PrescriptionCallBack pcallBack = new PrescriptionCallBack();
                    pcallBack.CheckPre(BarCode, PrintUserId, out Result2, out Msg);
                    string message = string.Format("回传：{0} {1} {2}", pre.LabelBarCode,PrintUserId, Result2);
                    ServerLog.Instance.MainLog.Info(message + Msg);
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }
        void ZhangZhouCallBack()
        {
            try
            {

                Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail> keyValue = CallBackQueue.Count > 0 ? (Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail>)CallBackQueue.Dequeue() : null;
                string callBackUrl = "http://13.18.1.63:8088/api/pivas/PivasService?MethodName=UpdateLabelPrintStatus&JsonObject={\"AuthorKey\":\"HaiChuan\",\"AuthorValue\":\"f4bf2d8b65916915e28aed75af693a9d\",\"OrderID\": \"PrescriptionID\",\"PrintBatch\":\"PrintBatchNum\",\"PrintIndex\":PrintIndexNum,\"PrintUser\":\"PrintUserId\",\"User1\":\"\",\"User2\":\"\"}";
                if (keyValue != null)
                {
                    Dictionary<MenstruumGroup, List<DsPrescriptionDetail>> _currentGroupDsPrescriptionDetail = keyValue.Keys.First();
                    DsPrescriptionDetail modityDetail = keyValue[_currentGroupDsPrescriptionDetail];
                    //保存贴标记录
                    SaveLabelRecord(modityDetail);
                    //处方ID，对应 OrderID
                    string PrescriptionID = modityDetail.PrescriptionID;
                    //打印顺序  对应 PrintIndex
                    string PrintIndexNum = modityDetail.PrintNum.ToString();
                    //打印人 对应 PrintUser
                    string PrintUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
                    //打印标识 对应PrintBatchNum  机器标识+当前日期+一批开始打印的随时数
                    string printBatch = string.Format("{0}_{1}_{2}_{3}", ConfigUtil.Instance.MachineNo, DateTime.Now.ToString("yyyy-MM-dd"), _currentGroupDsPrescriptionDetail.Keys.First().ScheduleId, _currentGroupDsPrescriptionDetail.Keys.First().MenstruumDrugId);
                    //回传url
                    string url = callBackUrl.Replace("PrescriptionID", PrescriptionID).Replace("PrintIndexNum", PrintIndexNum).Replace("PrintUserId", PrintUserId).Replace("PrintBatchNum", printBatch);
                    string strReturn = DbHelperWebServer.GetJsonResult(url);
                    //成功就返回一个“OK”
                    if (strReturn != "\"ok\"")
                    {
                        string message = string.Format("调用回传接口处错误，返回值{0},处方ID是：{1}", strReturn, PrescriptionID);
                        ServerLog.Instance.MainLog.Info(string.Format("{0} {1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
                    }
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }
        void SheYangCallBack()
        {
            try
            {
                Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail> keyValue = CallBackQueue.Count > 0 ? (Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail>)CallBackQueue.Dequeue() : null;
                string callBackUrl = "http://172.16.8.91:8040/api/pivas/PivasService?MethodName=UpdateLabelPrintStatus&JsonObject={\"AuthorKey\":\"HaiChuan\",\"AuthorValue\":\"f7c9b024806ff6e27154b35706bb1631\",\"OrderID\": \"PrescriptionID\",\"PrintBatch\":\"PrintBatchNum\",\"PrintIndex\":PrintIndexNum,\"PrintUser\":\"PrintUserId\",\"User1\":\"\",\"User2\":\"\"}";
                if (keyValue != null)
                {
                    Dictionary<MenstruumGroup, List<DsPrescriptionDetail>> _currentGroupDsPrescriptionDetail = keyValue.Keys.First();
                    DsPrescriptionDetail modityDetail = keyValue[_currentGroupDsPrescriptionDetail];
                    //保存贴标记录
                    SaveLabelRecord(modityDetail);
                    //处方ID，对应 OrderID
                    string PrescriptionID = modityDetail.PrescriptionID;
                    //打印顺序  对应 PrintIndex
                    string PrintIndexNum = modityDetail.PrintNum.ToString();
                    //打印人 对应 PrintUser
                    string PrintUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
                    //打印标识 对应PrintBatchNum  机器标识+当前日期+一批开始打印的随时数
                    string printBatch = string.Format("{0}_{1}_{2}_{3}", ConfigUtil.Instance.MachineNo, DateTime.Now.ToString("yyyy-MM-dd"), _currentGroupDsPrescriptionDetail.Keys.First().ScheduleId, _currentGroupDsPrescriptionDetail.Keys.First().MenstruumDrugId);
                    //回传url
                    string url = callBackUrl.Replace("PrescriptionID", PrescriptionID).Replace("PrintIndexNum", PrintIndexNum).Replace("PrintUserId", PrintUserId).Replace("PrintBatchNum", printBatch);
                    string strReturn = DbHelperWebServer.GetJsonResult(url);
                    //成功就返回一个“OK”
                    if (strReturn != "\"ok\"")
                    {
                        string message = string.Format("调用回传接口处错误，返回值{0},处方ID是：{1}", strReturn, PrescriptionID);
                        ServerLog.Instance.MainLog.Info(string.Format("{0} {1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
                    }
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }

        void ZheJiangZLCallBack()
        {
            //if (string.IsNullOrEmpty(CKID)) CKID = "1220";
            //浙江肿瘤
            try
            {
                DsPrescriptionDetail modityDetail = CallBackQueue.Count > 0 ? (DsPrescriptionDetail)CallBackQueue.Dequeue() : null;
                if (modityDetail != null)
                {
                    //保存贴标记录
                    SaveLabelRecord(modityDetail);
                    SysMemory.Instance.CallBackCount++;
                    //处方ID，对应 OrderID
                    OwnerLog.Instance.MainLog.Info("调用PID：" + modityDetail.PrescriptionID + "-" + SysMemory.Instance.CallBackCount);

                    //回传url
                    string url = "http://192.168.70.239:9002/YKF-FAYAO/V1/YKFYiZhuFTY/JingMaiPShuYeDaYinYW";
                    // string cont = "{\"shuYeDH\":\"" + pre.Extend1 + "\",\"shuYeTMCODE\":\"" + pre.LabelBarCode + "\",\"chuCangCKID\":\"" + CKID + "\",\"caoZuoRenId\":\"" + OwnerUser.Instance.CurrentLoginUser.EmployeeID + "\",\"kuoZhanXX\":\"\"}";
                    string cont = "{\"shuYeDHS\":[\"" + modityDetail.PrescriptionID + "\"],\"daYinLX\":\"1\",\"caoZuoRenId\":\"" + OwnerUser.Instance.CurrentLoginUser.EmployeeID + "\",\"kuoZhanXX\":\"HEDUI\"}";//贴标。
                    // string strReturn = DbHelperWebServer.PostRequestCall(url, cont, pre.LabelBarCode);
                    string strReturn = DbHelperWebServer.PostRequestCall(url, cont, modityDetail.PrescriptionID);
                    OwnerLog.Instance.MainLog.Info("调用参数：" + cont + " - 回传返回结果: " + strReturn);
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                OwnerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }

    }
}
