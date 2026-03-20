using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.EX
{
    public class ESysUserFramServer : IESysUserFram
    {
        /// <summary>
        /// 可能需要需要指纹登录，所以上面的函数可能用不上了
        /// 将所有的登录用户信息全部读取出来。放入内存，用于匹配指纹
        /// </summary>
        /// <returns></returns>
        public List<ESysFramUser> GetSysFramUserList(string machineId)
        {
            string sql = string.Format("select  u.EmployeeID,u.LoginName,u.PWD,u.UserID, e.Age,e.Email,e.EmployeeName,e.HISEmployeeID,e.IsEnable,e.JobTitle,e.OrganizationID,e.Phone,e.Sex,e.Tel, "
                                         + " ed.Photograph,ed.SgFingerPrint1,ed.SgFingerPrint2,ed.SgFingerPrint3  "
                                         + " from  (select * from  sys_user  WHERE   Userid in  (Select Userid  from  sys_user_role where roleid in (Select roleid from sys_role where MachineType in (Select MachineType From sys_machine where MachineId ='{0}')) "
                                         + " ) )  u "
                                         + " LEFT    JOIN  "
                                         + " sys_employee  as e   on u.EmployeeID =e.EmployeeID "
                                         + " LEFT    JOIN  "
                                         + " sys_employee_detail  as ed   on ed.EmployeeID=e.EmployeeID", machineId);

            List<ESysFramUser> list = new List<ESysFramUser>();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);

                ESysFramUser sysFramUser = null;

                //因为有且只有一条数据，所以
                while (reader.Read())
                {

                    sysFramUser = new ESysFramUser();
                    sysFramUser.Age = Convert.ToInt32(reader["Age"]);
                    sysFramUser.Email = reader["Email"].ToString();
                    sysFramUser.EmployeeID = reader["EmployeeID"].ToString();
                    sysFramUser.EmployeeName = reader["EmployeeName"].ToString();
                    sysFramUser.HISEmployeeID = reader["HISEmployeeID"].ToString();
                    sysFramUser.IsEnable = Convert.ToBoolean(reader["IsEnable"]);
                    sysFramUser.LoginName = reader["LoginName"].ToString();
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

                    list.Add(sysFramUser);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                return list;
            }
        }



        /// <summary>
        /// 登录之后通过 角色Id和产品Id来获取 主菜单
        /// </summary>
        /// <param name="parentId"></param>
        /// <returns></returns>
        public List<ESysFramRoleMenu> GetMenuByUserId(string userId, string machineType)
        {
            string sql = string.Format("select ur.UserID,ur.RoleID, "
                                    + "   r.RoleName,r.RoleLevel,r.RoleType,r.Description  as RoleDescription,"
                                    + "   m.MenuID,m.SortNO,m.LinkURL,m.Weight, m.MenuName,m.MenuType,m.ParentID,m.Description as MenuDescription ,m.SmallImage "
                                    + "   from  sys_user_role  as ur "
                                    + "   LEFT JOIN  "
                                    + "   sys_role  as r  On  r.RoleID  = ur.RoleID  "
                                    + "   LEFT JOIN  "
                                    + "   sys_role_menu  as rm  On  rm.RoleID  = ur.RoleID "
                                    + "   LEFT JOIN  "
                                    + "   sys_menu as m On m.MenuID =rm.MenuID "
                                    + "   Where  ur.UserId ='{0}'   and  m.machineType ='{1}'  Order  By  m.SortNO ASC  ", userId, machineType);



            List<ESysFramRoleMenu> list = new List<ESysFramRoleMenu>();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);

                ESysFramRoleMenu sysFramUser = null;

                //因为有且只有一条数据，所以
                while (reader.Read())
                {

                    sysFramUser = new ESysFramRoleMenu();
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
                return list;
            }
        }

        /// <summary>
        /// 获取产品类型
        /// </summary>
        /// <param name="machineId"></param>
        /// <returns></returns>
        public ESysMachine GetSysMachine(string machineNo)
        {
            string sql = string.Format("select * from  sys_machine where  MachineNO ='" + machineNo + "' ");
            ESysMachine sysMachine = null;
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);


                while (reader.Read())
                {
                    sysMachine = new ESysMachine();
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
                return sysMachine;
            }
        }



        /// <summary>
        /// 新增视屏数据
        /// </summary>
        /// <param name="sysVideo"></param>
        /// <returns></returns>
        public Boolean AddSysVideo(ESysVideo sysVideo)
        {
            string sql = string.Format("INSERT INTO sys_video ( VideoId ,MachineId ,UserId ,StartTime ,EndTime ,VideoUrl ) "
                                              + " VALUES ('{0}','{1}','{2}','{3}','{4}','{5}') "
                                              , sysVideo.VideoId, sysVideo.MachineId, sysVideo.UserId, sysVideo.StartTime, sysVideo.EndTime, sysVideo.VideoUrl);
            int rows = DbHelperMySQL.ExecuteSql(sql);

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
        /// 获取医院信息
        /// </summary>
        /// <returns></returns>
        public ESysOrganization GetSysOrganization()
        {
            string sql = string.Format("select * from   sys_organization  where  ParaentID ='0'");
            ESysOrganization sysOrganization = null;
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sql);


                while (reader.Read())
                {
                    sysOrganization = new ESysOrganization();
                    sysOrganization.IsEnable = Convert.ToBoolean(reader["IsEnable"]);
                    sysOrganization.ParaentID = reader["ParaentID"].ToString();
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
                return new ESysOrganization();
            }
        }


        /// <summary>
        /// 获取字典信息
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, Dictionary<string, ESysDictionary>> GetMSysDictionary()
        {
            try
            {
                string sqlcategory = "select * from sys_dictionary_category";
                Dictionary<string, Dictionary<string, ESysDictionary>> Dic = new Dictionary<string, Dictionary<string, ESysDictionary>>();
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sqlcategory);
                while (reader.Read())
                {
                    string key = reader["Code"].ToString();
                    string CategoryID = reader["CategoryID"].ToString();
                    Dictionary<string, ESysDictionary> dic = new Dictionary<string, ESysDictionary>();

                    string sql = string.Format("SELECT * from sys_dictionary where CategoryID='{0}'", CategoryID);
                    MySqlDataReader read = DbHelperMySQL.ExecuteReader(sql);

                    while (read.Read())
                    {
                        ESysDictionary item = new ESysDictionary();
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
                throw;
            }
        }


        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        public ESysEmployeeDetail GetSysEmployeeDetail(string employeeId)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("select sys_EmployeeID,EmployeeID,SgFingerPrint1,SgFingerPrint2,SgFingerPrint3 from sys_employee_detail ");
                strSql.AppendFormat(" where EmployeeID='{0}' ", employeeId);

                ESysEmployeeDetail model = new ESysEmployeeDetail();
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());

                while (reader.Read())
                {
                    model.EmployeeID = reader["EmployeeID"].ToString();
                    model.sys_EmployeeID = reader["sys_EmployeeID"].ToString();
                    model.EmployeeID = reader["EmployeeID"].ToString();
                    model.SgFingerPrint1 = reader["SgFingerPrint1"].ToString();
                    model.SgFingerPrint2 = reader["SgFingerPrint2"].ToString();
                    model.SgFingerPrint3 = reader["SgFingerPrint3"].ToString();
                }
                reader.Close();
                return model;
            }
            catch (Exception ex)
            {

                throw ex;
            }


        }


        /// <summary>
        /// 新增指纹信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddExSysEmployeeDetail(ESysEmployeeDetail model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("insert into sys_employee_detail(");
                strSql.Append("sys_EmployeeID,EmployeeID,SgFingerPrint1,SgFingerPrint2,SgFingerPrint3)");
                strSql.Append(" values (");
                strSql.Append("'{0}','{1}','{2}','{3}','{4}')");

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


        public bool UpdateExSysEmployeeDetail(ESysEmployeeDetail model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update sys_employee_detail set ");
            strSql.AppendFormat("EmployeeID='{0}',",model.EmployeeID);
            strSql.AppendFormat("SgFingerPrint1='{0}',", model.SgFingerPrint1);
            strSql.AppendFormat("SgFingerPrint2='{0}',", model.SgFingerPrint2);
            strSql.AppendFormat("SgFingerPrint3='{0}' ", model.SgFingerPrint3);
            strSql.AppendFormat(" where sys_EmployeeID='{0}' ", model.sys_EmployeeID);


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
