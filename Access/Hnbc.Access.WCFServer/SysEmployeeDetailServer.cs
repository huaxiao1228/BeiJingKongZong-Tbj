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
    /// 数据访问类:sys_employee_detail
    /// </summary>
    public partial class SysEmployeeDetailServer : ISysEmployeeDetail
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysEmployeeDetailServer()
        { }
        #region  BasicMethod

        public bool ExistsSysEmployeeDetail(string employeeID)
        {
            return wsc.ExistsSysEmployeeDetail(employeeID);
        }

        public bool AddSysEmployeeDetail(SysEmployeeDetail model)
        {
            return wsc.AddSysEmployeeDetail(model);
        }

        public bool UpdateSysEmployeeDetail(SysEmployeeDetail model)
        {
            return wsc.UpdateSysEmployeeDetail(model);
        }

        public bool DeleteSysEmployeeDetail(string sys_EmployeeID)
        {
            return wsc.DeleteSysEmployeeDetail(sys_EmployeeID);
        }

        public bool DeleteSysEmployeeDetailList(string sys_EmployeeIDlist)
        {
            return wsc.DeleteSysEmployeeDetailList(sys_EmployeeIDlist);
        }

        public SysEmployeeDetail GetSysEmployeeDetail(string employeeID)
        {
            return wsc.GetSysEmployeeDetail(employeeID);
        }

        public SysEmployeeDetail GetSysEmployeeDetailModel(string sys_EmployeeID)
        {
            return wsc.GetSysEmployeeDetailModel(sys_EmployeeID);
        }

  

        public DataSet GetSysEmployeeDetailList(string strWhere)
        {
            return wsc.GetSysEmployeeDetailList(strWhere);
        }

        public DataSet GetSysEmployeeDetailListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysEmployeeDetailListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysEmployeeDetailRecordCount(string strWhere)
        {
            return wsc.GetSysEmployeeDetailRecordCount(strWhere);
        }
        #endregion  BasicMethod



        public SysEmployeeDetail DataRowToSysEmployeeDetailModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

