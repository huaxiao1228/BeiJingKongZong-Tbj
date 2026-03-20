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
    class SysProducerServer : ISysProducer
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();

        public int GetMaxSysProducerId()
        {
            return wsc.GetMaxSysProducerId();
        }

        public bool ExistsSysProducer(string ProducerID)
        {
            return wsc.ExistsSysProducer(ProducerID);
        }

        public bool AddSysProducer(SysProducer model)
        {
            return wsc.AddSysProducer(model);
        }

        public bool UpdateSysProducer(SysProducer model)
        {
            return wsc.UpdateSysProducer(model);
        }

        public bool DeleteSysProducer(string ProducerID)
        {
            return wsc.DeleteSysProducer(ProducerID);
        }

        public bool DeleteSysProducerList(string ProducerIDlist)
        {
            return wsc.DeleteSysProducerList(ProducerIDlist);
        }

        public SysProducer GetSysProducerModel(string ProducerID)
        {
            return wsc.GetSysProducerModel(ProducerID);
        }

       

        public DataSet GetSysProducerList(string strWhere)
        {
            return wsc.GetSysProducerList(strWhere);
        }
        public int GetSysProducerRecordCount(string strWhere)
        {
            return wsc.GetSysProducerRecordCount(strWhere);
        }

        public DataSet GetSysProducerListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysProducerListByPage(strWhere, orderby, startIndex, endIndex);
        }


        public SysProducer DataRowToSysProducerModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}
