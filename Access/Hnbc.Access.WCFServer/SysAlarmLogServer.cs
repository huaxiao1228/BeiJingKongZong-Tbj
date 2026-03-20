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
	/// 数据访问类:sys_alarm_log
	/// </summary>
	public partial class SysAlarmLogServer:ISysAlarmLog
	{
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysAlarmLogServer()
		{}
		#region  BasicMethod

		/// <summary>
		/// 是否存在该记录
		/// </summary>
        public bool ExistsSysAlarmLog(string LogID)
		{
            return wsc.ExistsSysAlarmLog(LogID);
		}

     

        public bool AddSysAlarmLog(SysAlarmLog model)
        {
            return wsc.AddSysAlarmLog(model);
        }

        public bool UpdateSysAlarmLog(SysAlarmLog model)
        {
            return wsc.UpdateSysAlarmLog(model);
        }

        public bool DeleteSysAlarmLog(string LogID)
        {
            return wsc.DeleteSysAlarmLog(LogID);
        }

        public bool DeleteSysAlarmLogList(string LogIDlist)
        {
            return wsc.DeleteSysAlarmLogList(LogIDlist);
        }

        public SysAlarmLog GetSysAlarmLogModel(string LogID)
        {
            return wsc.GetSysAlarmLogModel(LogID);
        }

        public DataSet GetSysAlarmLogList(string strWhere)
        {
            return wsc.GetSysAlarmLogList(strWhere);
        }


        public DataSet GetSysAlarmLogListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysAlarmLogListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysAlarmLogRecordCount(string strWhere)
        {
            return wsc.GetSysAlarmLogRecordCount(strWhere);
        }

		#endregion  BasicMethod
		#region  ExtensionMethod

		#endregion  ExtensionMethod


        public SysAlarmLog DataRowToSysAlarmLogModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

