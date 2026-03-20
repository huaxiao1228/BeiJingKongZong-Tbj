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
	/// 数据访问类:sys_exception_log
	/// </summary>
	public partial class SysExceptionLogServer:ISysExceptionLog
	{
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysExceptionLogServer()
		{}
		#region  BasicMethod

        public bool ExistsSysExceptionLog(string LogID)
        {
            return wsc.ExistsSysExceptionLog(LogID);
        }

        public bool AddSysExceptionLog(SysExceptionLog model)
        {
            return wsc.AddSysExceptionLog(model);
        }

        public bool UpdateSysExceptionLog(SysExceptionLog model)
        {
            return wsc.UpdateSysExceptionLog(model);
        }

        public bool DeleteSysExceptionLog(string LogID)
        {
            return wsc.DeleteSysExceptionLog(LogID);
        }

        public bool DeleteSysExceptionLogList(string LogIDlist)
        {
            return wsc.DeleteSysExceptionLogList(LogIDlist);
        }

        public SysExceptionLog GetSysExceptionLogModel(string LogID)
        {
            return wsc.GetSysExceptionLogModel(LogID);
        }


        public DataSet GetSysExceptionLogList(string strWhere)
        {
            return wsc.GetSysExceptionLogList(strWhere);
        }
 

        public DataSet GetSysExceptionLogListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysExceptionLogListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysExceptionLogRecordCount(string strWhere)
        {
            return wsc.GetSysExceptionLogRecordCount(strWhere);
        }
		#endregion  BasicMethod
		#region  ExtensionMethod

		#endregion  ExtensionMethod


        public SysExceptionLog DataRowToSysExceptionLogModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

