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
	/// 数据访问类:sys_running_log
	/// </summary>
	public partial class SysRunningLogServer:ISysRunningLog
	{
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysRunningLogServer()
		{}
		#region  BasicMethod


        public bool ExistsSysRunningLog(string LogID)
        {
            return wsc.ExistsSysRunningLog(LogID);
        }

        public bool AddSysRunningLog(SysRunningLog model)
        {
            return wsc.AddSysRunningLog(model);
        }

        public bool UpdateSysRunningLog(SysRunningLog model)
        {
            return wsc.UpdateSysRunningLog(model);
        }

        public bool DeleteSysRunningLog(string LogID)
        {
            return wsc.DeleteSysRunningLog(LogID);
        }

        public bool DeleteSysRunningLogList(string LogIDlist)
        {
            return wsc.DeleteSysRunningLogList(LogIDlist);
        }

        public SysRunningLog GetSysRunningLogModel(string LogID)
        {
            return wsc.GetSysRunningLogModel(LogID);
        }


        public DataSet GetSysRunningLogList(string strWhere)
        {
            return wsc.GetSysRunningLogList(strWhere);
        }


        

        public DataSet GetSysRunningLogListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysRunningLogListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysRunningLogRecordCount(string strWhere)
        {
            return wsc.GetSysRunningLogRecordCount(strWhere);
        }

		#endregion  BasicMethod
		#region  ExtensionMethod

		#endregion  ExtensionMethod


        public SysRunningLog DataRowToSysRunningLogModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

