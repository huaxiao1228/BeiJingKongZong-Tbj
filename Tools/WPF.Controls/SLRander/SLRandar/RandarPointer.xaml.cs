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

namespace SLRandar
{
    public partial class RandarPointer : UserControl
    {
        public RotateTransform rTransform = new RotateTransform();
        public RandarPointer()
        {
            InitializeComponent();

            #region 为Canvas添加一个二维 x-y 坐标系内围绕指定点顺时针旋转对象
           
            //设置旋转的初始角度为360度
            rTransform.Angle = 360;
            //设置旋转对象的名称属性为rTrans，让下面的DoubleAnimation使用
            rTransform.SetValue(NameProperty, "rTrans");
            //将此旋转对象给Canvas
            this.layRoot.RenderTransform = rTransform;
            #endregion

            #region 设置动画板且让Canvas对象内的物品以某点位圆心360度旋转下去
            //设置一个DoubleAnimation动画来翻转这个旋转对象。
            Storyboard sboard = new Storyboard();
            DoubleAnimation danima = new DoubleAnimation();//设置rectangle1矩形控件的透明度的Double类型数字变化
            //设置DoubleAnimation动画的作用对象名称和作用对象属性
            danima.SetValue(Storyboard.TargetNameProperty, "rTrans");
            danima.SetValue(Storyboard.TargetPropertyProperty, new PropertyPath("RotateTransform.Angle"));
            //在10秒的时间内让动画作用的角度属性从360到0，且永远循环下去
            danima.From = 360; danima.To = 0;
            danima.Duration = new Duration(new TimeSpan(0, 0, 10));
            danima.RepeatBehavior = RepeatBehavior.Forever;
            sboard.Children.Add(danima);
            layRoot.Resources.Add("colorboard", sboard);
            sboard.Begin();
            #endregion
        }
    }
}
