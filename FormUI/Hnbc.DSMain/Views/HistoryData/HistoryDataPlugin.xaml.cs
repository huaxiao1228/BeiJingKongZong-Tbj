using Hnbc.Access.BusinessServer;
using Hnbc.DSMain.Common;
using Hnbc.Models;
using Hnbc.Tools.Analy;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
namespace Hnbc.DSMain.Views
{
    /// <summary>
    /// HistoryDataPlugin.xaml 的交互逻辑
    /// </summary>
    public partial class HistoryDataPlugin : UserControl,IPlugin
    {
        //获取贴标历史数据
        private DsRecordBusiness _dsRecordBusiness = new DsRecordBusiness();
        private DsPrescriptionDetailBusiness _dsPrescripionDetailBusiness = new DsPrescriptionDetailBusiness();
        /// <summary>
        /// 选择的需要补打印的数据
        /// </summary>
        private List<DsRecord> _selectedRecord = new List<DsRecord>();
        public HistoryDataPlugin()
        {
            InitializeComponent();
            this.Width = SystemParameters.PrimaryScreenWidth;
            this.Height = SystemParameters.PrimaryScreenHeight - 120;
            List<DsBatchSetting> batchSetting = new List<DsBatchSetting>();
            DsBatchSetting setting = new DsBatchSetting();
            //setting.BatchID = string.Empty;
            //setting.BatchNo = string.Empty;
            //batchSetting.Add(setting);
            batchSetting.AddRange(SysMemory.Instance.ListDsBatchSetting);
            this.TxtBatchID.ItemsSource = batchSetting;
            TxtBatchID.SelectedValuePath = "ScheduleName";
            TxtBatchID.DisplayMemberPath = "ScheduleName";
            txtSDate.Value = TimeUtil.GetDateBegin(System.DateTime.Now.AddDays(0));
            txtEDate.Value = TimeUtil.GetDateEnd(System.DateTime.Now.AddDays(0));
        }
        #region IPlugin 成员
        public ContainerStandard ParentContainer
        {
            get;
            set;
        }
        public void Initialize()
        {
        }
        public void Refresh()
        {
        }
        public void Stop()
        {
            throw new NotImplementedException();
        }
        public void Destory()
        {
            //throw new NotImplementedException();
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
        /// <summary>
        /// 补打印事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param> 
        private void btnAddTranPrint_Click(object sender, RoutedEventArgs e)
        {
            if(_selectedRecord.Count==0)
            {
                MessageBox.Show("请选择需要补充的处方");
                return;
            }
            List<string> prescSuccessDatas = new List<string>();
            //等待需求
            foreach (var item in _selectedRecord)
            {
                
                if (!_dsPrescripionDetailBusiness.FillUpdateDsPrescripion(item.PrescriptionID))
               {
                   
                   prescSuccessDatas.Add(item.PrescriptionID);
                   continue;
               }
            }
            if(prescSuccessDatas.Count==0)
            {              
                MessageBox.Show("已加入补充打印队列，请返回贴标界面，重新查询数据即可");
                _selectedRecord = new List<DsRecord>();
                foreach (var v in dataQueueList.Items)
                {
                    DsRecord rd = (DsRecord)v;
                    rd.IsCheck = false;
                }
                dataQueueList.Items.Refresh();

            }
            else
            {
                string msg = string.Empty;
                foreach (var item in prescSuccessDatas)
                {
                    msg += item + ",";
                }
                MessageBox.Show(string.Format("以下处方添加补充队列失败，请重新添加或者联系工程师:{0}", msg));
            }
        }
        /// <summary>
        /// 查询事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnQuery_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(this.txtSDate.Text))
            {
                MessageBox.Show("请选择开始时间");
            }
            if(string.IsNullOrWhiteSpace(this.txtEDate.Text))
            {
                MessageBox.Show("请选择结束时间");
            }
            string batchName="";
            if (this.TxtBatchID.SelectedValue != null)
            {
                batchName=this.TxtBatchID.SelectedValue.ToString();
            }
            List<DsRecord> lstDsRecord = _dsRecordBusiness.GetRecordByInfo(Convert.ToDateTime(this.txtSDate.Text), Convert.ToDateTime(this.txtEDate.Text), batchName, this.TxtPrintNum.Text, this.TxtLableBarCode.Text);
            this.dataQueueList.ItemsSource = lstDsRecord;
        }
        /// <summary>
        /// 勾选事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ckbSelectedAll_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox chk = sender as CheckBox;
            if(chk.IsChecked == true)
            {
                DsRecord record = this.dataQueueList.SelectedItem as DsRecord;
                if(!_selectedRecord.Contains(record))
                {
                    record.IsCheck = true;
                    _selectedRecord.Add(record);
                }
            }
            else
            {
                DsRecord record = this.dataQueueList.SelectedItem as DsRecord;
                if(_selectedRecord.Contains(record))
                {
                    record.IsCheck = false;
                    _selectedRecord.Remove(record);
                }
            }
           //CheckBox chk = e.s
        }
    }
}
