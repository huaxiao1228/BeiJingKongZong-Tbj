using Hnbc.Access.DbServer.DBUtility;
using Hnbc.Access.IServer.DS;
using Hnbc.Models;
using Hnbc.Tools.Logs;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;
namespace Hnbc.Access.DbServer
{
    public class DsBatchSettingServer : IDsBatchSetting
    {
        #region IDsBatchSetting 成员
        public bool ExistBatchSetting(string scheduleID)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("select count(1) from tbj_batchsetting");
                strSql.Append(" where ");
                strSql.AppendFormat(" ScheduleID = '{0}'  ", scheduleID);
                return DbHelperMySQL.Exists(strSql.ToString());
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, Util.ReturnExceptInfo(ex)));
                return false;
            }
        }
        ///<summary>
        ///新增一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        public bool AddBatchSetting(DsBatchSetting model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" INSERT INTO tbj_batchsetting (");
                strSql.Append(" ScheduleID,");
                strSql.Append(" ScheduleName,");
                strSql.Append(" BatchColor,");
                strSql.Append(" MachineID");
                strSql.Append(" )");
                strSql.Append(" VALUES");
                strSql.Append("(");
                strSql.AppendFormat("  '{0}',", model.ScheduleID);
                strSql.AppendFormat(" '{0}',", model.ScheduleName);
                strSql.AppendFormat(" '{0}',", model.BatchColor);
                strSql.AppendFormat(" '{0}'", model.MachineID);
                strSql.Append(")");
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
                ServerLog.Instance.MainLog.Error(string.Format("{0};方法名称是：{1}", Util.ReturnExceptInfo(ex), new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name));
                return false;
            }
        }
        public bool UpdateBatchSetting(DsBatchSetting model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" UPDATE tbj_batchsetting SET ");
                strSql.AppendFormat(" ScheduleName='{0}',", model.ScheduleName);
                strSql.AppendFormat(" BatchColor='{0}' ", model.BatchColor);
                strSql.AppendFormat("  WHERE (ScheduleID='{0}' AND  MachineID='{1}'  )", model.ScheduleID, model.MachineID);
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
        }
        public bool DeteleBatchSetting(DsBatchSetting model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" DELETE FROM tbj_batchsetting WHERE ");
                strSql.AppendFormat(" ( ScheduleID ='{0}' AND MachineID='{1}'  )", model.ScheduleID, model.MachineID);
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
        }
        public List<DsBatchSetting> GetBatchSettingDatas()
        {
            try
            {
                List<DsBatchSetting> list = new List<DsBatchSetting>();
                StringBuilder strSql = new StringBuilder();
                strSql.Append("	SELECT");
                strSql.Append(" ScheduleName,");
                strSql.Append(" CASE");
                strSql.Append("	WHEN BatchColor = ''");
                strSql.Append("	OR BatchColor IS NULL THEN");
                strSql.Append(" 'System.Windows.Media.Color Green'");//初始化的时候给定一个默认的绿色 （Green）
                strSql.Append("	ELSE");
                strSql.Append(" BatchColor");
                strSql.Append("	END AS BatchColor,");
                strSql.Append("	ScheduleID,");
                strSql.Append("	MachineID");
                strSql.Append("	FROM");
                strSql.Append(" tbj_batchsetting");
                strSql.Append("	ORDER BY");
                strSql.Append(" ScheduleName ASC");
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());

                DsBatchSetting first = new DsBatchSetting();
                first.ScheduleID = "全部";
                first.BatchColor = "Green";
                first.ScheduleName = "全部";
                list.Add(first);
                while (reader.Read())
                {
                    DsBatchSetting model = new DsBatchSetting();
                    model.ScheduleName = reader["ScheduleName"].ToString();
                    model.ScheduleID = reader["ScheduleID"].ToString();
                    model.BatchColor = reader["BatchColor"].ToString();
                    model.MachineID = reader["MachineID"].ToString();
                    if (!string.IsNullOrWhiteSpace(model.BatchColor))
                    {
                        string temp = model.BatchColor.Replace("System.Windows.Media.Color", "");
                        model.BatchBackColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(temp));
                    }
                    list.Add(model);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, Util.ReturnExceptInfo(ex)));
                return new List<DsBatchSetting>();
            }
            throw new NotImplementedException();
        }
        #endregion
        #region IDsBatchSetting 成员
        public List<DsBatchSetting> GetPrecBatchSettingDatas()
        {
            try
            {
                List<DsBatchSetting> list = new List<DsBatchSetting>();
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" SELECT");
                strSql.Append(" jpd.ScheduleID,");
                strSql.Append(" jpd.ScheduleName,");
                strSql.Append(" CASE");
                strSql.Append(" WHEN tj.BatchColor = ''");
                strSql.Append(" OR tj.BatchColor IS NULL THEN");
                strSql.Append(" 'System.Windows.Media.Color Green'");//初始化的时候给定一个默认的绿色
                strSql.Append(" ELSE");
                strSql.Append(" BatchColor");
                strSql.Append(" END AS BatchColor");
                strSql.Append(" FROM");
                strSql.Append(" jp_prescription jpd");
                strSql.Append(" LEFT JOIN tbj_batchsetting tj ON tj.ScheduleID = jpd.ScheduleID");
                strSql.Append(" GROUP BY");
                strSql.Append(" jpd.ScheduleID");
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    DsBatchSetting model = new DsBatchSetting();
                    model.ScheduleID = reader["ScheduleID"].ToString();
                    model.BatchColor = reader["BatchColor"].ToString();
                    model.ScheduleName = reader["ScheduleName"].ToString();
                    list.Add(model);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, Util.ReturnExceptInfo(ex)));
                return new List<DsBatchSetting>();
            }
        }
        #endregion
    }
}
