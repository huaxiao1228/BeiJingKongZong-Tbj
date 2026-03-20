using System;
using System.Windows.Media;
namespace Hnbc.Models
{
    [Serializable]
    ///对应贴标机批次表格   tbj_batchsetting
    public class DsBatchSetting
    {        
        //静配输液批次ID
        public string ScheduleID { get; set; }
        //静配输液批次名称
        public string ScheduleName { get; set; }
        //批次颜色（#000000）
        public string BatchColor { get; set; }
        //设备类型ID
        public string MachineID { get; set; }
        //批次实际颜色
        public SolidColorBrush BatchBackColor { get; set; }
    }
}
