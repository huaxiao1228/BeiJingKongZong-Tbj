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
    /// 数据访问类:sys_prescription
    /// </summary>
    public partial class SysPrescriptionServer : ISysPrescription
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public SysPrescriptionServer()
        { }
        #region  BasicMethod
        public bool ExistsSysPrescription(string PrescriptionID)
        {
            return wsc.ExistsSysPrescription(PrescriptionID);
        }

        public bool AddSysPrescription(SysPrescription model)
        {
            return wsc.AddSysPrescription(model);
        }

        public bool UpdateSysPrescription(SysPrescription model)
        {
            return wsc.UpdateSysPrescription(model);
        }

        public bool DeleteSysPrescription(string PrescriptionID)
        {
            return wsc.DeleteSysPrescription(PrescriptionID);
        }

        public bool DeleteSysPrescriptionList(string PrescriptionIDlist)
        {
            return wsc.DeleteSysPrescriptionList(PrescriptionIDlist);
        }

        public SysPrescription GetSysPrescriptionModel(string PrescriptionID)
        {
            return wsc.GetSysPrescriptionModel(PrescriptionID);
        }


        public DataSet GetSysPrescriptionList(string strWhere)
        {
            return wsc.GetSysPrescriptionList(strWhere);
        }

        //public SysPrescription DataRowToSysPrescriptionModel(DataRow row)
        //{
        //    return wsc.DataRowToSysPrescriptionModel(row);
        //}

        public DataSet GetSysPrescriptionListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysPrescriptionListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysPrescriptionRecordCount(string strWhere)
        {
            return wsc.GetSysPrescriptionRecordCount(strWhere);
        }
        #endregion  BasicMethod
        #region  ExtensionMethod

        #endregion  ExtensionMethod


        public SysPrescription DataRowToSysPrescriptionModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}

