using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.EX
{
    public class ExDestroyedDrugBusiness : Business
    {
        public IExDestroyedDrug server = null;
        public ExDestroyedDrugBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("EX.ExDestroyedDrugServer")) as IExDestroyedDrug;
        }

        /// <summary>
        /// 新增余液销毁记录
        /// </summary>
        /// <param name="model"></param>
        /// <param name="destroyeQty"></param>
        /// <returns></returns>
        public bool AddExDestroyedDrug(ExDestroyedDrug model, decimal destroyeQty)
        {
            try
            {
                return server.AddExDestroyedDrug(model, destroyeQty);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
