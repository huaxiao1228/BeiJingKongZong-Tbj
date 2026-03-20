using Hnbc.Access.BusinessServer;
using Hnbc.DSMain.Common;
using Hnbc.DSMain.PrintTemplate;
using Hnbc.DSMain.Views.MachineSet;
using Hnbc.Models;
using Hnbc.Protocol.SerialCode.DS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace Hnbc.DSMain.Views
{
    /// <summary>
    /// MachineSetPlugin.xaml 的交互逻辑
    /// </summary> 
    public partial class MachineSetPlugin : UserControl, IPlugin
    {
        /// <summary>
        /// 数据库业务
        /// </summary>
        private DsDevmatchSettingBusiness dsDevmatchSetting = new DsDevmatchSettingBusiness();
        private DsPrintDetBusiness dsPrintDetBusiness = new DsPrintDetBusiness();
        private DsBatchSettingBusiness dsBatchSettingBusiness = new DsBatchSettingBusiness();
        private DsPrescriptionDetailBusiness _dsPrescriptionDetailBusiness = new DsPrescriptionDetailBusiness();
        /// <summary>
        /// 当前获取还未配置的贴标参数
        /// </summary>
        private List<DsDevmatchSetting> CurrentDsDevmatchSetting = new List<DsDevmatchSetting>();
        /// <summary>
        /// 当前批号数据
        /// </summary>
        private List<DsBatchSetting> CurrentDsBatchSetting = new List<DsBatchSetting>();
        public MachineSetPlugin()
        {
            InitializeComponent();
            this.Width = SystemParameters.PrimaryScreenWidth;
            this.Height = SystemParameters.PrimaryScreenHeight - 120;
        }
        #region IPlugin 成员
        public ContainerStandard ParentContainer
        {
            get;
            set;
        }
        public void Initialize()
        {
            InitPrintData();
        }
        public void Refresh()
        {
            dataGridInfoDJH.ItemsSource = _dsPrescriptionDetailBusiness.getNums();
        }
        public void Stop()
        {
            throw new NotImplementedException();
        }
        public void Destory()
        {
        }
        public void ReviceMessage(string receiverName, string messageType, MessageOption option, Action<MessageOption> callback = null)
        {
            throw new NotImplementedException();
        }
        public string GetName()
        {
            return this.ToString();
        }
        #endregion
        #region <<高度设置>>
        private void btnUp_Click(object sender, RoutedEventArgs e)
        {
            byte[] buff = FactoryCommand.MachineUp();
            SerialAgrMian.Instance.AddSendQueue(buff);
        }
        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            byte[] buff = FactoryCommand.MachineStop();
            SerialAgrMian.Instance.AddSendQueue(buff);
        }
        private void btnDown_Click(object sender, RoutedEventArgs e)
        {
            byte[] buff = FactoryCommand.MachineDown();
            SerialAgrMian.Instance.AddSendQueue(buff);
        }
        private void chkThree_Click(object sender, RoutedEventArgs e)
        {
            CheckBox chk = sender as CheckBox;
            switch (chk.Name)
            {
                case "chkFrist":
                    if (chk.IsChecked == true)
                    {
                        chkSecond.IsChecked = false;
                        chkThree.IsChecked = false;
                    }
                    break;
                case "chkSecond":
                    if (chk.IsChecked == true)
                    {
                        chkFrist.IsChecked = false;
                        chkThree.IsChecked = false;
                    }
                    break;
                case "chkThree":
                    if (chk.IsChecked == true)
                    {
                        chkFrist.IsChecked = false;
                        chkSecond.IsChecked = false;
                    }
                    break;
            }
        }
        private void btnSet_Click(object sender, RoutedEventArgs e)
        {
            SendProtocol send = new SendProtocol();
            byte[] buff;
            if (chkFrist.IsChecked == true)
            {
                buff = FactoryCommand.MachineSaveFrist();
            }
            else if (chkSecond.IsChecked == true)
            {
                buff = FactoryCommand.MachineSaveSecond();
            }
            else if (chkThree.IsChecked == true)
            {
                buff = FactoryCommand.MachineSaveThree();
            }
            else
            {
                //一个都没选择，则不设定位置
                return;
            }
            //byte[] buff = FactoryCommand.MachineUp();
            SerialAgrMian.Instance.AddSendQueue(buff);
        }
        private void btnInput_Click(object sender, RoutedEventArgs e)
        {
            SendProtocol send = new SendProtocol();
            byte[] buff;
            if (chkFrist.IsChecked == true)
            {
                buff = FactoryCommand.MachineInputFrist();
            }
            else if (chkSecond.IsChecked == true)
            {
                buff = FactoryCommand.MachineInputSecond();
            }
            else if (chkThree.IsChecked == true)
            {
                buff = FactoryCommand.MachineInputThree();
            }
            else
            {
                //一个都没选择则不发送指令到下位机
                return;
            }
            SerialAgrMian.Instance.AddSendQueue(buff);
        }
        #endregion
        #region <<打印机参数>>
        private void InitPrintData()
        {
            dataGridInfo.ItemsSource = SysMemory.Instance.ListDsDevmatchSetting;
            dgBatchData.ItemsSource = SysMemory.Instance.ListDsBatchSetting;
            dataGridInfoDJH.ItemsSource = _dsPrescriptionDetailBusiness.getNums();
            string menstruum = ConfigUtil.Instance.Menstruum;
            if (string.Compare(menstruum, "1") == 0)
            {
                this.chkMainDrug.IsChecked = true;
            }
            this.chkisPrint.IsChecked = ConfigUtil.Instance.IsPrintMsg;
            //else
            //{
            //    this.chkMenstruum.IsChecked = true;
            //}
            this.chkVison.IsChecked = System.Configuration.ConfigurationManager.AppSettings["IsVision"] == "1" ? true : false;
            this.txtIntervalTime.Text = ConfigurationManager.AppSettings["zsdTime"];
        }
        #endregion
        #region <<打印模板设置>>
        /// <summary>
        /// 刷新参数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            CurrentDsDevmatchSetting = dsDevmatchSetting.GetDatailDevmatchSetting();
            foreach (DsDevmatchSetting item in CurrentDsDevmatchSetting)
            {
                if (SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.MenstruumDrugID == item.MenstruumDrugID) == null)
                {
                    //machineID重新进行赋值
                    item.MachineID = OwnerUser.Instance.CurrentMachine.MachineID;
                    if (dsDevmatchSetting.AddDevmatchSetting(item))
                    {
                        SysMemory.Instance.ListDsDevmatchSetting.Add(item);
                    }
                }
            }
            dataGridInfo.ItemsSource = SysMemory.Instance.ListDsDevmatchSetting.OrderBy(t=>t.BatchSortNum);
            dataGridInfo.Items.Refresh();
        }
        /// <summary>
        /// 新增需要配置的溶液模板
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddMachineSet add = new AddMachineSet();
            add.WindowState = WindowState.Normal;
            add.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            if (add.ShowDialog() == true)
            {
                DsDevmatchSetting model = add.CurrentData;
                model.MachineID = OwnerUser.Instance.CurrentMachine.MachineID;
                if (dsDevmatchSetting.AddDevmatchSetting(model))
                {
                    SysMemory.Instance.ListDsDevmatchSetting.Add(model);
                    dataGridInfo.ItemsSource = SysMemory.Instance.ListDsDevmatchSetting;
                    dataGridInfo.Items.Refresh();
                }
            }
        }
        /// <summary>
        /// 删除当前不需要配置的溶液模板
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("确定需要删除本模板信息", "警告", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                DsDevmatchSetting setting = this.dataGridInfo.SelectedItem as DsDevmatchSetting;
                if (dsDevmatchSetting.DeleteDevmatchSetting(setting))
                {
                    SysMemory.Instance.ListDsDevmatchSetting.Remove(setting);
                    dataGridInfo.ItemsSource = SysMemory.Instance.ListDsDevmatchSetting.OrderBy(t => t.BatchSortNum); 
                    dataGridInfo.Items.Refresh();
                }
            }
        }
        /// <summary>
        /// 修改当前的溶液模板
        /// </summary>
        /// <param name="sender"></param> 
        /// <param name="e"></param>
        private void btnMit_Click(object sender, RoutedEventArgs e)
        {
            DsDevmatchSetting setting = this.dataGridInfo.SelectedItem as DsDevmatchSetting;
            ModifyMachineSet set = new ModifyMachineSet(setting);
            set.WindowState = WindowState.Normal;
            set.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            if (set.ShowDialog() == true)
            {
                if (dsDevmatchSetting.UpdateDevmatchSetting(setting))
                {
                    DsDevmatchSetting temp = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.MenstruumDrugID == setting.MenstruumDrugID);
                    dataGridInfo.ItemsSource = SysMemory.Instance.ListDsDevmatchSetting.OrderBy(t => t.BatchSortNum); 
                    this.dataGridInfo.Items.Refresh();
                }
            }
        }
        /// <summary>
        /// 设计打印机的模板
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnPrintTemplate_Click(object sender, RoutedEventArgs e)
        {
            List<DSPrintDet> printDet = dsPrintDetBusiness.GetDsPrintDet();
            DsDevmatchSetting setting = this.dataGridInfo.SelectedItem as DsDevmatchSetting;
            ReportBaseModel model = new ReportBaseModel();
            Dictionary<string, string> dicTemp = new Dictionary<string, string>();
            foreach (var item in printDet)
            {
                dicTemp.Add(item.FieldName, item.LabelField);
            }
            FrmPrintSet frmSet = new FrmPrintSet(dicTemp, setting.MenstruumDrugID);
            frmSet.Show();
        }
        #endregion
        /// <summary>
        /// 删除批号
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnBatchDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("确定要删除该批号数据？", "提示", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                DsBatchSetting setting = this.dgBatchData.SelectedItem as DsBatchSetting;
                if (dsBatchSettingBusiness.DeleteDsBatchSetting(setting))
                {
                    SysMemory.Instance.ListDsBatchSetting.Remove(setting);
                    this.dgBatchData.Items.Refresh();
                }
            }
        }
        /// <summary>
        /// 修改批号 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnBatchModity_Click(object sender, RoutedEventArgs e)
        {
            DsBatchSetting dssetting = this.dgBatchData.SelectedItem as DsBatchSetting;
            ModifyBatchSetting setting = new ModifyBatchSetting(dssetting);
            if (setting.ShowDialog() == true)
            {
                if (dsBatchSettingBusiness.UpdateBatchSetting(setting.CurrentDsBatchSetting))
                {
                    this.dgBatchData.Items.Refresh();
                }
            }
        }
        /// <summary>
        /// 获取批号
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnBatchRefresh_Click(object sender, RoutedEventArgs e)
        {
            CurrentDsBatchSetting = dsBatchSettingBusiness.GetDsBatchSettingByDescDatas();
            foreach (DsBatchSetting item in CurrentDsBatchSetting)
            {
                if (SysMemory.Instance.ListDsBatchSetting.FirstOrDefault(p => p.ScheduleID == item.ScheduleID) == null)
                {
                    //设备ID进行赋值，进行批次自定义分配
                    item.MachineID = OwnerUser.Instance.CurrentMachine.MachineID;
                    if (dsBatchSettingBusiness.AddBatchSetting(item))
                    {
                        string temp = item.BatchColor.Replace("System.Windows.Media.Color", "");
                        item.BatchBackColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString(temp));   
                        SysMemory.Instance.ListDsBatchSetting.Add(item);
                    }
                }
            }
            dgBatchData.ItemsSource = SysMemory.Instance.ListDsBatchSetting;
            dgBatchData.Items.Refresh();
        }
        /// <summary>
        /// 新增批号
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnBatchAdd_Click(object sender, RoutedEventArgs e)
        {
            AddBatchSetting setting = new AddBatchSetting();
            if (setting.ShowDialog() == true)
            {
                DsBatchSetting model = setting.CurrentDsBatchSetting;
                if (dsBatchSettingBusiness.AddBatchSetting(model))
                {
                    SysMemory.Instance.ListDsBatchSetting.Add(model);
                    this.dgBatchData.Items.Refresh();
                }
            }
        }
        private void btnRefresh1_Click(object sender, RoutedEventArgs e)
        {
            dataGridInfoDJH.ItemsSource = _dsPrescriptionDetailBusiness.getNums();
            dataGridInfoDJH.Items.Refresh();
        }
        private void btnMit1_Click(object sender, RoutedEventArgs e)
        {
            ConfirmForm frm = new ConfirmForm();
            frm.ShowDialog();
            if (frm.IsOK == true)
            {
                DsPrescriptionDetail setting = this.dataGridInfoDJH.SelectedItem as DsPrescriptionDetail;
                _dsPrescriptionDetailBusiness.Update("", setting.DocumentNumber);
                btnRefresh1_Click(null, null);
            }
        }
        #region <<宽度>>
        /// <summary>
        /// 右松
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRightLoose_Click(object sender, RoutedEventArgs e)
        {
            byte[] buff = FactoryCommand.RightLoose();
            SerialAgrMian.Instance.AddSendQueue(buff);
        }
        /// <summary>
        /// 右紧
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRightTight_Click(object sender, RoutedEventArgs e)
        {
            byte[] buff = FactoryCommand.RightTight();
            SerialAgrMian.Instance.AddSendQueue(buff);
        }
        /// <summary>
        /// 左紧
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLeftTight_Click(object sender, RoutedEventArgs e)
        {
            byte[] buff = FactoryCommand.LeftTight();
            SerialAgrMian.Instance.AddSendQueue(buff);
        }
        /// <summary>
        /// 左松
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLeftLoose_Click(object sender, RoutedEventArgs e)
        {
            byte[] buff = FactoryCommand.LeftLoose();
            SerialAgrMian.Instance.AddSendQueue(buff);
        }
        #endregion
        #region < 溶媒 >
        string _menstruum = string.Empty;
        /// <summary>
        /// 选择打印模式
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chkMenstruum_Click(object sender, RoutedEventArgs e)
        {
            CheckBox chk = sender as CheckBox;
            switch (chk.Name)
            {
                case "chkMainDrug":
                    if (chk.IsChecked == true)
                    {
                        //chkMenstruum.IsChecked = false;
                        _menstruum = "1";
                    }
                    break;
                case "chkMenstruum":
                    if (chk.IsChecked == true)
                    {
                        chkMainDrug.IsChecked = false;
                        _menstruum = "2";
                    }
                    break;
            }
        }
        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            Configuration cfa = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            string IsPrintMsg = chkisPrint.IsChecked.ToString();
            cfa.AppSettings.Settings["IsPrintMsg"].Value = IsPrintMsg;
            //if(chkMenstruum.IsChecked==true||chkMainDrug.IsChecked==true)
            //{
            //     cfa.AppSettings.Settings["MenstruumSet"].Value = _menstruum;

            //    ConfigUtil.Instance.Menstruum = _menstruum;
            //}
            //else
            //{
            //    MessageBox.Show("请选择贴标模式");
            //}
            if (chkisPrint.IsChecked == true)
                SerialAgrMian.Instance.isPrint = true;
            else
                SerialAgrMian.Instance.isPrint = false;
            string IsVision = chkVison.IsChecked == true ? "1" : "0";
            cfa.AppSettings.Settings["IsVision"].Value = IsVision;

            int intervalTime;
            try
            {
                intervalTime = Convert.ToInt32(this.txtIntervalTime.Text.ToString());
            }
            catch (Exception)
            {

                MessageBox.Show("请输入正确的数值！","错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            if(intervalTime <= 100)
            {
                MessageBox.Show("溶媒间隔时间过小！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            cfa.AppSettings.Settings["zsdTime"].Value = intervalTime.ToString();

            ConfigUtil.Instance.ZsdTime = intervalTime;
            cfa.Save();
            MessageBox.Show("参数保存成功!", "提示", MessageBoxButton.OK, MessageBoxImage.Asterisk);
        }
        #endregion
    }
}
