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
    /// 数据访问类:sys_role_menu
    /// </summary>
    public partial class SysRoleMenuServer : ISysRoleMenu
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysRoleMenuServer()
        { }
        #region  BasicMethod

        public bool ExistsSysRoleMenu(string ID)
        {
            return wsc.ExistsSysRoleMenu(ID);
        }

        public bool AddSysRoleMenu(SysRoleMenu model)
        {
            return wsc.AddSysRoleMenu(model);
        }

        public bool UpdateSysRoleMenu(SysRoleMenu model)
        {
            return wsc.UpdateSysRoleMenu(model);
        }

        public bool DeleteSysRoleMenu(string ID)
        {
            return wsc.DeleteSysRoleMenu(ID);
        }

        public bool DeleteSysRoleMenuList(string RoleID)
        {
            return wsc.DeleteSysRoleMenuList(RoleID);
        }

        public SysRoleMenu GetSysRoleMenuModel(string ID)
        {
            return wsc.GetSysRoleMenuModel(ID);
        }


        public DataSet GetSysRoleMenuList(string strWhere)
        {
            return wsc.GetSysRoleMenuList(strWhere);
        }
      

        public DataSet GetSysRoleMenuListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysRoleMenuListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysRoleMenuRecordCount(string strWhere)
        {
            return wsc.GetSysRoleMenuRecordCount(strWhere);
        }
        #endregion  BasicMethod
        #region  ExtensionMethod

        #endregion  ExtensionMethod


        public SysRoleMenu DataRowToSysRoleMenuModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

