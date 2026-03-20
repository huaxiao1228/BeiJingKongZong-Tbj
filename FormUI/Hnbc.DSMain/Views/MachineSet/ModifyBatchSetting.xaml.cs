using Hnbc.Models;
using System.Windows;
using System.Windows.Media;
namespace Hnbc.DSMain.Views.MachineSet
{
    /// <summary>
    /// ModifyBatchSetting.xaml 的交互逻辑
    /// </summary>
    public partial class ModifyBatchSetting : Window
    {
        public DsBatchSetting CurrentDsBatchSetting = new DsBatchSetting();
        public ModifyBatchSetting( DsBatchSetting dsBatchSetting)
        {
            InitializeComponent();
            CurrentDsBatchSetting = dsBatchSetting;
            this.InitData();
        }
        private void InitData()
        {
            this.txtScheduleID.Text = CurrentDsBatchSetting.ScheduleID;
            this.txtScheduleName.Text = CurrentDsBatchSetting.ScheduleName;
            this.cboBatchColor.Text = CurrentDsBatchSetting.BatchColor;
            string temp = this.cboBatchColor.Text.Replace("System.Windows.Media.Color", "");
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            CurrentDsBatchSetting.ScheduleID = this.txtScheduleID.Text;
            CurrentDsBatchSetting.ScheduleName = this.txtScheduleName.Text;
            CurrentDsBatchSetting.BatchColor = this.cboBatchColor.Text;
            string temp = this.cboBatchColor.Text.Replace("System.Windows.Media.Color", "");
            //CurrentDsBatchSetting.BatchColor = temp.Trim();
            CurrentDsBatchSetting.BatchBackColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(temp)); 
            this.DialogResult = true;
            this.Close();
        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
