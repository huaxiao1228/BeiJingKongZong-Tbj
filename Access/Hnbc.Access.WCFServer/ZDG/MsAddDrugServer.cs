using Hnbc.Access.IServer.ZDG;
using Hnbc.Access.WCFClientServer.MS200Service;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.WCFClientServer.ZDG
{
    public class MsAddDrugServer : IMsAddDrug
    {
        public MS200ServiceClient server = new MS200ServiceClient();
        /// <summary>
        /// 加药记录
        /// 新增加药记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddMsAddDrug(MsAddDrug model)
        {
            try
            {
                return server.AddMsAddDrug(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

      
    }
}
