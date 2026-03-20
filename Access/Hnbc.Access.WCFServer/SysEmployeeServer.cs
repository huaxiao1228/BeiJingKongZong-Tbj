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
    /// 数据访问类:sys_employee
    /// </summary>
    public partial class SysEmployeeServer : ISysEmployee
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysEmployeeServer()
        { }
        #region  BasicMethod
        public bool ExistsSysEmployee(string EmployeeID)
        {
            return wsc.ExistsSysEmployee(EmployeeID);
        }

        public bool AddSysEmployee(SysEmployee model)
        {
            return wsc.AddSysEmployee(model);
        }

        public bool UpdateSysEmployee(SysEmployee model)
        {
            return wsc.UpdateSysEmployee(model);
        }

        public bool DeleteSysEmployee(string EmployeeID)
        {
            return wsc.DeleteSysEmployee(EmployeeID);
        }

        public bool DeleteSysEmployeeList(string EmployeeIDlist)
        {
            return wsc.DeleteSysEmployeeList(EmployeeIDlist);
        }

        public SysEmployee GetSysEmployeeModel(string EmployeeID)
        {
            return wsc.GetSysEmployeeModel(EmployeeID);
        }

        public DataSet GetSysEmployeeList(string strWhere)
        {
            return wsc.GetSysEmployeeList(strWhere);
        }
        public DataSet GetSysEmployeeListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysEmployeeListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysEmployeeRecordCount(string strWhere)
        {
            return wsc.GetSysEmployeeRecordCount(strWhere);
        }
        #endregion  BasicMethod
        #region  ExtensionMethod

        #endregion  ExtensionMethod


        public SysEmployee DataRowToSysEmployeeModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

