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
    public class DsPrintDetServer : IDsPrintDet
    {
        #region IDsPrintDet 成员
        public List<DSPrintDet> GetPrintDetList()
        {
            try
            {
                List<DSPrintDet> list = new List<DSPrintDet>();
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" SELECT");
                strSql.Append("	PrintTemplateID,");
                strSql.Append("	LabelField,");
                strSql.Append("	FieldName");
                strSql.Append(" FROM");
                strSql.Append("	tbj_printdet");
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    DSPrintDet model = new DSPrintDet();
                    model.FieldName = reader["FieldName"].ToString();
                    model.PrintTemplateID = reader["PrintTemplateID"].ToString();
                    model.LabelField = reader["LabelField"].ToString();
                    list.Add(model);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, Util.ReturnExceptInfo(ex)));
                return new List<DSPrintDet>();
            }
        }
        #endregion
    }
}
