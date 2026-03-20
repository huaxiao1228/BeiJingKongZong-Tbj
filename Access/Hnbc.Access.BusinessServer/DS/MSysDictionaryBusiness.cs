using Hnbc.Access.IServer;
using Hnbc.Models;
using System.Collections.Generic;
namespace Hnbc.Access.BusinessServer
{
    public class MSysDictionaryBusiness:Business
    {
        IMSysDictionary server = null;
        public MSysDictionaryBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("MSysDictionaryServer")) as IMSysDictionary;
        }
        public List<MSysDictionary> GetMSysDictionaryDatas(string code)
        {
            return server.GetSysDictionaryModel(code);
        }
    }
}
