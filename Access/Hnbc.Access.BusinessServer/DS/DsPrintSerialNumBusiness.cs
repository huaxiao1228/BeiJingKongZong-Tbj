using Hnbc.Access.IServer.DS;
using Hnbc.Models.DS;
namespace Hnbc.Access.BusinessServer.DS
{
    public class DsPrintSerialNumBusiness : Business
    {
        IDsPrintSerialNum server = null;
        public DsPrintSerialNumBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("DsPrintSerialNumServer")) as IDsPrintSerialNum;
        }
        public DsPrintSerialNum GetPrintSerialNumByMachineId(string machineId)
        {
            return server.GetPrintSerialNumByMachineId(machineId);
        }
        public bool UpdatePrintSerialNum(DsPrintSerialNum model)
        {
            //不好意思，写错名字了，改方法表示的是更新，是插入
            return server.UpdatePrintSerialNum(model);
        }
    }
}
