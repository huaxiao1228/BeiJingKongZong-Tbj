using Hnbc.Access.DbServer.DBUtility;
using Hnbc.Access.IServer;
using Hnbc.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer
{
    public class MSysEmployeeServer : IMSysEmployee
    {
        public bool AddSysEmployee(MSysEmployee model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("insert into sys_employee(");
                strSql.Append("EmployeeID,HISEmployeeID,EmployeeName,Age,Sex,Phone,Email,Tel,OrganizationID,JobTitle,IsEnable)");
                strSql.Append(" values (");
                strSql.Append("@EmployeeID,@HISEmployeeID,@EmployeeName,@Age,@Sex,@Phone,@Email,@Tel,@OrganizationID,@JobTitle,@IsEnable)");
                MySqlParameter[] parameters = {
					new MySqlParameter("@EmployeeID", MySqlDbType.VarChar,36),
					new MySqlParameter("@HISEmployeeID", MySqlDbType.VarChar,36),
					new MySqlParameter("@EmployeeName", MySqlDbType.VarChar,32),
					new MySqlParameter("@Age", MySqlDbType.Int32,4),
					new MySqlParameter("@Sex", MySqlDbType.VarChar,4),
					new MySqlParameter("@Phone", MySqlDbType.VarChar,16),
					new MySqlParameter("@Email", MySqlDbType.VarChar,64),
					new MySqlParameter("@Tel", MySqlDbType.VarChar,16),
					new MySqlParameter("@OrganizationID", MySqlDbType.VarChar,36),
					new MySqlParameter("@JobTitle", MySqlDbType.VarChar,16),
					new MySqlParameter("@IsEnable", MySqlDbType.Bit)};
                parameters[0].Value = model.EmployeeID;
                parameters[1].Value = model.HISEmployeeID;
                parameters[2].Value = model.EmployeeName;
                parameters[3].Value = model.Age;
                parameters[4].Value = model.Sex;
                parameters[5].Value = model.Phone;
                parameters[6].Value = model.Email;
                parameters[7].Value = model.Tel;
                parameters[8].Value = model.OrganizationID;
                parameters[9].Value = model.JobTitle;
                parameters[10].Value = model.IsEnable;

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
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetSysEmployeeList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select e.EmployeeID,e.HISEmployeeID,e.EmployeeName,e.Age,e.Sex,e.Phone,e.Email,e.Tel ");
            strSql.Append(" ,e.OrganizationID,e.JobTitle,e.IsEnable,o.OrganizationName, dc.DictionaryValue as JobTitleName,dSex.DictionaryValue SexName,u.LoginName,u.UserID,u.Pwd ");
            strSql.Append(" ,ed.SgFingerPrint1,ed.SgFingerPrint2,ed.SgFingerPrint3,ed.FaceInfo,ed.fsi");
            strSql.Append(" FROM sys_employee  e ");
            strSql.Append(" left JOIN ");
            strSql.Append(" ( SELECT d.* from sys_dictionary d ");
            strSql.Append(" left JOIN sys_dictionary_category c on c.CategoryID=d.CategoryID ");
            strSql.Append(" where c.`Code`='ZW') dc on dc.DictionaryKey=e.JobTitle ");
            strSql.Append(" left JOIN ");
            strSql.Append(" ( SELECT  d.* from sys_dictionary d ");
            strSql.Append(" left JOIN sys_dictionary_category c on c.CategoryID=d.CategoryID");
            strSql.Append(" where c.`Code`='XB') dSex on dSex.DictionaryKey=e.Sex ");
            strSql.Append(" left JOIN sys_organization o on o.OrganizationID=e.OrganizationID ");
            strSql.Append(" left JOIN sys_user u on u.EmployeeID=e.EmployeeID ");
            strSql.Append(" left JOIN sys_employee_detail as ed on ed.EmployeeID=e.EmployeeID ");
            //strSql.Append(" where e.IsEnable=1 and u.IsValid=1"); 
            strSql.Append(" where e.IsEnable=1 ");
            if (strWhere.Trim() != "")
            {
                // strSql.Append(" and  " + strWhere);
                strSql.Append(" and  e.OrganizationID ='" + strWhere + "'");
            }
            return DbHelperMySQL.Query(strSql.ToString());
        }


        public List<MSysFramUser>GetSysFramUsers(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select e.EmployeeID,e.HISEmployeeID,e.EmployeeName,e.Age,e.Sex,e.Phone,e.Email,e.Tel,e.dzqm ");
            strSql.Append(" ,e.OrganizationID,e.JobTitle,e.IsEnable,o.OrganizationName, dc.DictionaryValue as JobTitleName,dSex.DictionaryValue SexName,u.LoginName,u.UserID,u.Pwd ");
            strSql.Append(" ,ed.SgFingerPrint1,ed.SgFingerPrint2,ed.SgFingerPrint3,ed.FaceInfo,ed.fsi");
            strSql.Append(" FROM sys_employee  e ");
            strSql.Append(" left JOIN ");
            strSql.Append(" ( SELECT d.* from sys_dictionary d ");
            strSql.Append(" left JOIN sys_dictionary_category c on c.CategoryID=d.CategoryID ");
            strSql.Append(" where c.`Code`='ZW') dc on dc.DictionaryKey=e.JobTitle ");
            strSql.Append(" left JOIN ");
            strSql.Append(" ( SELECT  d.* from sys_dictionary d ");
            strSql.Append(" left JOIN sys_dictionary_category c on c.CategoryID=d.CategoryID");
            strSql.Append(" where c.`Code`='XB') dSex on dSex.DictionaryKey=e.Sex ");
            strSql.Append(" left JOIN sys_organization o on o.OrganizationID=e.OrganizationID ");
            strSql.Append(" left JOIN sys_user u on u.EmployeeID=e.EmployeeID ");
            strSql.Append(" left JOIN sys_employee_detail as ed on ed.EmployeeID=e.EmployeeID ");
            //strSql.Append(" where e.IsEnable=1 and u.IsValid=1"); 
            strSql.Append(" where e.IsEnable=1 ");
            if (!string.IsNullOrEmpty(strWhere))
                strSql.Append(strWhere);
            List<MSysFramUser> list = new List<MSysFramUser>();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());

                MSysFramUser sysFramUser = null;

                //因为有且只有一条数据，所以
                while (reader.Read())
                {

                    sysFramUser = new MSysFramUser();
                    sysFramUser.Age = Convert.ToInt32(reader["Age"]);
                    sysFramUser.Email = reader["Email"].ToString();
                    sysFramUser.EmployeeID = reader["EmployeeID"].ToString();
                    sysFramUser.EmployeeName = reader["EmployeeName"].ToString();
                    if (reader["dzqm"] != DBNull.Value)
                        sysFramUser.dzqm = (byte[])reader["dzqm"];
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
                return list;
            }
        }

        public List<MSysFramUser> GetSysFramUserList(string strWhere)
        {


            StringBuilder strSql = new StringBuilder();
            strSql.Append("select e.EmployeeID,e.HISEmployeeID,e.EmployeeName,e.Age,e.Sex,e.Phone,e.Email,e.Tel,e.dzqm ");
            strSql.Append(" ,e.OrganizationID,e.JobTitle,e.IsEnable,o.OrganizationName, dc.DictionaryValue as JobTitleName,dSex.DictionaryValue SexName,u.LoginName,u.UserID,u.Pwd ");
            strSql.Append(" ,ed.SgFingerPrint1,ed.SgFingerPrint2,ed.SgFingerPrint3,ed.FaceInfo,ed.fsi");
            strSql.Append(" FROM sys_employee  e ");
            strSql.Append(" left JOIN ");
            strSql.Append(" ( SELECT d.* from sys_dictionary d ");
            strSql.Append(" left JOIN sys_dictionary_category c on c.CategoryID=d.CategoryID ");
            strSql.Append(" where c.`Code`='ZW') dc on dc.DictionaryKey=e.JobTitle ");
            strSql.Append(" left JOIN ");
            strSql.Append(" ( SELECT  d.* from sys_dictionary d ");
            strSql.Append(" left JOIN sys_dictionary_category c on c.CategoryID=d.CategoryID");
            strSql.Append(" where c.`Code`='XB') dSex on dSex.DictionaryKey=e.Sex ");
            strSql.Append(" left JOIN sys_organization o on o.OrganizationID=e.OrganizationID ");
            strSql.Append(" left JOIN sys_user u on u.EmployeeID=e.EmployeeID ");
            strSql.Append(" left JOIN sys_employee_detail as ed on ed.EmployeeID=e.EmployeeID ");
            //strSql.Append(" where e.IsEnable=1 and u.IsValid=1"); 
            strSql.Append(" where e.IsEnable=1 ");
            if (strWhere.Trim() != "")
            {
                // strSql.Append(" and  " + strWhere);
                strSql.Append(" and  e.OrganizationID ='" + strWhere + "'");
            }

            List<MSysFramUser> list = new List<MSysFramUser>();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());

                MSysFramUser sysFramUser = null;

                //因为有且只有一条数据，所以
                while (reader.Read())
                {

                    sysFramUser = new MSysFramUser();
                    sysFramUser.Age = Convert.ToInt32(reader["Age"]);
                    sysFramUser.Email = reader["Email"].ToString();
                    sysFramUser.EmployeeID = reader["EmployeeID"].ToString();
                    sysFramUser.EmployeeName = reader["EmployeeName"].ToString();
                    if (reader["dzqm"] != DBNull.Value)
                        sysFramUser.dzqm = (byte[])reader["dzqm"];
                    sysFramUser.HISEmployeeID = reader["HISEmployeeID"].ToString();
                    sysFramUser.IsEnable = Convert.ToBoolean(reader["IsEnable"]);
                    sysFramUser.LoginName = string.IsNullOrEmpty(reader["LoginName"].ToString()) ? sysFramUser.EmployeeID : reader["LoginName"].ToString();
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
                return list;
            }
            //#region
            //if (empdt != null && empdt.Tables.Count > 0 && empdt.Tables[0].Rows.Count > 0)
            //{
            //    List<MSysFramUser> list = new List<MSysFramUser>();
            //    try
            //    {
            //        MSysFramUser sysFramUser = null;
            //        for (int i = 0; i < empdt.Tables[0].Rows.Count; i++)
            //        {
            //            sysFramUser = new MSysFramUser();
            //            sysFramUser.Age = Convert.ToInt32(empdt.Tables[0].Rows[i]["Age"]);
            //            sysFramUser.Email = empdt.Tables[0].Rows[i]["Email"].ToString();
            //            sysFramUser.EmployeeID = empdt.Tables[0].Rows[i]["EmployeeID"].ToString();
            //            sysFramUser.EmployeeName = empdt.Tables[0].Rows[i]["EmployeeName"].ToString();
            //            sysFramUser.HISEmployeeID = empdt.Tables[0].Rows[i]["HISEmployeeID"].ToString();
            //            sysFramUser.IsEnable = Convert.ToBoolean(empdt.Tables[0].Rows[i]["IsEnable"]);
            //            sysFramUser.LoginName = empdt.Tables[0].Rows[i]["LoginName"].ToString();
            //            sysFramUser.OrganizationID = empdt.Tables[0].Rows[i]["OrganizationID"].ToString();
            //            sysFramUser.Phone = empdt.Tables[0].Rows[i]["Phone"].ToString();
            //            sysFramUser.PWD = empdt.Tables[0].Rows[i]["PWD"].ToString();
            //            // sysFramUser.RoleID = reader["RoleID"].ToString();
            //            sysFramUser.Sex = empdt.Tables[0].Rows[i]["Sex"].ToString();
            //            //指纹
            //            sysFramUser.SgFingerPrint1 = empdt.Tables[0].Rows[i]["SgFingerPrint1"].ToString();
            //            sysFramUser.SgFingerPrint2 = empdt.Tables[0].Rows[i]["SgFingerPrint2"].ToString();
            //            sysFramUser.SgFingerPrint3 = empdt.Tables[0].Rows[i]["SgFingerPrint3"].ToString();
            //            sysFramUser.Tel = empdt.Tables[0].Rows[i]["Tel"].ToString();
            //            sysFramUser.UserID = empdt.Tables[0].Rows[i]["UserID"].ToString();
            //            //sysFramUser.FaceInfo = empdt.Tables[0].Rows[i]["FaceInfo"] == null ? "" : empdt.Tables[0].Rows[i]["FaceInfo"].ToString();
            //            sysFramUser.FaceInfo = empdt.Tables[0].Rows[i]["FaceInfo"] == null ? "" : empdt.Tables[0].Rows[i]["FaceInfo"].ToString();

            //            if (empdt.Tables[0].Rows[i]["fsi"] != null && !string.IsNullOrEmpty(empdt.Tables[0].Rows[i]["fsi"].ToString()))
            //            {
            //                sysFramUser.fbs = Convert.ToInt32(empdt.Tables[0].Rows[i]["fsi"]);
            //                if (sysFramUser.fbs > 0)
            //                {
            //                    sysFramUser.fb = new byte[sysFramUser.fbs];
            //                    reader.GetBytes(empdt.Tables[0].Rows[i]["FaceInfo"].GetOrdinal("FaceInfo"), 0, sysFramUser.fb, 0, sysFramUser.fbs);

            //                }
            //            }
            //            list.Add(sysFramUser);
            //        }

            //        return list;
            //    }
            //    catch (Exception ex)
            //    {
            //        return list;
            //    }
            //}
            //else
            //{
            //    return null;
            //}
            //#endregion
        }

        

        public List<MSysDoctor> GetMSysDoctorList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select doctor_code,dzqm");
            strSql.Append(" FROM sys_doctor  ");
            strSql.AppendFormat(" where doctor_code='{0}'", strWhere);
            List<MSysDoctor> list = new List<MSysDoctor>();
            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                MSysDoctor sysFramUser = null;
                //因为有且只有一条数据，所以
                while (reader.Read())
                {
                    sysFramUser = new MSysDoctor();
                    sysFramUser.doctor_code = reader["doctor_code"].ToString();
                    if (reader["dzqm"] != DBNull.Value)
                        sysFramUser.dzqm = (byte[])reader["dzqm"];
                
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
        public bool UpdUserInfo(string id, int length, byte[] bs)
        {
            try
            {
                string sql = string.Format("update sys_employee_detail set FaceInfo=@fs,fsi={1} where EmployeeID='{0}'", id, length);
                int rows = DbHelperMySQL.ExecuteSqlInsertImg(sql, bs);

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
        /// <summary>
        /// 添加用户子表
        /// </summary>
        /// <param name="EmployeeID"></param>
        /// <returns></returns>
        public bool AddSysEmployeeDetail(string EmployeeID)
        {
            try
            {/*
              * sys_EmployeeID
                EmployeeID
                Photograph
                SgFingerPrint1
                SgFingerPrint2
                SgFingerPrint3
                faceinfo
                fsi
                ICCardID
                */
                StringBuilder strSql = new StringBuilder();
                strSql.Append("insert into sys_employee_detail(");
                strSql.Append("sys_EmployeeID,EmployeeID)");
                strSql.Append(" values (");
                strSql.Append("@sys_EmployeeID,@EmployeeID)");
                MySqlParameter[] parameters = {
					new MySqlParameter("@sys_EmployeeID", MySqlDbType.VarChar,36),
					new MySqlParameter("@EmployeeID", MySqlDbType.VarChar,36)};
                parameters[0].Value = EmployeeID;
                parameters[1].Value = EmployeeID;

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
            catch
            {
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
    }
}
