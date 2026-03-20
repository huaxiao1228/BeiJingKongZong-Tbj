using Hnbc.Models;
using System.Collections.Generic;
namespace Hnbc.Access.IServer
{
    public interface IDsPrintDet
    {
        ///<summary>
        ///获取打印字段
        ///</summary>
        ///<returns></returns>
        List<DSPrintDet> GetPrintDetList();
    }
}
