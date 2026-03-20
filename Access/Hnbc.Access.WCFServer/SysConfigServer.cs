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
    class SysConfigServer : ISysConfig
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysConfigServer()
        { }

         public bool ExistsSysConfig(string ConfigID)
        {
            return wsc.ExistsSysConfig(ConfigID);
        }

        public bool AddSysConfig(SysConfig model)
        {
            return wsc.AddSysConfig(model);
        }

        public bool UpdateSysConfig(SysConfig model)
        {
            return wsc.UpdateSysConfig(model);
        }

        public bool DeleteSysConfig(string ConfigID)
        {
            return wsc.DeleteSysConfig(ConfigID);
        }

        public bool DeleteSysConfigList(string ConfigIDlist)
        {
            return wsc.DeleteSysConfigList(ConfigIDlist);
        }

        public SysConfig GetSysConfigModel(string ConfigID)
        {
            return wsc.GetSysConfigModel(ConfigID);
        }

        //public SysConfig DataRowToSysConfigModel(DataRow row)
        //{
        //    return wsc.DataRowToSysConfigModel(row);
        //}

        public DataSet GetSysConfigList(string strWhere)
        {
            return wsc.GetSysConfigList(strWhere);
        }

        public DataSet GetDataSysConfigList(string strWhere)
        {
            return wsc.GetDataSysConfigList(strWhere);
        }

        public DataSet GetSysConfigListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysConfigListByPage(strWhere, orderby, startIndex, endIndex);

        }

        public int GetSysConfigRecordCount(string strWhere)
        {
            return wsc.GetSysConfigRecordCount(strWhere);
        }





        public SysConfig DataRowToSysConfigModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}
