using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models.DS
{
    /// <summary>
    /// 批号与批次对象
    /// </summary>
    public class Sschedule
    {
        /// <summary>
        /// 批次名称
        /// </summary>
        public string DocumentNumber { set; get; }
        /// <summary>
        /// 批次id
        /// </summary>
        public string ScheduleID { set; get; }
        public string ScheduleName { get; set; }
    }
}
