using Hnbc.Access.DbServer.DBUtility;
using Hnbc.Access.IServer;
using Hnbc.Models;
using Hnbc.Tools.Logs;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;
namespace Hnbc.Access.DbServer
{
    public class DsRecordServer : IDsRecord
    {
        #region IDsRecord 成员
        ///<summary>
        ///是否存在
        ///</summary>
        ///<param name="recordId"></param>
        ///<returns></returns>
        public bool ExistRecord(string recordId)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" SELECT");
                strSql.Append(" count(1)");
                strSql.Append(" FROM");
                strSql.Append("	tbj_record");
                strSql.Append(" where ");
                strSql.AppendFormat(" BatchNo = '{0}'  ", recordId);
                return DbHelperMySQL.Exists(strSql.ToString());
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, Util.ReturnExceptInfo(ex)));
                return false;
            }
            throw new NotImplementedException();
        }
        public bool UpdateIsBack(string LabelBarCode)
        {
            try
            {
                string strSql = String.Format("Update jp_prescription set IsBackTb=1 where  LabelBarCode ='{0}'", LabelBarCode);

                int rows = DbHelperMySQL.ExecuteSql(strSql);

                if (rows > 0)
                    return true;
                else
                    return false;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        ///<summary>
        ///增加一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        public bool AddRecord(DsRecord model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("  INSERT INTO tbj_record (");
                strSql.Append(" RecordID,");
                strSql.Append(" PrescriptionID,");
                strSql.Append(" DrugID,");
                strSql.Append(" LabelID,");
                strSql.Append(" BatchName,");
                strSql.Append(" LabelState,");
                strSql.Append(" PrintNum,");
                strSql.Append(" CreateTime,");
                strSql.Append(" OpUserID");
                strSql.Append(" )");
                strSql.Append(" VALUES");
                strSql.AppendFormat(" ('{0}',", model.RecordID);
                strSql.AppendFormat(" '{0}',", model.PrescriptionID);
                strSql.AppendFormat(" '{0}',", model.DrugID);
                strSql.AppendFormat(" '{0}',", model.LabelID);
                strSql.AppendFormat(" '{0}',", model.BatchName);
                strSql.AppendFormat(" '{0}',", model.LabelState);
                strSql.AppendFormat(" '{0}',", model.PrintNum);
                strSql.AppendFormat(" '{0}',", model.CreateTime);
                strSql.AppendFormat(" '{0}')", model.OpUserID);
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
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, Util.ReturnExceptInfo(ex)));
                return false;
            }
            throw new NotImplementedException();
        }
        ///<summary>
        ///删除记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        public bool UpdateRecord(DsRecord model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" UPDATE tbj_record SET ");
                strSql.AppendFormat(" PrescriptionID ='{0}',", model.PrescriptionID);
                strSql.AppendFormat(" DrugID ='{0}',", model.DrugID);
                strSql.AppendFormat(" LabelID='{0}',", model.LabelID);
                strSql.AppendFormat(" BatchName='{0}',", model.BatchName);
                strSql.AppendFormat(" LabelState ='{0}',", model.LabelState);
                strSql.AppendFormat(" CreateTime ='{0}',", model.CreateTime);
                strSql.AppendFormat(" OpUserID ='{0}' ", model.OpUserID);
                strSql.AppendFormat(" WHERE ( RecordID ='{0}')", model.RecordID);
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
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, Util.ReturnExceptInfo(ex)));
                return false;
            }
            throw new NotImplementedException();
        }
        public List<DsRecord> GetRecordByInfo(DateTime startTime, DateTime endTime, string batchName, string printNum, string lableBarCode)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" SELECT ");
                strSql.Append(" tec.BatchName, ");
                strSql.Append(" tec.CreateTime, ");
                strSql.Append(" tec.DrugId, ");
                strSql.Append(" tec.LabelID, ");
                strSql.Append(" tec.LabelState, ");
                strSql.Append(" tec.PrescriptionId, ");
                strSql.Append(" tec.RecordId, ");
                strSql.Append(" spp.PatientName, ");
                strSql.Append(" spp.PatientAge, ");
                strSql.Append(" sd.DrugName, ");
                strSql.Append(" sd.DrugSPEC, ");
                strSql.Append(" sem.EmployeeName, ");
                strSql.Append(" jpp.BedNo, ");
                strSql.Append(" os.OrganizationName, ");
                strSql.Append(" jpp.LabelBarCode, ");
                strSql.Append(" tec.PrintNum ");
                strSql.Append(" FROM ");
                strSql.Append("	tbj_record tec ");
                strSql.Append(" LEFT JOIN jp_prescription jpp ON jpp.PrescriptionID = tec.PrescriptionId");
                strSql.Append(" LEFT JOIN sys_patient spp ON spp.PatientID = jpp.PatientID");
                strSql.Append(" LEFT JOIN sys_drug sd ON sd.HisDrugID = tec.DrugId");
                strSql.Append(" LEFT JOIN sys_user sus ON sus.UserId = tec.OpUserId");
                strSql.Append(" LEFT JOIN sys_employee sem ON sem.EmployeeID = sus.EmployeeId");
                strSql.Append(" LEFT JOIN sys_organization os ON os.HISOrganizationID = jpp.OrganizationID");
                strSql.Append(" WHERE");
                strSql.AppendFormat("  tec.CreateTime>='{0}' ", startTime);
                strSql.AppendFormat("  AND tec.CreateTime<='{0}' ", endTime);
                if (!string.IsNullOrWhiteSpace(printNum))
                {
                    strSql.AppendFormat("  AND( tec.PrintNum = '{0}') ", printNum);
                }
                if (!string.IsNullOrWhiteSpace(lableBarCode))
                {
                    strSql.AppendFormat("  AND( jpp.LabelBarCode LIKE '%{0}%') ", lableBarCode);
                }
                if (!string.IsNullOrWhiteSpace(batchName) && batchName != "全部")
                {
                    strSql.AppendFormat(" AND tec.BatchName LIKE '%{0}%'", batchName);
                }
                strSql.AppendFormat(" order by  tec.CreateTime desc ");
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                List<DsRecord> list = new List<DsRecord>();
                while (reader.Read())
                {
                    DsRecord info = new DsRecord();
                    info.BatchName = reader["BatchName"].ToString();
                    info.CreateTime = Convert.ToDateTime(reader["CreateTime"].ToString());
                    info.DrugID = reader["DrugID"].ToString();
                    info.LabelID = reader["LabelID"].ToString();
                    info.LabelState = reader["LabelState"].ToString();
                    info.PrescriptionID = reader["PrescriptionID"].ToString();
                    info.RecordID = reader["RecordID"].ToString();
                    info.PatientName = reader["PatientName"].ToString();
                    info.PatientAge = reader["PatientAge"].ToString();
                    info.DrugName = reader["DrugName"].ToString();
                    info.DrugSpec = reader["DrugSpec"].ToString();
                    info.EmployeeName = reader["EmployeeName"].ToString();
                    info.BedNo = reader["BedNo"].ToString();
                    info.OrganizationName = reader["OrganizationName"].ToString();
                    info.PrintNum = reader["PrintNum"].ToString();
                    info.LabelBarCode = reader["LabelBarCode"].ToString();
                    list.Add(info);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, Util.ReturnExceptInfo(ex)));
                return new List<DsRecord>();
            }
        }
        #endregion
    }
}
