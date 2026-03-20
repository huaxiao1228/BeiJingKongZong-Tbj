using Hnbc.DSMain.Views.OCRVision.ViewModels;
using System;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Hnbc.DSMain.Views.OCRVision.UC
{
    /// <summary>
    /// CameraShowUC.xaml 的交互逻辑
    /// </summary>
    public partial class CameraShowUC : UserControl
    {
        private CameraShowViewModel viewModel;
        public CameraShowUC()
        {
            
            InitializeComponent();
            Task.Factory.StartNew(() => {
              
                Dispatcher.Invoke((Action)delegate
                {
                    viewModel = new CameraShowViewModel();
                    this.DataContext = viewModel;
                });
              
            });
           
        }

    }
}
