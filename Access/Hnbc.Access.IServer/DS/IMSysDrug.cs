using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.IServer
{
    public interface IMSysDrug
    {
        /// <summary>
        /// 更新国药准字
        /// </summary>
        /// <param name="drugID"></param>
        /// <param name="gyzz"></param>
        /// <returns></returns>
        bool UpdDrugGyzz(string drugID,int IsVision, string gyzz);

        object GetDrugGyzz(string DrugID);
    }
}
