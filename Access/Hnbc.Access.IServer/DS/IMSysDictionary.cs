using Hnbc.Models;
using System.Collections.Generic;
namespace Hnbc.Access.IServer
{
    public interface IMSysDictionary
    {
        ///<summary>
        ///获取数据字典
        ///</summary>
        ///<param name="code">字典类别编号</param>
        ///<param name="dictionaryKey">字典键值数</param>
        ///<returns></returns>
        List<MSysDictionary> GetSysDictionaryModel(string Code);
    }
}
