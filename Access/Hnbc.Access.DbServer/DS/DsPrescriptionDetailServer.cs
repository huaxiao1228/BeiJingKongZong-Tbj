using Hnbc.Access.DbServer.DBUtility;
using Hnbc.Access.IServer;
using Hnbc.Models;
using Hnbc.Models.DS;
using Hnbc.Tools.Logs;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;
namespace Hnbc.Access.DbServer
{
    public class DsPrescriptionDetailServer : IDsPrescriptionDetail
    {
        #region IDsPrescriptionDetail 成员

        ///<summary>
        ///只获取当天的批号数据
        ///</summary>
        ///<param name="dtTime"></param>
        ///<returns></returns>
        public List<Sschedule> GetListSSchedule(DateTime dtTime, string machineID)
        {
            try
            {
                List<Sschedule> list = new List<Sschedule>();

                //Sschedule itemAll = new Sschedule();
                //itemAll.DocumentNumber = "全部";
                //itemAll.ScheduleID = "全部";
                //itemAll.ScheduleName = "全部";
                //list.Add(itemAll);
                StringBuilder strSql = new StringBuilder();
                strSql.Append("  SELECT ");
                strSql.Append("    ScheduleID, ");
                strSql.Append("    DocumentNumber, ");
                 strSql.Append("    ScheduleName ");
                strSql.Append("  FROM ");
                strSql.Append("    jp_prescription ");
                strSql.Append("  WHERE ");
                strSql.AppendFormat("     FinishTime >= '{0}' ", dtTime.Date);
                strSql.AppendFormat("    AND FinishTime < '{0}' ", dtTime.Date.AddHours(48));
                strSql.AppendFormat(" and (UsedMachineID='{0}' or UsedMachineID='' or UsedMachineID is null)  and PrescriptionStatus=0 ", machineID);
                strSql.Append("  group by DocumentNumber ");
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    Sschedule item = new Sschedule();
                    item.DocumentNumber = reader["DocumentNumber"].ToString();
                    item.ScheduleID = reader["ScheduleID"].ToString();
                    item.ScheduleName = reader["DocumentNumber"].ToString() + "(" + reader["ScheduleName"].ToString() + ")";
                    list.Add(item);
                }
                reader.Close();

                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        ///<summary>
        ///根据时间，状态，批号获取当天的子表数据
        ///</summary>
        ///<param name="stratTime">开始时间</param>
        ///<param name="endTime">结束时间</param>
        ///<param name="prescriptionStatus">状态</param>
        ///<param name="batchName">批号</param>
        ///<returns></returns>
        public List<DsPrescriptionDetail> GetPrescriptionDetailDatas(string stratTime, string endTime, string prescriptionStatus, string batchName, string organizationId)
        {
            return PrescriptionInfo.GetPrescriptionInfo(stratTime, endTime, prescriptionStatus, batchName, organizationId);
        }
        public  List<DsPrescriptionDetail> GetAllDetail(string stratTime, string endTime, string prescriptionStatus, string batchName, string organizationId)
        {
            return PrescriptionInfo.GetAllDetail(stratTime, endTime, prescriptionStatus, batchName, organizationId);
        }
        public bool Updates(string machineID, string Extended3)
        {
            return PrescriptionInfo.Update(machineID, Extended3);
        }
        public bool getIsUsed(string stratTime, string machineID, string Extended3)
        {
            return PrescriptionInfo.getIsUsed(stratTime, machineID, Extended3);
        }
        public List<DsPrescriptionDetail> getNums()
        {
            return PrescriptionInfo.getNums();
        }
        public List<DsPrescriptionDetail> getNums(string stratTime, string endTime, string machinid)
        {
            return PrescriptionInfo.getNums(stratTime, endTime, machinid);
        }
        ///<summary>
        ///更新贴标完成状态
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        public bool UpdatePrescriptionDetailInfo(DsPrescriptionDetail model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("UPDATE jp_prescription SET ");
                strSql.Append(" PrescriptionStatus='2'");
                strSql.AppendFormat(" ,Nos='{0}'", model.Nos);
                strSql.AppendFormat(" ,AllNos={0}", Convert.ToInt32(model.AllNos));
                strSql.Append(" ,PrintCount = PrintCount+1");//打印次数
                strSql.AppendFormat(" WHERE (PrescriptionID='{0}')", model.PrescriptionID);
                int rows = DbHelperMySQL.ExecuteSql(strSql.ToString());
                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return false;
            }
        }
        public bool FillUpdatePrescriptionDetailInfo(string prescriptionId)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("UPDATE jp_prescription SET ");
                strSql.Append(" PrescriptionStatus='0',");
                strSql.Append(" Extended7='0',");
                strSql.Append(" PrintUserName=''");
                strSql.AppendFormat(" WHERE (PrescriptionID='{0}')", prescriptionId);
                int rows = DbHelperMySQL.ExecuteSql(strSql.ToString());
                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
