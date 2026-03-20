using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WPF.CustomControls.Util;
using System.Windows;

namespace WPF.CustomControls
{
    public class DazzleWindow : Window
    {
        public DazzleWindow()
        {
            this.DefaultStyleKey = typeof(DazzleWindow);

            //缩放，最大化修复
#if(DEBUG)
            WindowBehaviorHelper wh = new WindowBehaviorHelper(this);
            wh.RepairBehavior();
#endif

            this.MouseLeftButtonDown += new System.Windows.Input.MouseButtonEventHandler(DazzleWindow_MouseLeftButtonDown);
        }

        void DazzleWindow_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            this.DragMove(); 
        }
    }
}
