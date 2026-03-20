using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.EX
{
    public class ExRecycleDrugBusiness : Business
    {
        public IExRecycleDrug server = null;
        public ExRecycleDrugBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("EX.ExRecycleDrugServer")) as IExRecycleDrug;
        }

        /// <summary>
        /// 新增回收记录表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddExRecycleDrug(ExRecycleDrug model, int emptyQty)
        {
            try
            {
                return server.AddExRecycleDrug(model, emptyQty);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
