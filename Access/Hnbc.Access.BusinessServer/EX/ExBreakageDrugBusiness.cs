using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.EX
{
    public class ExBreakageDrugBusiness : Business
    {
        public IExBreakageDrug server = null;
        public ExBreakageDrugBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("EX.ExBreakageDrugServer")) as IExBreakageDrug;
        }

        /// <summary>
        /// 新增报损记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddExBreakageDrug(ExBreakageDrug model, int breakageQty)
        {
            try
            {
                return server.AddExBreakageDrug(model, breakageQty);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
