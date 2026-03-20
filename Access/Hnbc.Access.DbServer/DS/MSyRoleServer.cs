using System;
using System.Data;
using System.Text;
using MySql.Data.MySqlClient;
using Hnbc.Models;
using Hnbc.Access.IServer;
using System.Collections.Generic;
using Hnbc.Access.DbServer.DBUtility;


namespace Hnbc.Access.DbServer
{
    /// <summary>
    /// 数据访问类:sys_role
    /// </summary>
    public partial class MSysRoleServer : IMSysRole
    {
        public MSysRoleServer()
        { }
        #region  BasicMethod

        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsSysRole(string RoleID)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from sys_role");
            strSql.Append(" where IsEnable=1 and RoleID=@RoleID ");
            MySqlParameter[] parameters = {
					new MySqlParameter("@RoleID", MySqlDbType.VarChar,36)			};
            parameters[0].Value = RoleID;

            return DbHelperMySQL.Exists(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public MSysRole GetSysRoleModel(string RoleID)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.Append("select RoleID,RoleName,MachineType,RoleType,RoleLevel,Description,IsEnable from sys_role ");
            strSql.Append(" where RoleID=@RoleID ");
            MySqlParameter[] parameters = {
					new MySqlParameter("@RoleID", MySqlDbType.VarChar,36)			};
            parameters[0].Value = RoleID;

            MSysRole model = new MSysRole();
            DataSet ds = DbHelperMySQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return DataRowToSysRoleModel(ds.Tables[0].Rows[0]);
            }
            else
            {
                return null;
            }
        }


        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public MSysRole DataRowToSysRoleModel(DataRow row)
        {
            MSysRole model = new MSysRole();
            if (row != null)
            {
                if (row["RoleID"] != null)
                {
                    model.RoleID = row["RoleID"].ToString();
                }
                if (row["RoleName"] != null)
                {
                    model.RoleName = row["RoleName"].ToString();
                }
                if (row["MachineType"] != null && row["MachineType"].ToString() != "")
                {
                    model.RoleType = int.Parse(row["MachineType"].ToString());
                }
                if (row["RoleType"] != null && row["RoleType"].ToString() != "")
                {
                    model.RoleType = int.Parse(row["RoleType"].ToString());
                }
                if (row["RoleLevel"] != null && row["RoleLevel"].ToString() != "")
                {
                    model.RoleLevel = int.Parse(row["RoleLevel"].ToString());
                }
                if (row["Description"] != null)
                {
                    model.Description = row["Description"].ToString();
                }
                if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
                {
                    if ((row["IsEnable"].ToString() == "1") || (row["IsEnable"].ToString().ToLower() == "true"))
                    {
                        model.IsEnable = true;
                    }
                    else
                    {
                        model.IsEnable = false;
                    }
                }
            }
            return model;
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetSysRoleList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select RoleID,RoleName,MachineType,RoleType,RoleLevel,Description ,dcMachine.DictionaryValue as MachineName,dcRoleType.DictionaryValue as RoleTypeName");
            strSql.Append(" FROM sys_role r ");
            strSql.Append(" LEFT JOIN ");
            strSql.Append(" ( select d.DictionaryKey,d.DictionaryValue ");
            strSql.Append(" from sys_dictionary d  ");
            strSql.Append(" left JOIN sys_dictionary_category dc on dc.CategoryID=d.CategoryID ");
            strSql.Append(" where dc.`Code`='CPLX' ");
            strSql.Append(" ) dcMachine on dcMachine.DictionaryKey=r.MachineType ");
            strSql.Append(" LEFT JOIN ");
            strSql.Append(" ( select d.DictionaryKey,d.DictionaryValue ");
            strSql.Append(" from sys_dictionary d  ");
            strSql.Append(" left JOIN sys_dictionary_category dc on dc.CategoryID=d.CategoryID ");
            strSql.Append(" where dc.`Code`='JSLX' ");
            strSql.Append(" ) dcRoleType on dcRoleType.DictionaryKey=r.RoleType ");
            strSql.Append(" where r.IsEnable=1  ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" and " + strWhere);
            }
            return DbHelperMySQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 获取记录总数
        /// </summary>
        public int GetSysRoleRecordCount(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) FROM sys_role  where IsEnable=1 ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" and " + strWhere);
            }
            object obj = DbHelperMySQL.GetSingle(strSql.ToString());
            if (obj == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(obj);
            }
        }
        /// <summary>
        /// 分页获取数据列表
        /// </summary>
        public DataSet GetSysRoleListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("SELECT * FROM ( ");
            strSql.Append(" SELECT ROW_NUMBER() OVER (");
            if (!string.IsNullOrEmpty(orderby.Trim()))
            {
                strSql.Append("order by T." + orderby);
            }
            else
            {
                strSql.Append("order by T.RoleID desc");
            }
            strSql.Append(")AS Row, T.*  from sys_role T   WHERE T.IsEnable=1 ");
            if (!string.IsNullOrEmpty(strWhere.Trim()))
            {
                strSql.Append(" AND " + strWhere);
            }
            strSql.Append(" ) TT");
            strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
            return DbHelperMySQL.Query(strSql.ToString());
        }

        /*
        /// <summary>
        /// 分页获取数据列表
        /// </summary>
        public DataSet GetList(int PageSize,int PageIndex,string strWhere)
        {
            MySqlParameter[] parameters = {
                    new MySqlParameter("@tblName", MySqlDbType.VarChar, 255),
                    new MySqlParameter("@fldName", MySqlDbType.VarChar, 255),
                    new MySqlParameter("@PageSize", MySqlDbType.Int32),
                    new MySqlParameter("@PageIndex", MySqlDbType.Int32),
                    new MySqlParameter("@IsReCount", MySqlDbType.Bit),
                    new MySqlParameter("@OrderType", MySqlDbType.Bit),
                    new MySqlParameter("@strWhere", MySqlDbType.VarChar,1000),
                    };
            parameters[0].Value = "sys_role";
            parameters[1].Value = "RoleID";
            parameters[2].Value = PageSize;
            parameters[3].Value = PageIndex;
            parameters[4].Value = 0;
            parameters[5].Value = 0;
            parameters[6].Value = strWhere;	
            return DbHelperMySQL.RunProcedure("UP_GetRecordByPage",parameters,"ds");
        }*/

        #endregion  BasicMethod
        #region  ExtensionMethod
        public DataSet GetSysRoleList(string strWhere, string connectstring)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select r.RoleID,r.RoleName,r.MachineType,r.RoleType,r.RoleLevel,r.Description ,dcMachine.DictionaryValue as MachineName,dcRoleType.DictionaryValue as RoleTypeName");
            strSql.Append(" FROM sys_role r ");
            strSql.Append(" LEFT JOIN ");
            strSql.Append(" ( select d.DictionaryKey,d.DictionaryValue ");
            strSql.Append(" from sys_dictionary d  ");
            strSql.Append(" left JOIN sys_dictionary_category dc on dc.CategoryID=d.CategoryID ");
            strSql.Append(" where dc.`Code`='CPLX' ");
            strSql.Append(" ) dcMachine on dcMachine.DictionaryKey=r.MachineType ");
            strSql.Append(" LEFT JOIN ");
            strSql.Append(" ( select d.DictionaryKey,d.DictionaryValue ");
            strSql.Append(" from sys_dictionary d  ");
            strSql.Append(" left JOIN sys_dictionary_category dc on dc.CategoryID=d.CategoryID ");
            strSql.Append(" where dc.`Code`='JSLX' ");
            strSql.Append(" ) dcRoleType on dcRoleType.DictionaryKey=r.RoleType ");
            strSql.Append(" where r.IsEnable=1  ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" and " + strWhere);
            }
            return DbHelperMySQL.Query(strSql.ToString(), connectstring);
        }

        public MSysRole GetSysRoleModelByUserId(string Userid, string MachineID)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(" SELECT sr.Description,sr.IsEnable,sr.MachineType,sr.RoleID,sr.RoleLevel,sr.RoleName,sr.RoleType,");
            strSql.Append(" sur.UserID FROM sys_role sr");
            strSql.Append(" LEFT JOIN sys_user_role sur ON sur.RoleID= sr.RoleID");
            strSql.Append(" LEFT JOIN sys_machine sm ON sm.MachineType= sr.MachineType");
            strSql.Append(" WHERE ");
            strSql.AppendFormat(" sur.UserID='{0}' AND sm.MachineID='{1}' ", Userid, MachineID);
            MSysRole model = new MSysRole();
            DataSet ds = DbHelperMySQL.Query(strSql.ToString());
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                model = DataRowToSysRoleModel(ds.Tables[0].Rows[0]);
            }
            return model;
        }

        /// <summary>
        /// 保存角色
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool SaveSysUserRole(List<SysUserRole> userRole, string userID, string machineType)
        {
            bool result = false;
            List<string> SQLStringList = new List<string>();
            try
            {
                #region "先删除对应用户角色信息"
                //先删除对应用户角色信息
                StringBuilder delUserRoleSql = new StringBuilder();
                //delUserRoleSql.Append("delete from sys_user_role where userid='" + userID + "' ");
                delUserRoleSql.Append("delete sur from sys_user_role sur ");
                delUserRoleSql.Append(" LEFT JOIN sys_role sr ON  sur.RoleID= sr.RoleID");
                delUserRoleSql.Append(" where sur.userid='" + userID + "' ");
                delUserRoleSql.Append(" and sr.MachineType='" + machineType + "' ");
                SQLStringList.Add(delUserRoleSql.ToString());
                #endregion

                #region "再添加用户角色信息"
                //再添加用户角色信息
                foreach (SysUserRole u in userRole)
                {
                    StringBuilder addUserRoleSql = new StringBuilder();
                    addUserRoleSql.Append("insert into sys_user_role(ID,UserID,RoleID)values ('" + u.ID + "','" + u.UserID + "','" + u.RoleID + "')");
                    SQLStringList.Add(addUserRoleSql.ToString());
                }

                #endregion
                int rows = DbHelperMySQL.ExecuteSqlTran(SQLStringList);
                result = true;
            }
            catch (Exception ex)
            {
                result = false;
                //往上层抛异常
                throw ex;
            }
            return result;
        }



        public List<string> GetSysRoleIDList(string userID)
        {
            List<string> rids = new List<string>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select RoleID from sys_user_role where UserID=@RoleID ");
            MySqlParameter[] parameters = {
					new MySqlParameter("@RoleID", MySqlDbType.VarChar,36)			};
            parameters[0].Value = userID;

            MSysRole model = new MSysRole();
            DataSet ds = DbHelperMySQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                //return DataRowToSysRoleModel(ds.Tables[0].Rows[0]);
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++) {
                    rids.Add(ds.Tables[0].Rows[i]["RoleID"].ToString());
                }
            }
            return rids;
        }
        #endregion  ExtensionMethod


    }
}

