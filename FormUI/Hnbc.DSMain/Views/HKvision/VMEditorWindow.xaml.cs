using System.Windows;
using System.Windows.Interop;
//using VM.Core;

namespace Hnbc.DSMain.Views.HKvision
{
    /// <summary>
    /// VMEditorWindow.xaml 的交互逻辑
    /// </summary>
    public partial class VMEditorWindow : Window
    {
        public VMEditorWindow()
        {
            InitializeComponent();

            //ViewConfigControl.WinformHandle = new WindowInteropHelper(this).Handle;
            //this.Closing += VMEditorWindow_Closing;

        }
        //private void VMEditorWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        //{
        //    if (VmSolution.Instance.IsRunning)
        //    {
        //        MessageBox.Show("流程正在运行中,无法关闭该页面");
        //        e.Cancel = true;
        //    }
        //}

        //private void Window_Unloaded(object sender, RoutedEventArgs e)
        //{
        //    ViewConfigControl.Dispose();
        //}

    }
}
