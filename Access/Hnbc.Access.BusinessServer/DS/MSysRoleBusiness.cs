using Hnbc.Access.IServer;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer
{
    public class SysRoleBusiness : Business
    {
        public IMSysRole sysRoleBusiness;
        public SysRoleBusiness()
        {
            sysRoleBusiness = MyAssembly.CreateInstance(GetClassName("MSysRoleServer")) as IMSysRole;
        }

        /// <summary>
        /// 获取角色列表
        /// </summary>
        /// <param name="strWhere"></param>
        /// <returns></returns>
        public DataTable GetSysRoleList(string strWhere)
        {
            DataSet dsInfo = sysRoleBusiness.GetSysRoleList(strWhere);
            if (dsInfo == null || dsInfo.Tables.Count == 0) return null;
            return dsInfo.Tables[0];
        }

        public DataTable GetSysRoleListByMachineType(string MachineType)
        {
            return GetSysRoleList(string.Format(" r.MachineType ='{0}' ", MachineType));
        }

        public List<MSysRole> GetSysRoleByMachineType(string MachineType,string machineid,string userid)
        {
            List<MSysRole> list=new List<MSysRole>();
            DataTable dt= GetSysRoleList(string.Format(" r.MachineType ='{0}' ", MachineType));
            if (dt != null && dt.Rows.Count > 0) {
                for (int i = 0; i < dt.Rows.Count; i++) {
                    bool f = false;
                    
                    list.Add(new MSysRole() { RoleID = dt.Rows[i]["RoleID"].ToString(), RoleName = dt.Rows[i]["RoleName"].ToString(), RoleType = int.Parse(dt.Rows[i]["RoleType"].ToString()), RoleLevel = int.Parse(dt.Rows[i]["RoleLevel"].ToString()), MachineType = int.Parse(dt.Rows[i]["MachineType"].ToString()),IsSelect=f });
                }
            }
            return list;
        }

        /// <summary>
        /// 获取用户所有角色信息
        /// </summary>
        /// <param name="UserID"></param>
        /// <returns></returns>
        public DataTable GetSysRoleListByUserID(string UserID)
        {
            return GetSysRoleList(string.Format(" r.RoleID in ( select RoleID from sys_user_role where UserID='{0}')", UserID));
        }

       
         /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public MSysRole GetSysRoleModel(string RoleID)
        {
            return sysRoleBusiness.GetSysRoleModel(RoleID);
        }

       
        /// <summary>
        /// 判断是否存在该记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool ExistSysRole(MSysRole model)
        {
            return sysRoleBusiness.ExistsSysRole(model.RoleID);
        }

        /// <summary>
        /// 角色信息
        /// </summary>
        /// <param name="userid">用户ID</param>
        /// <param name="machineid">设备ID</param>
        /// <returns></returns>
        public MSysRole GetSysRoleModelByUserId(string userid, string machineid)
        {
            return sysRoleBusiness.GetSysRoleModelByUserId(userid, machineid);
        }

        public List<string> GetSysRoleIDList(string RoleID)
        {
            
            return sysRoleBusiness.GetSysRoleIDList(RoleID);
        }

        public bool SaveSysUserRole(List<SysUserRole> userRole, string userID, string machineType)
        {
            return sysRoleBusiness.SaveSysUserRole(userRole, userID, machineType);
        }
    }
}
