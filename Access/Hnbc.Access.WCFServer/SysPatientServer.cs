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

    class SysPatientServer : ISysPatient
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();

        public bool ExistsSysPatient(string PatientID)
        {
            return wsc.ExistsSysPatient(PatientID);
        }

        public bool AddSysPatient(SysPatient model)
        {
            return wsc.AddSysPatient(model);
        }

        public bool UpdateSysPatient(SysPatient model)
        {
            return wsc.UpdateSysPatient(model);
        }

        public bool DeleteSysPatient(string PatientID)
        {
            return wsc.DeleteSysPatient(PatientID);
        }

        public bool DeleteSysPatientList(string PatientIDlist)
        {
            return wsc.DeleteSysPatientList(PatientIDlist);
        }

        public SysPatient GetSysPatientModel(string PatientID)
        {
            return wsc.GetSysPatientModel(PatientID);
        }

   

        public DataSet GetSysPatientList(string strWhere)
        {
            return wsc.GetSysPatientList(strWhere);
        }
        public int GetSysPatientRecordCount(string strWhere)
        {
            return wsc.GetSysPatientRecordCount(strWhere);
        }


        public SysPatient DataRowToSysPatientModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }

}
