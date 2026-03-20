using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Threading;

namespace SLRandar
{
    public partial class Device : UserControl
    {
        public Device()
        {
            InitializeComponent();
            InitData();
        }


        private double _X;
        private double _Y;
        private double _Value;
        private bool _IsOutStrip;
        /// <summary>
        /// 超过警戒值
        /// </summary>
        public bool IsOutStrip
        {
            get { return _IsOutStrip; }
            set
            {
                _IsOutStrip = value;
                if (_IsOutStrip == true)
                {
                    gsFirBlueColor.Color = Color.FromArgb(255, 255, 55, 55);
                    gsSecBlueColor.Color = Color.FromArgb(80, 255, 55, 55);
                    gsFirRedColor.Color = Color.FromArgb(255, 255, 55, 55);
                    gsSecRedColor.Color = Color.FromArgb(80, 255, 55, 55);
                }
                else
                {
                    gsFirBlueColor.Color = Color.FromArgb(255, 255, 255, 255);
                    gsSecBlueColor.Color = Color.FromArgb(48, 255, 255, 255);
                    gsFirRedColor.Color = Color.FromArgb(255, 255, 255, 255);
                    gsSecRedColor.Color = Color.FromArgb(48, 255, 255, 255);
                }
            }
        }
        /// <summary>
        /// X轴坐标
        /// </summary>
        public double X
        {
            get { return _X; }
            set { _X = value; }
        }

        /// <summary>
        /// Y轴坐标
        /// </summary>
        public double Y
        {
            get { return _Y; }
            set { _Y = value; }
        }
        /// <summary>
        /// 设备关键信号值
        /// </summary>
        public double Value
        {
            get { return _Value; }
            set { _Value = value; }
        }
        public static Random rom = new Random();
        public void InitData()
        {
            #region 随机将设备分布到雷达图中，模拟扫描到的机器
            //模拟设备CPU值
            Value = rom.Next(100);
            //首先模拟设备，让设备随机分布在图中。
            //模拟设备X坐标
            X = rom.Next(200);
            //模拟X坐标的符号，如果为0则为正，如果为1则为负；
            int Xmark = rom.Next(2);
            if (Xmark == 1)
            {
                X = -X;
            }
            X = X + 300.0;

            //模拟设备Y坐标
            Y = rom.Next(Convert.ToInt32(Math.Sin(45) * 250));
            //模拟Y坐标的符号，如果为0则为正，如果为1则为负；
            int Ymark = rom.Next(2);
            if (Ymark == 1)
            {
                Y = -Y;
            }
            Y = Y + 300.0;
            Storyboard1.Begin();
            #endregion
            //tip显示当前值
            devicetip.Content = "设备CPU占用率:" + Value + "--X:" + X + "--Y:" + Y;
        }
    }
}
