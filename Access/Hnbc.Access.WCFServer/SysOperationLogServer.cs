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
	/// 数据访问类:sys_operation_log
	/// </summary>
	public partial class SysOperationLogServer:ISysOperationLog
	{
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysOperationLogServer()
		{}
		#region  BasicMethod
        public bool ExistsSysOperationLog(string LogID)
        {
            return wsc.ExistsSysOperationLog(LogID);
        }

        public bool AddSysOperationLog(SysOperationLog model)
        {
            return wsc.AddSysOperationLog(model);
        }

        public bool UpdateSysOperationLog(SysOperationLog model)
        {
            return wsc.UpdateSysOperationLog(model);
        }

        public bool DeleteSysOperationLog(string LogID)
        {
            return wsc.DeleteSysOperationLog(LogID);
        }

        public bool DeleteSysOperationLogList(string LogIDlist)
        {
            return wsc.DeleteSysOperationLogList(LogIDlist);
        }

        public SysOperationLog GetSysOperationLogModel(string LogID)
        {
            return wsc.GetSysOperationLogModel(LogID);
        }

        public DataSet GetSysOperationLogList(string strWhere)
        {
            return wsc.GetSysOperationLogList(strWhere);
        }



        public DataSet GetSysOperationLogListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysOperationLogListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysOperationLogRecordCount(string strWhere)
        {
            return wsc.GetSysOperationLogRecordCount(strWhere);
        }
		#endregion  BasicMethod
		#region  ExtensionMethod

		#endregion  ExtensionMethod


        public SysOperationLog DataRowToSysOperationLogModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

