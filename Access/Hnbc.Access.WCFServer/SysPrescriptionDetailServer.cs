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
    /// 数据访问类:SysPrescriptionDetail
    /// </summary>
    public partial class SysPrescriptionDetailServer : ISysPrescriptionDetail
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysPrescriptionDetailServer()
        { }
        #region  BasicMethod
        public bool ExistsSysPrescriptionDetail(string PrescriptionDetailID)
        {
            return wsc.ExistsSysPrescriptionDetail(PrescriptionDetailID);
        }

        public bool AddSysPrescriptionDetail(SysPrescriptionDetail model)
        {
            return wsc.AddSysPrescriptionDetail(model);
        }

        public bool UpdateSysPrescriptionDetail(SysPrescriptionDetail model)
        {
            return wsc.UpdateSysPrescriptionDetail(model);
        }

        public bool DeleteSysPrescriptionDetail(string PrescriptionDetailID)
        {
            return wsc.DeleteSysPrescriptionDetail(PrescriptionDetailID);
        }

        public bool DeleteSysPrescriptionDetailList(string PrescriptionDetailIDlist)
        {
            return wsc.DeleteSysPrescriptionDetailList(PrescriptionDetailIDlist);
        }

        public SysPrescriptionDetail GetSysPrescriptionDetailModel(string PrescriptionDetailID)
        {
            return wsc.GetSysPrescriptionDetailModel(PrescriptionDetailID);
        }


        public DataSet GetSysPrescriptionDetailList(string strWhere)
        {
            return wsc.GetSysPrescriptionDetailList(strWhere);
        }

        //public SysPrescriptionDetail DataRowToSysPrescriptionDetailModel(DataRow row)
        //{
        //    return wsc.DataRowToSysPrescriptionDetailModel(row);
        //}

        public DataSet GetSysPrescriptionDetailListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysPrescriptionDetailListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysPrescriptionDetailRecordCount(string strWhere)
        {
            return wsc.GetSysPrescriptionDetailRecordCount(strWhere);
        }

        #endregion  BasicMethod
        #region  ExtensionMethod

        #endregion  ExtensionMethod


        public SysPrescriptionDetail DataRowToSysPrescriptionDetailModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

