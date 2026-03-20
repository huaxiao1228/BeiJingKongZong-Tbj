using Hnbc.Models.DS;
namespace Hnbc.Access.IServer.DS
{
    public interface IDsPrintSerialNum
    {
        ///<summary>
        ///获取本贴标设备的序列号
        ///</summary>
        ///<param name="machineId"></param>
        ///<returns></returns>
        DsPrintSerialNum GetPrintSerialNumByMachineId(string machineId);
        ///<summary>
        ///插入一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        bool UpdatePrintSerialNum(DsPrintSerialNum model);
    }
}
