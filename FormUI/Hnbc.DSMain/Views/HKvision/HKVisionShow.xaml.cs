using System.Windows.Controls;
//using VM.Core;

namespace Hnbc.DSMain.Views.HKvision
{
    /// <summary>
    /// HKVisionShow.xaml 的交互逻辑
    /// </summary>
    public partial class HKVisionShow : UserControl
    {

        HKvision.ViewModel.HKVisionViewModel _ViewModel;
        public HKVisionShow()
        {
            InitializeComponent();

            _ViewModel = new ViewModel.HKVisionViewModel();
            _ViewModel.ResultConetentChangedEvent += _ViewModel_ResultConetentChangedEvent;
            _ViewModel.ExecuteDoneEvent += _ViewModel_ExecuteDoneEvent;
            this.DataContext = _ViewModel;

        }

        private void _ViewModel_ExecuteDoneEvent(object sender, System.EventArgs e)
        {
            //var proObject = sender as ViewModel.HKVisionViewModel;
            //var produce = VmSolution.Instance[proObject.VisionProcessName] as VmProcedure;
            //Dispatcher.Invoke(() =>
            //{
            //    VmRender.ModuleSource = produce;
            //});
        }

        /// <summary>
        /// 外部触发视觉时使用
        /// </summary>
        public void TriggerVision()
        {
            _ViewModel.Trigger();
        }


        private void _ViewModel_ResultConetentChangedEvent(object sender, object e)
        {
            //var obj = (HKVisionViewModel)sender as HKVisionViewModel;

            //先验证一下前端绑定的能不能正常更新
            //var result = e.ToString();
            //ServerLog.Instance.MainLog.Info("接收到相机识别结果:" + result);
            //VmRender.ModuleSource = _ViewModel.VmProcedure;


            string result = e.ToString();


        }
    }
}
