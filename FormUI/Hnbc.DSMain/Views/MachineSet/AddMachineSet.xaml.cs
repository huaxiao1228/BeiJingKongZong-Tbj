using Hnbc.DSMain.Common;
using Hnbc.Models;
using Hnbc.Tools.Analy;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
namespace Hnbc.DSMain.Views.MachineSet
{
    /// <summary>
    /// AddMachineSet.xaml 的交互逻辑
    /// </summary>
    public partial class AddMachineSet : Window
    {
        /// <summary>
        /// 药品信息
        /// </summary>
        BindingListView<MSysDrug> bindingListView = new BindingListView<MSysDrug>();
        private DsDevmatchSetting _currentData =new DsDevmatchSetting();
        /// <summary>
        /// 当前界面数据
        /// </summary>
        public DsDevmatchSetting CurrentData
        {
            get { return _currentData; }
            set { _currentData = value; }
        }
        /// <summary>
        /// 当前新增的药品模板信息
        /// </summary>
        private string _currentDrugId = string.Empty;
        public AddMachineSet()
        {
            InitializeComponent();
        }
        #region <<Event>>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(this.txtDrugName.Text) && !string.IsNullOrWhiteSpace(this.txtDrugSpec.Text))
            {
                DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.MenstruumDrugID == this._currentDrugId);
                if (setting != null)
                {
                    MessageBox.Show("该药品已经存在模板，请勿重复设置");
                }
                else
                {
                    CurrentData.ResponseDelayed = this.txtResponseDelayed.Text;
                    CurrentData.StickLabelHeight = this.txtStickLabelHeight.Text;
                    CurrentData.PrintingLeft = this.txtLabelLeft.Text;
                    CurrentData.PrintingRight = this.txtLabelRight.Text;
                    CurrentData.StickLabelDelayed = this.txtStickLabelDelayed.Text;
                    CurrentData.DrugName = this.txtDrugName.Text;
                    CurrentData.DrugSpec = this.txtDrugSpec.Text;
                    CurrentData.ProducerName = this.txtProducerName.Text;
                    CurrentData.MenstruumDrugID = _currentDrugId;
                    CurrentData.MachineID = OwnerUser.Instance.CurrentMachine.MachineID;
                    this.DialogResult = true;
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("请选择需要增加模板的药品信息");
            }
        }
        private void txtSelect_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = txtSelect.Text;
            bindingListView.RaiseListChangedEvents = false;
            bindingListView.Where(p => p.FirstPY.ToLower().Contains(searchText.ToLower()) || p.DrugName.Contains(searchText) || p.HISDrugID.Contains(searchText));
            bindingListView.RaiseListChangedEvents = true;
            bindingListView.ResetBindings();
        }
        private void dataGridInfo_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            MSysDrug model = ((DataGrid)sender).CurrentItem as MSysDrug;
            this.txtDrugName.Text = model.DrugName;
            this.txtDrugSpec.Text = model.DrugSpec;
            this.txtProducerName.Text = model.ProducerName;
            this._currentDrugId = model.DrugID;
            DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.MenstruumDrugID == model.DrugID);
            if(setting!=null)
            {
                this.txtResponseDelayed.Text = setting.ResponseDelayed;
                this.txtStickLabelHeight.Text = setting.StickLabelHeight;
                this.txtLabelLeft.Text = setting.PrintingLeft;
                this.txtLabelRight.Text = setting.PrintingRight;
            }
        }
        #endregion
    }
}
