using Hnbc.Access.DbServer.DBUtility;
using Hnbc.Access.IServer;
using Hnbc.Models;
using Hnbc.Tools.Logs;
using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
namespace Hnbc.Access.DbServer
{
    public class MSysDrugServer : IMSysDrug
    {

        public bool UpdDrugGyzz(string drugID,int IsVision, string gyzz)
        {
            try
            {
                string sql = string.Format("Update sys_drug SET DrugGYZZ='{0}',IsVision={1} where  HISDrugID='{2}';", gyzz,IsVision,drugID);

                int rows = DbHelperMySQL.ExecuteSql(sql);
                if (rows > 0)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
            }
            return false;
        }

        public bool DeleteSysUser(MSysFramUser model)
        {
            try
            {
                List<string> listSQL = new List<string>();
                if (model.UserID != null)
                {
                    string delUser = string.Format(" DELETE FROM sys_user WHERE UserId='{0}' ", model.UserID);
                    listSQL.Add(delUser);
                    string delRole = string.Format(" DELETE FROM sys_user_role WHERE UserId='{0}' ", model.UserID);
                    listSQL.Add(delRole);
                }
                if (model.EmployeeID != null)
                {
                    string updateEmployee = string.Format(" UPDATE sys_employee SET IsEnable=0 WHERE employeeId='{0}' ", model.EmployeeID);
                    listSQL.Add(updateEmployee);
                    string delEDetail = string.Format(" DELETE FROM sys_employee_detail WHERE employeeId='{0}' ", model.EmployeeID);
                    listSQL.Add(delEDetail);

                }

                int rows = DbHelperMySQL.ExecuteSqlTran(listSQL);
                return rows >= listSQL.Count ? true : false;

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public object GetDrugGyzz(string DrugID)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("select DrugGYZZ from sys_drug");
                strSql.Append(" where  HISDrugID=@HISDrugID ");
                MySqlParameter[] parameters = {
					new MySqlParameter("@HISDrugID", MySqlDbType.VarChar,72)};
                parameters[0].Value = DrugID;

                return DbHelperMySQL.GetSingle(strSql.ToString(), parameters);
            }
            catch (Exception)
            {

                return null;
            }
        }
        public bool InsertCaptureDevice(MSysCaptureDevice model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(" INSERT INTO `sys_capturedevice` (`Id`,`CaptureDeviceId`, `CaptureDeviceName`,`ModifyTime`)");
            strSql.AppendFormat(" VALUES({0},'{1}','{2}','{3}')", model.Id, model.CaptureDeviceId, model.CaptureDeviceName, model.ModifyTime);
            strSql.Append("   ON  DUPLICATE  KEY    ");
            strSql.Append("  UPDATE  ");
            strSql.AppendFormat("CaptureDeviceId ='{0}', ", model.CaptureDeviceId);
            strSql.AppendFormat("CaptureDeviceName ='{0}', ", model.CaptureDeviceName);
            strSql.AppendFormat("ModifyTime ='{0}' ", model.ModifyTime);

            try
            {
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
    }
}
