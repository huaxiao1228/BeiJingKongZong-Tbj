using Hnbc.Access.IServer.ZDG;
using Hnbc.Access.WCFClientServer.MS200Service;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.WCFClientServer.ZDG
{
    public class MsBreakageDrugServer : IMsBreakageDrug
    {
        public MS200ServiceClient server = new MS200ServiceClient();
        public bool AddMsBreakageDrug(MsBreakageDrug model, int breakageQty)
        {
            try
            {
                return server.AddMsBreakageDrug(model, breakageQty);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }




    }
}
