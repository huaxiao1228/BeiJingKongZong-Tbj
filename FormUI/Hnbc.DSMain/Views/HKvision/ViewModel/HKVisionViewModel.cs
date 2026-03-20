using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
//using VM.Core;

namespace Hnbc.DSMain.Views.HKvision.ViewModel
{
    public class HKVisionViewModel : INotifyPropertyChanged
    {


        public event PropertyChangedEventHandler PropertyChanged;
        public const string FailPath = "D:\\WLCProject\\海川智能视觉项目.sol";
        //private VmProcedure _VmProcedure;
        public DelegateCommand EditorCommand { get; set; }

        public DelegateCommand RunCommand { get; set; }

        /// <summary>
        /// 通过修改流程可以运行不同的流程
        /// </summary>
        public string VisionProcessName { get; set; } = "流程1";

        //public VmProcedure VmProcedure
        //{
        //    get { return _VmProcedure; }

        //    set
        //    {
        //        _VmProcedure = value;
        //        PropertyChanged?.Invoke(this, null);
        //    }
        //}



        /// <summary>
        /// 结果更新后触发
        /// </summary>
        public event EventHandler<object> ResultConetentChangedEvent;
        /// <summary>
        /// 执行完成后触发
        /// </summary>
        public event EventHandler ExecuteDoneEvent;

        public HKVisionViewModel()
        {

            EditorCommand = new DelegateCommand(OnEditorCommand);
            RunCommand = new DelegateCommand(OnRunCommand);
            Init();
        }

        private void OnEditorCommand()
        {
            //var editorWindow = new VMEditorWindow();
            //editorWindow.ShowDialog();
        }

        private void OnRunCommand()
        {
            Trigger();
        }

        public void Trigger()
        {
            //VmProcedure.Run();
            OnAsyncExecuteDoneEvent();
        }

        private void Init()
        {
            try
            {
                //if (File.Exists(FailPath))
                //{

                //    //加载项目方案
                //    VmSolution.Load("D:\\WLCProject\\海川智能视觉项目.sol");
                //    //绑定流程
                //    VmProcedure = (VmProcedure)VmSolution.Instance[VisionProcessName];
                //    //显示图像
                //    //VmRender.ModuleSource = _VmProcedure;
                //    VmProcedure.OnWorkEndStatusCallBack -= _VmProcedure_OnWorkEndStatusCallBack;
                //    VmProcedure.OnWorkEndStatusCallBack += _VmProcedure_OnWorkEndStatusCallBack;
                //}
                //else
                //{
                //    MessageBox.Show("方案不存在");
                //}
            }
            catch

            {

            }
        }

        /// <summary>
        /// 流程结束时触发该事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void _VmProcedure_OnWorkEndStatusCallBack(object sender, System.EventArgs e)
        {
            //OnResultContentChangedEvent(GetResult());
            OnAsyncExecuteDoneEvent();
        }

        /// <summary>
        /// 触发新的图像计算结果事件
        /// </summary>
        /// <param name="content"></param>
        protected void OnResultContentChangedEvent(object content)
        {
            ResultConetentChangedEvent?.Invoke(this, content);
        }

        private void OnAsyncExecuteDoneEvent()
        {
            Task.Run(() =>
            {
                ExecuteDoneEvent?.Invoke(this, null);
            });
        }

        //public object GetResult()
        //{
        //    //暂时这样写获取结果，后面根据实际情况再修改代码
        //    //查找流程里名叫Result的模块的结果
        //    //FormatModuleCs.FormatModuleTool module = VmProcedure["Result"] as FormatModuleCs.FormatModuleTool;
        //    //string result = string.Empty;
        //    //List<string> args = new List<string>();
        //    //if (module == null)
        //    //{
        //    //    return null;
        //    //}
        //    //foreach (var fout in module.ModuResult.format_out)
        //    //{
        //    //    args = fout.ToString().Split(',').ToList();

        //    //    //content += $"{fout}\r\n";
        //    //}


        //    return args;
        //}


    }
}
