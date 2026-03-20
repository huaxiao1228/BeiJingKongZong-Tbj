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
    public class MSysDictionaryServer : IMSysDictionary
    {
        #region IMSysDictionary 成员
        public List<MSysDictionary> GetSysDictionaryModel(string Code)
        {
            try
            {
                List<MSysDictionary> list = new List<MSysDictionary>();
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" SELECT");
                strSql.Append("	d.CategoryID,");
                strSql.Append("	d.DictionaryID,");
                strSql.Append("	d.DictionaryKey,");
                strSql.Append("	d.DictionaryValue,");
                strSql.Append("	d.IsEnable,");
                strSql.Append("	d.Remark");
                strSql.Append(" FROM");
                strSql.Append("	sys_dictionary d");
                strSql.Append(" LEFT JOIN sys_dictionary_category c ON c.CategoryID = d.CategoryID");
                strSql.Append(" WHERE");
                strSql.Append("	d.IsEnable = 1");
                strSql.AppendFormat(" AND c. CODE = '{0}'", Code);
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    MSysDictionary model = new MSysDictionary();
                    model.CategoryID = reader["CategoryID"].ToString();
                    model.DictionaryID = reader["DictionaryID"].ToString();
                    model.DictionaryKey = reader["DictionaryKey"].ToString();
                    model.DictionaryValue = reader["DictionaryValue"].ToString();
                    list.Add(model);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, Util.ReturnExceptInfo(ex)));
                return new List<MSysDictionary>();
            }
        }
        #endregion
    }
}
