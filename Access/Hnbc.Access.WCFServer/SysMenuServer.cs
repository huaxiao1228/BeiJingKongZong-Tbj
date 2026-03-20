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
	/// 数据访问类:sys_menu
	/// </summary>
	public partial class SysMenuServer:ISysMenu
	{
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysMenuServer()
		{}
		#region  BasicMethod
        public bool ExistsSysMenu(string MenuID)
        {
            return wsc.ExistsSysMenu(MenuID);
        }

        public bool AddSysMenu(SysMenu model)
        {
            return wsc.AddSysMenu(model);
        }

        public bool UpdateSysMenu(SysMenu model)
        {
            return wsc.UpdateSysMenu(model);
        }

        public bool DeleteSysMenu(string MenuID)
        {
            return wsc.DeleteSysMenu(MenuID);
        }

        public bool DeleteSysMenuList(string MenuIDlist)
        {
            return wsc.DeleteSysMenuList(MenuIDlist);
        }

        public SysMenu GetSysMenuModel(string MenuID)
        {
            return wsc.GetSysMenuModel(MenuID);
        }

        public DataSet GetSysMenuList(string strWhere)
        {
            return wsc.GetSysMenuList(strWhere);
        }
        //public SysMenu DataRowToSysMenuModel(DataRow row)
        //{
        //    return wsc.DataRowToSysMenuModel(row);
        //}

        public DataSet GetSysMenuListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysMenuListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysMenuRecordCount(string strWhere)
        {
            return wsc.GetSysMenuRecordCount(strWhere);
        }
		#endregion  BasicMethod
		#region  ExtensionMethod

		#endregion  ExtensionMethod


        public SysMenu DataRowToSysMenuModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

