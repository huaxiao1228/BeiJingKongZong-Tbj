using System;
using System.Collections.Generic;
namespace Hnbc.Protocol.SerialCode.DS
{
    [Serializable]
    public class TCPSendZJCommand
    {
        //"MessageType": "2",
        //"IsCrowd": true,
        //"SendToMachineType": "9"，
        //"SendToIP": "192.168.0.23",
        //"SendTime": "2018-5-26 12:12:12",
        public string MessageType { get; set; }
        //IsCrowd 	是否群发
        public bool IsCrowd { get; set; }
        //SendToMachineType 	群发需要发送设备类型
        public string SendToMachineType { get; set; }
        //SendToIP	 单个发送Ip//只读属性
        public string SendToIP { get; set; }
        //SendTime	 发送的时间
        public string SendTime { get; set; }
        private List<Data> _data = new List<Data>();
        //药品信息
        public List<Data> Datas 
        {
            get { return _data; }
            set { _data = value; }
        }
    }
    public class Data
    {
        //药品ID
        public string DrugId { get; set; }
        //发药数量
        public double Qty { get; set; }
        /// <summary>
        /// 溶媒架接收
        /// </summary>
        public string MachineChildType { get; set; }
        /// <summary>
        /// 来源设备类型
        /// </summary>
        public string SendMachineType { get; set; }
        /// <summary>
        /// 发药批次
        /// </summary>
        public string ScheduleId { get; set; }
        public string ScheduleName { get; set; }
        /// <summary>
        /// 药品名称
        /// </summary>
        public string DrugName { get; set; }
        /// <summary>
        /// 药品属性
        /// </summary>
        public string DrugAttribute { get; set; }
        /// <summary>
        /// 打印序号
        /// </summary>
        public string PrintNum { get; set; }
        //开始时间
        public string StartTime { get; set; }
        //结束时间                                                                                                                                                                  
        public string FinishTime { get; set; }
    }
}
