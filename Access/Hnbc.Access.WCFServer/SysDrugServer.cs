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
    class SysDrugServer : ISysDrug
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();

        public bool ExistsSysDrug(string DrugID)
        {
            return wsc.ExistsSysDrug(DrugID);
        }

        public bool AddSysDrug(SysDrug model)
        {
            return wsc.AddSysDrug(model);
        }

        public bool UpdateSysDrug(SysDrug model)
        {
            return wsc.UpdateSysDrug(model);
        }

        public bool DeleteSysDrug(string DrugID)
        {
            return wsc.DeleteSysDrug(DrugID);
        }

        public bool DeleteSysDrugList(string DrugIDlist)
        {
            return wsc.DeleteSysDrugList(DrugIDlist);
        }

        public SysDrug GetSysDrugModel(string DrugID)
        {
            return wsc.GetSysDrugModel(DrugID);
        }

       

        public DataSet GetSysDrugList(string strWhere)
        {
            return wsc.GetSysDrugList(strWhere);
        }

        public DataSet GetDataSysDrugList(string strWhere)
        {
            return wsc.GetDataSysDrugList(strWhere);
        }

        public DataSet GetSysDrugListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysDrugListByPage(strWhere, orderby, startIndex, endIndex);
        }
        public int GetSysDrugRecordCount(string strWhere)
        {
            return wsc.GetSysDrugRecordCount(strWhere);
        }


        public SysDrug DataRowToSysDrugModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}
