using Hnbc.Access.IServer.ZDG;
using Hnbc.Access.WCFClientServer.MS200Service;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.WCFClientServer.ZDG
{
    public class MsReturnDrugServer : IMsReturnDrug
    {


        public MS200ServiceClient server = new MS200ServiceClient();
       /// <summary>
       /// 
       /// 新增退药记录表
       /// </summary>
       /// <param name="model"></param>
       /// <returns></returns>
        public bool AddMsReturnDrug(MsReturnDrug model, int returnQty)
       {
          
           try
           {
               return server.AddMsReturnDrug(model, returnQty);
           }
           catch (Exception ex)
           {
               throw ex;
           }
       }



      
    }
}
