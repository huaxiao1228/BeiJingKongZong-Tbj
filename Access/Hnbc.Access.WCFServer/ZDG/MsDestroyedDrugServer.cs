using Hnbc.Access.IServer.ZDG;
using Hnbc.Access.WCFClientServer.MS200Service;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.WCFClientServer.ZDG
{
    public class MsDestroyedDrugServer : IMsDestroyedDrug
    {

        public MS200ServiceClient server = new MS200ServiceClient();
        /// <summary>
        /// 新增余液销毁记录
        /// </summary>
        /// <param name="model"></param>
        /// <param name="destroyeQty"></param>
        /// <returns></returns>
        public bool AddMsDestroyedDrug(MsDestroyedDrug model, decimal destroyeQty)
        {
            try
            {
                return server.AddMsDestroyedDrug(model, destroyeQty);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
