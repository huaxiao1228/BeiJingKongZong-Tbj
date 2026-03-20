using Hnbc.Access.BusinessServer;
using Hnbc.Models;
using System.Windows;
using System.Windows.Media;
namespace Hnbc.DSMain.Views.MachineSet
{
    /// <summary>
    /// AddBatchSetting.xaml 的交互逻辑
    /// </summary>
    public partial class AddBatchSetting : Window
    {
        DsBatchSettingBusiness dsBatchSettingBusiness = new DsBatchSettingBusiness();
        private DsBatchSetting _currentDsBatchSetting = new DsBatchSetting();
        /// <summary>
        /// 当前批次号数据
        /// </summary>
        public DsBatchSetting CurrentDsBatchSetting
        {
            get { return _currentDsBatchSetting; }
            set { _currentDsBatchSetting = value; }
        }
        public AddBatchSetting()
        {
            InitializeComponent();
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            DsBatchSetting setting = new DsBatchSetting();
            if (string.IsNullOrWhiteSpace(this.txtScheduleID.Text))
            {
                MessageBox.Show("请输入批次号");
                return;
            }
            if (string.IsNullOrWhiteSpace(this.txtScheduleName.Text))
            {
                MessageBox.Show("请输入批次号中文");
                return;
            }
            if(string.IsNullOrWhiteSpace(cboBatchColor.Text))
            {
                MessageBox.Show("请选择颜色");
                return;
            }
            setting.ScheduleID = this.txtScheduleID.Text;
            if (dsBatchSettingBusiness.ExistBatchSetting(setting.ScheduleID))
            {
                MessageBox.Show("已存在该批次号，请重新输入");
                return;
            }
            setting.ScheduleName = this.txtScheduleName.Text;
            setting.BatchColor = this.cboBatchColor.Text;
            string temp = this.cboBatchColor.Text.Replace("System.Windows.Media.Color", "");
            //setting.BatchColor = temp.Trim();
            setting.BatchBackColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(temp));
            _currentDsBatchSetting = setting;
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
