using Hnbc.Access.IServer;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer
{
    public class DsPrintDetBusiness : Business
    {
        IDsPrintDet server = null;
        public DsPrintDetBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("DsPrintDetServer")) as IDsPrintDet;
        }

        /// <summary>
        /// 获取所有打印参数
        /// </summary>
        /// <returns></returns>
        public List<DSPrintDet> GetDsPrintDet()
        {
            return server.GetPrintDetList();
        }
    }
}
