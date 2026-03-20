using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    [Serializable]
    public class MSysCaptureDevice
    {

        public int Id { get; set; }
        /// <summary>
        /// 摄像头ID
        /// </summary>
        public string CaptureDeviceId { get; set; }
        /// <summary>
        /// 摄像头名
        /// </summary>
        public string CaptureDeviceName { get; set; }
        public string ModifyTime { get; set; }

    }
}
