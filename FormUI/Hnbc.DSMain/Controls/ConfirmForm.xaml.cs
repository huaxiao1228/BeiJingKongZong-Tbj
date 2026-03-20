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

namespace Hnbc.DSMain
{
    /// <summary>
    /// ConfirmForm.xaml 的交互逻辑
    /// </summary>
    public partial class ConfirmForm : Window
    {
        public bool IsOK = false;
        public ConfirmForm()
        {
            InitializeComponent();
        }

        private void BtnNo_Click(object sender, RoutedEventArgs e)
        {
            IsOK = false;
            Close();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            IsOK = true;
            Close();
        }
    }
}
