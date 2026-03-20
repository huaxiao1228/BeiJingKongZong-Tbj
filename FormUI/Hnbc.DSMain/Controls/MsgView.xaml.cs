using MahApps.Metro.Native;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Hnbc.Tools.Logs;
using System.Reflection;

namespace Hnbc.DSMain.Controls
{
    /// <summary>
    /// MsgView.xaml 的交互逻辑
    /// </summary>
    public partial class MsgView : Window
    {
        public string msg;
        public bool isUnit = false;
        public MsgView()
        {
            InitializeComponent();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(msg))
                lblMsg.Content = msg;
            if(isUnit)
            {
                BtnOk.Visibility = Visibility.Hidden;
                Task.Factory.StartNew(() =>
                {
                    ServerLog.Instance.MainLog.Info($"加载开始");
                    Hnbc.DSMain.Views.OCRVision.CameraTriggetGanage.Instance.OpenCamera();
                    ServerLog.Instance.MainLog.Info($"加载结束");
                    this.Dispatcher.Invoke((Action)delegate
                    {
                        this.Close();
                    });

                });
            }
            else
                BtnOk.Visibility = Visibility.Visible;
        }
    }
}
