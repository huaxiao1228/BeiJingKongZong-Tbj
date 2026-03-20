using System;
using System.Data;
using Hnbc.Models;
using System.Collections.Generic;
namespace Hnbc.Access.IServer
{
	/// <summary>
	/// 接口层sys_role
	/// </summary>
	public interface IMSysRole
	{
		#region  成员方法
		/// <summary>
		/// 是否存在该记录
		/// </summary>
        bool ExistsSysRole(string RoleID);
		
		/// <summary>
		/// 得到一个对象实体
		/// </summary>
        MSysRole GetSysRoleModel(string RoleID);
        MSysRole DataRowToSysRoleModel(DataRow row);
		/// <summary>
		/// 获得数据列表
		/// </summary>
        DataSet GetSysRoleList(string strWhere);
		/// <summary>
		/// 根据分页获得数据列表
		/// </summary>
        //DataSet GetList(int PageSize,int PageIndex,string strWhere);    
        /// <summary>
        /// 获取角色信息
        /// </summary>
        /// <param name="Userid">用户ID</param>
        /// <returns></returns>
        MSysRole GetSysRoleModelByUserId(string Userid, string MachineID);

        List<string> GetSysRoleIDList(string userID);
        bool SaveSysUserRole(List<SysUserRole> userRole, string userID, string machineType);
		#endregion  成员方法
	} 
}
