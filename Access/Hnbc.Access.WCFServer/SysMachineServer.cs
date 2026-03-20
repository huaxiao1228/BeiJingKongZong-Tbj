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
    class SysMachineServer : ISysMachine
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();
        public bool ExistsSysMachine(string MachineID)
        {
            return wsc.ExistsSysMachine(MachineID);
        }

        public bool AddSysMachine(SysMachine model)
        {
            return wsc.AddSysMachine(model);
        }

        public bool UpdateSysMachine(SysMachine model)
        {
            return wsc.UpdateSysMachine(model);
        }

        public bool DeleteSysMachine(string MachineID)
        {
            return wsc.DeleteSysMachine(MachineID);
        }

        public bool DeleteSysMachineList(string MachineIDlist)
        {
            return wsc.DeleteSysMachineList(MachineIDlist);
        }

        public SysMachine GetSysMachineModel(string MachineID)
        {
            return wsc.GetSysMachineModel(MachineID);
        }

      

        public DataSet GetSysMachineList(string strWhere)
        {
            return wsc.GetSysMachineList(strWhere);
        }

        public DataSet GetDataSysMachineList(string strWhere)
        {
            return wsc.GetDataSysMachineList(strWhere);
        }
        public DataSet GetSysMachineListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return wsc.GetSysMachineListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public int GetSysMachineRecordCount(string strWhere)
        {
            return wsc.GetSysMachineRecordCount(strWhere);
        }


        public SysMachine DataRowToSysMachineModel(DataRow row)
        {
            throw new NotImplementedException();
        }
    }
}
