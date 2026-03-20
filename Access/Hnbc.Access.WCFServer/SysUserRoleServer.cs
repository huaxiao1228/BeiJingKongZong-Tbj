using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Hnbc.Access.IServer;
using Hnbc.Access.WCFClientServer.WorkStationService;
using Hnbc.Models;
using System.Data;

namespace Hnbc.Access.WCFClientServer
{
    /// <summary>
    /// 数据访问类:sys_user_role
    /// </summary>
    public partial class SysUserRoleServer : ISysUserRole
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysUserRoleServer()
        { }
        #region  BasicMethod

        public bool ExistsSysUserRole(string UserID, string RoleID)
        {
            return wsc.ExistsSysUserRole(UserID, RoleID);
        }

        public bool AddSysUserRole(SysUserRole model)
        {
            return wsc.AddSysUserRole(model);
        }

        public bool UpdateSysUserRole(SysUserRole model)
        {
            return wsc.UpdateSysUserRole(model);
        }

        public bool DeleteSysUserRole(string UserID)
        {
            return wsc.DeleteSysUserRole(UserID);
        }

        public bool DeleteSysUserRoleList(string IDlist)
        {
            return wsc.DeleteSysUserRoleList(IDlist);
        }

        public SysUserRole GetSysUserRoleModel(string ID)
        {
            return wsc.GetSysUserRoleModel(ID);
        }

       

        public DataSet GetSysUserRoleList(string strWhere)
        {
            return wsc.GetSysUserRoleList(strWhere);
        }

        public DataSet GetUserEmployeeOrganInfoByRoleID(string RoleID)
        {
            return wsc.GetUserEmployeeOrganInfoByRoleID(RoleID);
        }

       

        public DataSet GetSysUserRoleListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysUserRoleListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysUserRoleRecordCount(string strWhere)
        {
            return wsc.GetSysUserRoleRecordCount(strWhere);
        }

        #endregion  BasicMethod
        #region  ExtensionMethod

        #endregion  ExtensionMethod


        public SysUserRole DataRowToSysUserRoleModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

