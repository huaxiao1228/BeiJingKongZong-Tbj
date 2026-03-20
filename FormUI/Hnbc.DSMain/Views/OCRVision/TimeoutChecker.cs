using System;

namespace Hnbc.DSMain.Views.OCRVision
{
    /// <summary>
    /// 超时检查，倒计时
    /// </summary>
    public class TimeoutChecker
    {
        private DateTime _Timeout;
        private DateTime _startTime;
        /// <summary>
        /// 是否超时判定
        /// </summary>
        public bool IsTimeout
        {
            get
            {
                return _Timeout < DateTime.Now;
            }
        }

        public DateTime timeout
        {
            get => _Timeout;
        }

        /// <summary>
        /// 已经运行的时间
        /// </summary>
        public TimeSpan Elapsed
        {
            get
            {
                return _Timeout - DateTime.Now;
            }
        }


        public TimeoutChecker(double seconds) : this(TimeSpan.FromSeconds(seconds))
        {

        }

        public TimeoutChecker(TimeSpan duration)
        {
            _startTime = DateTime.Now;

            _Timeout = _startTime + duration;
        }
    }
}
