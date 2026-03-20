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
    public class MSysUserFramServer : IMSysUserFram
    {
        /// <summary>
        /// 可能需要需要指纹登录，所以上面的函数可能用不上了
        /// 将所有的登录用户信息全部读取出来。放入内存，用于匹配指纹
        /// </summary>
        /// <returns></returns>
        public List<MSysFramUser> GetSysFramUserList(string machineId)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(" SELECT  ");
            strSql.Append("	u.EmployeeID, ");
            strSql.Append("	u.LoginName, ");
            strSql.Append("	u.PWD, "); ;
            strSql.Append("	u.UserID, ");
            strSql.Append("	e.Age, ");
            strSql.Append("	e.Email, ");
            strSql.Append("	e.EmployeeName, ");
            strSql.Append("	e.HISEmployeeID, ");
            strSql.Append("	e.IsEnable, ");
            strSql.Append("	e.JobTitle, ");
            strSql.Append("	e.OrganizationID, ");
            strSql.Append("	e.Phone, ");
            strSql.Append("	e.Sex, ");
            strSql.Append("	e.Tel, ");
            strSql.Append("	ed.Photograph, ");
            strSql.Append("	ed.SgFingerPrint1, ");
            strSql.Append("	ed.SgFingerPrint2, ");
            strSql.Append("	ed.SgFingerPrint3,  ");			
            strSql.Append(" ed.FaceInfo,");
            strSql.Append(" ed.fsi");
            strSql.Append(" FROM    ");
            strSql.Append("	(  ");
            strSql.Append(" SELECT ");
            strSql.Append("  *  ");
            strSql.Append(" FROM ");
            strSql.Append(" 	sys_user ");
            strSql.Append(" WHERE ");
            strSql.Append(" IsValid = 1 ");
            strSql.Append(" AND Userid IN ( ");
            strSql.Append("	 SELECT ");
            strSql.Append("	 	Userid ");
            strSql.Append("	 FROM ");
            strSql.Append("	 	sys_user_role ");
            strSql.Append("	 WHERE ");
            strSql.Append(" roleid IN ( ");
            strSql.Append(" SELECT ");
            strSql.Append(" 	roleid   ");
            strSql.Append(" FROM ");
            strSql.Append(" 	sys_role ");
            strSql.Append(" WHERE ");
            strSql.Append("  MachineType IN (  ");
            strSql.Append(" SELECT ");
            strSql.Append(" MachineType ");
            strSql.Append(" FROM ");
            strSql.Append(" sys_machine ");
            strSql.Append(" WHERE ");
            strSql.AppendFormat(" MachineId = '{0}'  ", machineId);
            strSql.Append(" )  ");
            strSql.Append(" ) ");
            strSql.Append(" ) ");
            strSql.Append("	) u ");
            strSql.Append("LEFT JOIN sys_employee AS e ON u.EmployeeID = e.EmployeeID ");
            strSql.Append("AND e.IsEnable = 1 ");
            strSql.Append("LEFT JOIN sys_employee_detail AS ed ON ed.EmployeeID = e.EmployeeID ");
            List<MSysFramUser> list = new List<MSysFramUser>();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                MSysFramUser sysFramUser = null;
                //因为有且只有一条数据，所以
                while (reader.Read())
                {
                    sysFramUser = new MSysFramUser();
                    // sysFramUser.Age = Convert.ToInt32(reader["Age"]);
                    sysFramUser.Email = reader["Email"].ToString();
                    sysFramUser.EmployeeID = reader["EmployeeID"].ToString();
                    sysFramUser.EmployeeName = reader["EmployeeName"].ToString();
                    sysFramUser.HISEmployeeID = reader["HISEmployeeID"].ToString();
                    sysFramUser.IsEnable = Util.TryBool(reader["IsEnable"]);
                    sysFramUser.LoginName = string.IsNullOrEmpty(reader["LoginName"].ToString()) ? "" : reader["LoginName"].ToString().ToLower();
                    sysFramUser.OrganizationID = reader["OrganizationID"].ToString();
                    sysFramUser.Phone = reader["Phone"].ToString();
                    sysFramUser.PWD = reader["PWD"].ToString();
                    // sysFramUser.RoleID = reader["RoleID"].ToString();
                    sysFramUser.Sex = reader["Sex"].ToString();
                    //指纹
                    sysFramUser.SgFingerPrint1 = reader["SgFingerPrint1"].ToString();
                    sysFramUser.SgFingerPrint2 = reader["SgFingerPrint2"].ToString();
                    sysFramUser.SgFingerPrint3 = reader["SgFingerPrint3"].ToString();
                    sysFramUser.Tel = reader["Tel"].ToString();
                    sysFramUser.UserID = reader["UserID"].ToString();
                    sysFramUser.FaceInfo = reader["FaceInfo"] == null ? "" : reader["FaceInfo"].ToString();

                    if (reader["fsi"] != null && !string.IsNullOrEmpty(reader["fsi"].ToString()))
                    {
                        sysFramUser.fbs = Convert.ToInt32(reader["fsi"]);
                        if (sysFramUser.fbs > 0)
                        {
                            sysFramUser.fb = new byte[sysFramUser.fbs];
                            reader.GetBytes(reader.GetOrdinal("FaceInfo"), 0, sysFramUser.fb, 0, sysFramUser.fbs);

                        }
                    }

                    list.Add(sysFramUser);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return list;
            }
        }
        /// <summary>
        /// 登录之后通过 角色Id和产品Id来获取 主菜单
        /// </summary>
        /// <param name="parentId"></param>
        /// <returns></returns>
        public List<MSysFramRoleMenu> GetMenuByUserId(string userId, string machineType)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(" SELECT");
            strSql.Append(" ur.UserID,");
            strSql.Append(" ur.RoleID,");
            strSql.Append(" r.RoleName,");
            strSql.Append(" r.RoleLevel,");
            strSql.Append(" r.RoleType,");
            strSql.Append(" r.Description AS RoleDescription,");
            strSql.Append(" m.MenuID,");
            strSql.Append(" m.SortNO,");
            strSql.Append(" m.LinkURL,");
            strSql.Append(" m.Weight,");
            strSql.Append(" m.MenuName,");
            strSql.Append(" m.MenuType,");
            strSql.Append(" m.ParentID,");
            strSql.Append(" m.Description AS MenuDescription,");
            strSql.Append(" m.SmallImage");
            strSql.Append(" FROM");
            strSql.Append(" sys_user_role AS ur");
            strSql.Append(" LEFT JOIN sys_role AS r ON r.RoleID = ur.RoleID");
            strSql.Append(" LEFT JOIN sys_role_menu AS rm ON rm.RoleID = ur.RoleID");
            strSql.Append(" LEFT JOIN sys_menu AS m ON m.MenuID = rm.MenuID");
            strSql.Append(" WHERE");
            strSql.AppendFormat(" ur.UserId = '{0}'", userId);
            strSql.AppendFormat(" AND m.machineType = '{0}'", machineType);
            strSql.Append(" ORDER BY");
            strSql.Append(" m.SortNO ASC");
            List<MSysFramRoleMenu> list = new List<MSysFramRoleMenu>();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                //因为有且只有一条数据，所以
                while (reader.Read())
                {
                    MSysFramRoleMenu sysFramUser = new MSysFramRoleMenu();
                    sysFramUser.Weight = reader["Weight"].ToString();
                    sysFramUser.LinkURL = reader["LinkURL"].ToString();
                    sysFramUser.MenuDescription = reader["MenuDescription"].ToString();
                    sysFramUser.MenuID = reader["MenuID"].ToString();
                    sysFramUser.MenuName = reader["MenuName"].ToString();
                    sysFramUser.MenuType = reader["MenuType"].ToString() == "" ? 0 : Convert.ToInt32(reader["MenuType"]); ;
                    sysFramUser.ParentID = reader["ParentID"].ToString();
                    sysFramUser.RoleDescription = reader["RoleDescription"].ToString();
                    sysFramUser.RoleID = reader["RoleID"].ToString();
                    sysFramUser.RoleLevel = reader["RoleLevel"].ToString() == "" ? 0 : Convert.ToInt32(reader["RoleLevel"]);
                    sysFramUser.RoleName = reader["RoleName"].ToString();
                    sysFramUser.RoleType = reader["RoleType"].ToString() == "" ? 0 : Convert.ToInt32(reader["RoleType"]);
                    sysFramUser.SortNO = reader["SortNO"].ToString() == "" ? 0 : Convert.ToInt32(reader["SortNO"]);
                    sysFramUser.IconName = reader["SmallImage"].ToString();
                    sysFramUser.UserID = reader["UserID"].ToString();
                    list.Add(sysFramUser);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return list;
            }
        }
        /// <summary>
        /// 获取产品类型
        /// </summary>
        /// <param name="machineId"></param>
        /// <returns></returns>
        public MSysMachine GetSysMachine(string machineNo)
        {
            string sql = string.Format("select * from  sys_machine where  MachineNO ='{0}' ", machineNo);
            MSysMachine sysMachine = new MSysMachine();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);
                while (reader.Read())
                {
                    sysMachine = new MSysMachine();
                    sysMachine.IsEnable = Convert.ToBoolean(reader["IsEnable"]);
                    sysMachine.MachineID = reader["MachineID"].ToString();
                    sysMachine.MachineName = reader["MachineName"].ToString();
                    sysMachine.MachineNO = reader["MachineNO"].ToString();
                    sysMachine.MachineType = Convert.ToInt32(reader["MachineType"]);
                    sysMachine.NetworkIP = reader["NetworkIP"].ToString(); ;
                    sysMachine.OrganizationID = reader["OrganizationID"].ToString();
                }
                reader.Close();
                return sysMachine;
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return sysMachine;
            }
        }

        /// <summary>
        /// 查询时间段内的科室
        /// </summary>
        /// <returns></returns>
        public List<MSysOrganization> GetPresOrganization(DateTime startDate)
        {
            /*SELECT org.* FROM jp_prescription jpp 
            LEFT JOIN sys_organization org ON jpp.OrganizationID=org.OrganizationID
            WHERE jpp.FinishTime >'2023-03-20' AND jpp.FinishTime<='2023-03-25'
            GROUP BY org.OrganizationID*/

            string sql = @"SELECT org.* FROM jp_prescription jpp LEFT JOIN sys_organization org ON jpp.OrganizationID=org.OrganizationID"
                + " WHERE jpp.FinishTime >='" + startDate + "' AND jpp.FinishTime<'" + startDate.AddDays(1) + "'"
                + " and jpp.PrescriptionStatus='0' GROUP BY org.OrganizationID";
            MSysOrganization sysOrganization = null;
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);
                List<MSysOrganization> list = new List<MSysOrganization>();
                while (reader.Read())
                {
                    sysOrganization = new MSysOrganization();
                    sysOrganization.IsEnable = Convert.ToBoolean(reader["IsEnable"]);
                    sysOrganization.ParentID = reader["ParentID"].ToString();
                    sysOrganization.HISOrganizationID = reader["HISOrganizationID"].ToString();
                    sysOrganization.OrganizationName = reader["OrgNameAbbreviation"].ToString();
                    //sysOrganization.OrganizationType = Convert.ToInt32(reader["OrganizationType"]);
                    sysOrganization.OrganizationID = reader["OrganizationID"].ToString();
                    list.Add(sysOrganization);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return new List<MSysOrganization>();
            }
        }

        /// <summary>
        /// 获取医院信息
        /// </summary>
        /// <returns></returns>
        public MSysOrganization GetSysOrganization()
        {
            string sql = "select * from   sys_organization  where  ParentID ='0'";
            MSysOrganization sysOrganization = new MSysOrganization();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);
                while (reader.Read())
                {
                    sysOrganization = new MSysOrganization();
                    sysOrganization.IsEnable = Convert.ToBoolean(reader["IsEnable"]);
                    sysOrganization.ParentID = reader["ParentID"].ToString();
                    sysOrganization.HISOrganizationID = reader["HISOrganizationID"].ToString();
                    sysOrganization.OrganizationName = reader["OrganizationName"].ToString();
                    sysOrganization.OrganizationType = Convert.ToInt32(reader["OrganizationType"]);
                    sysOrganization.OrganizationID = reader["OrganizationID"].ToString(); ;
                }
                reader.Close();
                return sysOrganization;
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return new MSysOrganization();
            }
        }
        public List<MSysOrganization> GetALLSysOrganization()
        {
            string sql = "select * from   sys_organization where IsEnable = 1  order by OrgCateGory,OrganizationID";
            MSysOrganization sysOrganization = null;
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);
                List<MSysOrganization> list = new List<MSysOrganization>();
                while (reader.Read())
                {
                    sysOrganization = new MSysOrganization();
                    sysOrganization.IsEnable = Convert.ToBoolean(reader["IsEnable"]);
                    sysOrganization.ParentID = reader["ParentID"].ToString();
                    sysOrganization.HISOrganizationID = reader["HISOrganizationID"].ToString();
                    sysOrganization.OrganizationName = reader["OrganizationName"].ToString();
                    sysOrganization.OrganizationType = Convert.ToInt32(reader["OrganizationType"]);
                    sysOrganization.OrganizationID = reader["OrganizationID"].ToString();
                    list.Add(sysOrganization);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return new List<MSysOrganization>();
            }
        }
        /// <summary>
        /// 获取字典信息
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, Dictionary<string, MSysDictionary>> GetMSysDictionary()
        {
            try
            {
                string sqlcategory = "select * from sys_dictionary_category";
                Dictionary<string, Dictionary<string, MSysDictionary>> Dic = new Dictionary<string, Dictionary<string, MSysDictionary>>();
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sqlcategory);
                while (reader.Read())
                {
                    string key = reader["Code"].ToString();
                    string CategoryID = reader["CategoryID"].ToString();
                    Dictionary<string, MSysDictionary> dic = new Dictionary<string, MSysDictionary>();
                    string sql = string.Format("SELECT * from sys_dictionary where CategoryID='{0}'", CategoryID);
                    MySqlDataReader read = DbHelperMySQL.ExecuteReader(sql);
                    while (read.Read())
                    {
                        MSysDictionary item = new MSysDictionary();
                        item.DictionaryKey = read["DictionaryKey"].ToString();
                        item.DictionaryValue = read["DictionaryValue"].ToString();
                        dic.Add(item.DictionaryKey, item);
                    }
                    read.Close();
                    Dic.Add(key, dic);
                }
                reader.Close();
                return Dic;
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return new Dictionary<string, Dictionary<string, MSysDictionary>>();
            }
        }
        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        public MSysEmployeeDetail GetSysEmployeeDetail(string employeeId)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("select sys_EmployeeID,EmployeeID,SgFingerPrint1,SgFingerPrint2,SgFingerPrint3,FaceInfo,fsi from sys_employee_detail ");
                strSql.AppendFormat(" where EmployeeID='{0}' ", employeeId);
                MSysEmployeeDetail model = new MSysEmployeeDetail();
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    model = new MSysEmployeeDetail();
                    model.EmployeeID = reader["EmployeeID"].ToString();
                    model.sys_EmployeeID = reader["sys_EmployeeID"].ToString();
                    model.EmployeeID = reader["EmployeeID"].ToString();
                    model.SgFingerPrint1 = reader["SgFingerPrint1"].ToString();
                    model.SgFingerPrint2 = reader["SgFingerPrint2"].ToString();
                    model.SgFingerPrint3 = reader["SgFingerPrint3"].ToString();
                    model.FaceInfo = reader["FaceInfo"] == null ? "" : reader["FaceInfo"].ToString();

                    if (reader["fsi"] != null && !string.IsNullOrEmpty(reader["fsi"].ToString()))
                    {
                        model.fbs = Convert.ToInt32(reader["fsi"]);
                        if (model.fbs > 0)
                        {
                            model.fb = new byte[model.fbs];
                            reader.GetBytes(reader.GetOrdinal("FaceInfo"), 0, model.fb, 0, model.fbs);

                        }
                    }
                }
                reader.Close();
                return model;
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return new MSysEmployeeDetail();
            }
        }
        /// <summary>
        /// 新增指纹信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddMsSysEmployeeDetail(MSysEmployeeDetail model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("insert into sys_employee_detail(");
                strSql.Append("sys_EmployeeID,EmployeeID,SgFingerPrint1,SgFingerPrint2,SgFingerPrint3)");
                strSql.Append(" values (");
                strSql.AppendFormat("'{0}','{1}','{2}','{3}','{4}')", model.sys_EmployeeID, model.EmployeeID, model.SgFingerPrint1, model.SgFingerPrint2, model.SgFingerPrint3);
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
        public bool UpdateMsSysEmployeeDetail(MSysEmployeeDetail model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update sys_employee_detail set ");
            strSql.AppendFormat("EmployeeID='{0}',", model.EmployeeID);
            strSql.AppendFormat("SgFingerPrint1='{0}',", model.SgFingerPrint1);
            strSql.AppendFormat("SgFingerPrint2='{0}',", model.SgFingerPrint2);
            strSql.AppendFormat("SgFingerPrint3='{0}' ", model.SgFingerPrint3);
            strSql.AppendFormat(" where EmployeeID='{0}' ", model.EmployeeID);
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
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return false;
            }
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsEmployeeDetail(string EmployeeID)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from sys_employee_detail");
            strSql.Append(" where  EmployeeID=@EmployeeID ");
            MySqlParameter[] parameters = {
					new MySqlParameter("@EmployeeID", MySqlDbType.VarChar,36)};
            parameters[0].Value = EmployeeID;

            return DbHelperMySQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 获取系统参数字典，主要用
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetSysConfingDictionary()
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("select  *  from sys_config  where ConfigType =2 ");
                Dictionary<string, string> dic = new Dictionary<string, string>();
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    string ConfigKey = reader["ConfigKey"].ToString();
                    string ConfigValue = reader["ConfigValue"].ToString();
                    dic.Add(ConfigKey, ConfigValue);
                }
                reader.Close();
                return dic;
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return new Dictionary<string, string>();
            }
        }
        /// <summary>
        /// 通过用户获取数据权限列表
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<MSysDataPermission> GetListMSysDataPermissionByUserId(string userId)
        {
            string sql = string.Format("select * from  sys_data_permission where  UserID ='{0}'", userId);
            List<MSysDataPermission> list = new List<MSysDataPermission>();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);
                while (reader.Read())
                {
                    MSysDataPermission item = new MSysDataPermission();
                    item.Id = reader["Id"].ToString();
                    item.PermissionType = reader["PermissionType"].ToString();
                    item.PermissionValue = reader["PermissionValue"].ToString();
                    item.UserID = reader["UserID"].ToString();
                    list.Add(item);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return new List<MSysDataPermission>();
            }
        }
        /// <summary>
        /// 修密码
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>
        public bool UpdateUserPwd(string userId, string pwd)
        {
            try
            {
                string sql = string.Format("Update sys_user SET Pwd='{0}' where  UserId='{1}';", pwd, userId);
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
        /// <summary>
        /// 获取系统时间
        /// </summary>
        /// <returns></returns>
        public DateTime GetSysMySqlTime()
        {
            string sql = "select now() AS SysTime;";
            DateTime dt = new DateTime(2018, 3, 1);
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);
                while (reader.Read())
                {
                    dt = Convert.ToDateTime(reader["SysTime"]);
                }
                reader.Close();
                return dt;
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return dt;
            }
        }

        public bool AddSysUser(MSysFramUser model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into sys_user(");
            strSql.Append("UserID,LoginName,PWD,ICCardID,EmployeeID)");
            strSql.Append(" values (");
            strSql.Append("@UserID,@LoginName,@PWD,@ICCardID,@EmployeeID)");
            MySqlParameter[] parameters = {
					new MySqlParameter("@UserID", MySqlDbType.VarChar,36),
					new MySqlParameter("@LoginName", MySqlDbType.VarChar,16),
					new MySqlParameter("@PWD", MySqlDbType.VarChar,32),
                    new MySqlParameter("@ICCardID",MySqlDbType.VarChar,36),
					new MySqlParameter("@EmployeeID", MySqlDbType.VarChar,36)};
            parameters[0].Value = model.UserID;
            parameters[1].Value = model.LoginName;
            parameters[2].Value = model.PWD;
            parameters[3].Value = "";
            parameters[4].Value = model.EmployeeID;
            int rows = DbHelperMySQL.ExecuteSql(strSql.ToString(), parameters);
            if (rows > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 添加user,employee,employeedetail三个表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddSysUserAndEmployee(MSysFramUser model)
        {
            Hashtable table = new Hashtable();

            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into sys_user(");
            strSql.Append("UserID,LoginName,PWD,ICCardID,EmployeeID)");
            strSql.Append(" values (");
            strSql.Append("@UserID,@LoginName,@PWD,@ICCardID,@EmployeeID)");
            MySqlParameter[] parameters = {
					new MySqlParameter("@UserID", MySqlDbType.VarChar,36),
					new MySqlParameter("@LoginName", MySqlDbType.VarChar,16),
					new MySqlParameter("@PWD", MySqlDbType.VarChar,32),
                    new MySqlParameter("@ICCardID",MySqlDbType.VarChar,36),
					new MySqlParameter("@EmployeeID", MySqlDbType.VarChar,36)};
            parameters[0].Value = model.UserID;
            parameters[1].Value = model.LoginName;
            parameters[2].Value = model.PWD;
            parameters[3].Value = model.EmployeeID;
            parameters[4].Value = model.EmployeeID;
            table.Add(strSql, parameters);

            StringBuilder strSql2 = new StringBuilder();
            strSql2.Append("insert into sys_employee(");
            strSql2.Append("EmployeeID,HISEmployeeID,EmployeeName,Age,Sex,OrganizationID)");
            strSql2.Append(" values (");
            strSql2.Append("@EmployeeID,@HISEmployeeID,@EmployeeName,@Age,@Sex,@OrganizationID)");
            MySqlParameter[] parameters2 = {
					new MySqlParameter("@EmployeeID", MySqlDbType.VarChar,36),
					new MySqlParameter("@HISEmployeeID", MySqlDbType.VarChar,36),
					new MySqlParameter("@EmployeeName", MySqlDbType.VarChar,32),
                    new MySqlParameter("@Age",MySqlDbType.VarChar,8),
					new MySqlParameter("@Sex", MySqlDbType.VarChar,4),
                    new MySqlParameter("@OrganizationID",MySqlDbType.VarChar,36)};
            parameters2[0].Value = model.EmployeeID;
            parameters2[1].Value = model.EmployeeID;
            parameters2[2].Value = model.EmployeeName;
            parameters2[3].Value = model.Age;
            parameters2[4].Value = model.Sex;
            parameters2[5].Value = model.OrganizationID;
            table.Add(strSql2, parameters2);

            StringBuilder strSql3 = new StringBuilder();
            strSql3.Append("insert into sys_employee_detail(");
            strSql3.Append("EmployeeID,sys_EmployeeID)");
            strSql3.Append(" values (");
            strSql3.Append("@EmployeeID,@sys_EmployeeID)");
            MySqlParameter[] parameters3 = {
					new MySqlParameter("@EmployeeID", MySqlDbType.VarChar,36),
					new MySqlParameter("@sys_EmployeeID", MySqlDbType.VarChar,36)};
            parameters3[0].Value = model.EmployeeID;
            parameters3[1].Value = model.EmployeeID;
            table.Add(strSql3, parameters3);
            try
            {
                DbHelperMySQL.ExecuteSqlTran(table);
                return true;
            }
            catch (Exception ex)
            {
                return false;
                throw ex;
            }
        }
        public bool UpdateSysUser(MSysFramUser model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update sys_user ");
            strSql.Append(" set LoginName=@LoginName,PWD=@PWD");
            strSql.Append(" where");
            strSql.Append(" UserID=@UserID ");
            MySqlParameter[] parameters = {
					new MySqlParameter("@UserID", MySqlDbType.VarChar,36),
					new MySqlParameter("@LoginName", MySqlDbType.VarChar,16),
					new MySqlParameter("@PWD", MySqlDbType.VarChar,32)};
            parameters[0].Value = model.UserID;
            parameters[1].Value = model.LoginName;
            parameters[2].Value = model.PWD;
            int rows = DbHelperMySQL.ExecuteSql(strSql.ToString(), parameters);
            if (rows > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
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
