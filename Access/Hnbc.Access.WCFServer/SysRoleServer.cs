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
    /// 数据访问类:sys_role
    /// </summary>
    public partial class SysRoleServer : ISysRole
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysRoleServer()
        { }
        #region  BasicMethod
        public bool ExistsSysRole(string RoleID)
        {
            return wsc.ExistsSysRole(RoleID);
        }

        public bool AddSysRole(SysRole model)
        {
            return wsc.AddSysRole(model);
        }

        public bool UpdateSysRole(SysRole model)
        {
            return wsc.UpdateSysRole(model);
        }

        public bool DeleteSysRole(string RoleID)
        {
            return wsc.DeleteSysRole(RoleID);
        }

        public bool DeleteSysRoleList(string RoleIDlist)
        {
            return wsc.DeleteSysRoleList(RoleIDlist);
        }

        public SysRole GetSysRoleModel(string RoleID)
        {
            return wsc.GetSysRoleModel(RoleID);
        }



        public DataSet GetSysRoleList(string strWhere)
        {
            return wsc.GetSysRoleList(strWhere);
        }

      

        public DataSet GetSysRoleListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysRoleListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysRoleRecordCount(string strWhere)
        {
            return wsc.GetSysRoleRecordCount(strWhere);
        }

        #endregion  BasicMethod
        #region  ExtensionMethod

        #endregion  ExtensionMethod


        public SysRole DataRowToSysRoleModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

