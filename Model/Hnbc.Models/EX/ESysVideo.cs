using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 视频信息
    /// </summary>
    [Serializable]
    public partial class ESysVideo
    {
        public ESysVideo()
        { }
        #region Model
        private string _videoid;
        private string _machineid;
        private string _userid;
        private DateTime _starttime;
        private DateTime _endtime;
        private string _videourl;
        /// <summary>
        /// 视频自增Id
        /// </summary>
        public string VideoId
        {
            set { _videoid = value; }
            get { return _videoid; }
        }
        /// <summary>
        /// 机器Id
        /// </summary>
        public string MachineId
        {
            set { _machineid = value; }
            get { return _machineid; }
        }
        /// <summary>
        /// 登录用户ID
        /// </summary>
        public string UserId
        {
            set { _userid = value; }
            get { return _userid; }
        }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime
        {
            set { _starttime = value; }
            get { return _starttime; }
        }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime
        {
            set { _endtime = value; }
            get { return _endtime; }
        }
        /// <summary>
        /// 文件地址
        /// </summary>
        public string VideoUrl
        {
            set { _videourl = value; }
            get { return _videourl; }
        }
        #endregion Model

    }
}
