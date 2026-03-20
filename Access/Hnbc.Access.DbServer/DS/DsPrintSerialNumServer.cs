using Hnbc.Access.DbServer.DBUtility;
using Hnbc.Access.IServer.DS;
using Hnbc.Models.DS;
using Hnbc.Tools.Logs;
using MySql.Data.MySqlClient;
using System;
using System.Text;
namespace Hnbc.Access.DbServer
{
    public class DsPrintSerialNumServer : IDsPrintSerialNum
    {
        #region IDsPrintSerialNum 成员
        public DsPrintSerialNum GetPrintSerialNumByMachineId(string machineId)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" SELECT");
                strSql.Append("	id,");
                strSql.Append("	RefreshTime,");
                strSql.Append("	PrintNum,");
                strSql.Append("	MachineID");
                strSql.Append(" FROM");
                strSql.Append("	tbj_printserialnum");
                strSql.Append(" WHERE");
                strSql.AppendFormat(" MachineId ='{0}'", machineId);
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                DsPrintSerialNum model = new DsPrintSerialNum();
                while (reader.Read())
                {
                    model.Id = reader["id"].ToString();
                    model.MachineID = reader["MachineID"].ToString();
                    model.PrintNum = reader["PrintNum"].ToString();
                    model.RefreshTime = Convert.ToDateTime(reader["RefreshTime"]);
                }
                reader.Close();
                return model;
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, Util.ReturnExceptInfo(ex)));
                return new DsPrintSerialNum();
            }
        }
        public bool UpdatePrintSerialNum(DsPrintSerialNum model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("UPDATE tbj_printserialnum SET ");
                strSql.AppendFormat(" RefreshTime='{0}',", model.RefreshTime);
                strSql.AppendFormat(" PrintNum='{0}' ", model.PrintNum);
                strSql.AppendFormat(" WHERE (Id='{0}')", model.Id);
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
        #endregion
    }
}
