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
	/// 数据访问类:sys_drug_batch
	/// </summary>
	public partial class SysDrugBatchServer:ISysDrugBatch
	{
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysDrugBatchServer()
		{}
		#region  BasicMethod

        public bool AddSysDrugBatch(SysDrugBatch model)
        {
            return wsc.AddSysDrugBatch(model);
        }

        

        public bool DeleteSysDrugBatch(string BatchID)
        {
            return wsc.DeleteSysDrugBatch(BatchID);
        }

        public bool DeleteSysDrugBatchList(string BatchIDlist)
        {
            return wsc.DeleteSysDrugBatchList(BatchIDlist);
        }

        public bool ExistsSysDrugBatch(string BatchID)
        {
            return wsc.ExistsSysDrugBatch(BatchID);
        }



        public DataSet GetSysDrugBatchList(string strWhere)
        {
            return wsc.GetSysDrugBatchList(strWhere);
        }

        public DataSet GetSysDrugBatchListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysDrugBatchListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public SysDrugBatch GetSysDrugBatchModel(string BatchID)
        {
            return wsc.GetSysDrugBatchModel(BatchID);
        }

        public bool UpdateSysDrugBatch(SysDrugBatch model)
        {
            return wsc.UpdateSysDrugBatch(model);
        }
        public int GetSysDrugBatchRecordCount(string strWhere)
        {
            return wsc.GetSysDrugBatchRecordCount(strWhere);
        }

		#endregion  BasicMethod
		#region  ExtensionMethod

		#endregion  ExtensionMethod


        public SysDrugBatch DataRowToSysDrugBatchModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

