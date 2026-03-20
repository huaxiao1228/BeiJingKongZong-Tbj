using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.EX
{
    public class ExReturnDrugBusiness : Business
    {
        public IExReturnDrug server = null;
        public ExReturnDrugBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("EX.ExReturnDrugServer")) as IExReturnDrug;
        }

        /// <summary>
        /// 新增退药记录表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddExReturnDrug(ExReturnDrug model, int returnQty)
        {
            try
            {
                return server.AddExReturnDrug(model, returnQty);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
