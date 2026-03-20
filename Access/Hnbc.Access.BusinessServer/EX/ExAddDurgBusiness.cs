using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.EX
{
    public class ExAddDurgBusiness : Business
    {
        public IExAddDrug server = null;
        public ExAddDurgBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("EX.ExAddDrugServer")) as IExAddDrug;
        }

        /// <summary>
        /// 新增加药记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddExAddDrug(ExAddDrug model)
        {
            try
            {

                return server.AddExAddDrug(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
