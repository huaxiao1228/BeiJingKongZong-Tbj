using Hnbc.Access.IServer.ZDG;
using Hnbc.Access.WCFClientServer.MS200Service;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.WCFClientServer.ZDG
{
    public class MsRecycleDrugServer : IMsRecycleDrug
    {
        public MS200ServiceClient server = new MS200ServiceClient();
        /// <summary>
        /// 新增回收记录
        /// </summary>
        /// <param name="model"></param>F:\HCC\NewMS200\Access\Hnbc.Access.DbServer\MS\MsDestroyedDrugServer.cs
        /// <returns></returns>
        public bool AddMsRecycleDrug(MsRecycleDrug model, int emptyQty)
        {
            
            try
            {
                return server.AddMsRecycleDrug(model, emptyQty);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }






      
    }
}
