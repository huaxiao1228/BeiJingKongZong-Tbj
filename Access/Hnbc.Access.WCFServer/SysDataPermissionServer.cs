using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Hnbc.Access.IServer;
using Hnbc.Access.WCFClientServer.WorkStationService;
using Hnbc.Models;
using System.Data;
//Please add references
namespace Hnbc.Access.WCFClientServer
{
    /// <summary>
    /// 数据访问类:sys_data_permission
    /// </summary>
    public partial class SysDataPermissionServer : ISysDataPermission
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysDataPermissionServer()
        { }
        #region  BasicMethod

        public bool ExistsSysDataPermission(string ID)
        {
            return wsc.ExistsSysDataPermission(ID);
        }

        public bool AddSysDataPermission(SysDataPermission model)
        {
            return wsc.AddSysDataPermission(model);
        }

        public bool UpdateSysDataPermission(SysDataPermission model)
        {
            return wsc.UpdateSysDataPermission(model);
        }

        public bool DeleteSysDataPermission(string UserID, string PermissionType)
        {
            return wsc.DeleteSysDataPermission(UserID, PermissionType);
        }

        public bool DeleteSysDataPermissionList(string IDlist)
        {
            return wsc.DeleteSysDataPermissionList(IDlist);
        }

        public SysDataPermission GetSysDataPermissionModel(string ID)
        {
            return wsc.GetSysDataPermissionModel(ID);
        }

        public DataSet GetSysDataPermissionList(string strWhere)
        {
            return wsc.GetSysDataPermissionList(strWhere);
        }

        //public SysDataPermission DataRowToSysDataPermissionModel(DataRow row)
        //{
        //    return wsc.DataRowToSysDataPermissionModel(row);
        //}

        public DataSet GetSysDataPermissionListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysDataPermissionListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysDataPermissionRecordCount(string strWhere)
        {
            return wsc.GetSysDataPermissionRecordCount(strWhere);
        }


        #endregion  BasicMethod
        #region  ExtensionMethod

        #endregion  ExtensionMethod


        public SysDataPermission DataRowToSysDataPermissionModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

