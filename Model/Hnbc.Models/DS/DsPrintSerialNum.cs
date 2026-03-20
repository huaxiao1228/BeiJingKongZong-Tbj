using System;
namespace Hnbc.Models.DS
{
    [Serializable]
    public class DsPrintSerialNum
    {
        //主键ID
        public string Id { get; set; }
        //刷新时间（用于当前流水号继续更新）
        public DateTime RefreshTime { get; set; }
        //打印时间
        public string PrintNum { get; set; }
        //设备类型ID
        public string MachineID { get; set; }	
    }
}