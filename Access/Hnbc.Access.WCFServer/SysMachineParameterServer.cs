using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Hnbc.Access.IServer;
using Hnbc.Access.WCFClientServer.WorkStationService;
using Hnbc.Models;
namespace Hnbc.Access.WCFClientServer
{
    class SysMachineParameterServer : ISysMachineParameter
    {
        WorkStationServiceClient wsc = new WorkStationServiceClient();


        public bool UpdateSysMachineParameter( SysMachineParameter model)
        {
            return wsc.UpdateSysMachineParameter(model);
        }

        public bool UpdateSysMachineParameters(List<SysMachineParameter> lstmodel)
        {
            return wsc.UpdateSysMachineParameters(lstmodel.ToArray());
        }

        public System.Data.DataSet GetSysMachineParameterList(string strWhere)
        {
            return wsc.GetSysMachineParameterList(strWhere);
        }

        public System.Data.DataSet GetDataSysMachineParameterList(string strWhere)
        {
            return wsc.GetDataSysMachineParameterList(strWhere);
        }

    
    }
}
