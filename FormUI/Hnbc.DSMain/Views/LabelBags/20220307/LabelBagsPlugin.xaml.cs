using Hnbc.Access.BusinessServer;
using Hnbc.Access.BusinessServer.DS;
using Hnbc.DSMain.Common;
using Hnbc.DSMain.GroupModel;
using Hnbc.Models;
using Hnbc.Models.DS;
using Hnbc.Protocol.SerialCode;
using Hnbc.Protocol.SerialCode.DS;
using Hnbc.Tools.Analy;
using Hnbc.Tools.FastJson;
using Hnbc.Tools.Logs;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
namespace Hnbc.DSMain.Views
{
    /// <summary>
    /// LabelBagsPlugin.xaml 的交互逻辑
    /// </summary>
    public partial class LabelBagsPlugin : UserControl, IPlugin
    {
        #region 定义变量
        /// <summary>
        /// 数据库业务层
        /// </summary>
        private DsPrescriptionDetailBusiness _dsPrescriptionDetailBusiness = new DsPrescriptionDetailBusiness();
        private MSysDictionaryBusiness _msysDictionaryBusiness = new MSysDictionaryBusiness();
        private DsRecordBusiness _dsRecordBusiness = new DsRecordBusiness();
        private DsPrintSerialNumBusiness _dsPrintSerialNumBusiness = new DsPrintSerialNumBusiness();
        /// <summary>
        /// 当前贴标批号
        /// </summary>
        private string _currentScheduleID = string.Empty;
        /// <summary>
        /// 当前选择的主药ID
        /// </summary>
        private string _currentSelectMainDrug = string.Empty;
        public LabelBagsPlugin()
        {
            InitializeComponent();
            this.Width = SystemParameters.PrimaryScreenWidth;
            this.Height = SystemParameters.PrimaryScreenHeight - 120;
            this.txtSDate.Value = TimeUtil.GetDateBegin(System.DateTime.Now.AddDays(1));
            this.txtEDate.Value = TimeUtil.GetDateEnd(System.DateTime.Now.AddDays(1));
            //界面启动后加载数据
            this.Loaded += LabelBagsPlugin_Loaded;
        }
        /// <summary>
        /// 当前打印序号
        /// </summary>
        private string _currentPrintSerial = string.Empty;
        /// <summary>
        /// 当前打印序号对象
        /// </summary>
        DsPrintSerialNum _dsPrintSerial = new DsPrintSerialNum();
        /// <summary>
        /// 点击自动贴标
        /// </summary>
        //private string _isAuto = "1";
        void LabelBagsPlugin_Loaded(object sender, RoutedEventArgs e)
        {
            _dsPrintSerial = _dsPrintSerialNumBusiness.GetPrintSerialNumByMachineId(OwnerUser.Instance.CurrentMachine.MachineID);
            if (_dsPrintSerial.RefreshTime.Day == System.DateTime.Now.Day)
            {
                _currentPrintSerial = _dsPrintSerial.PrintNum;
            }
            else
            {
                _dsPrintSerial.RefreshTime = System.DateTime.Now;
                _dsPrintSerial.PrintNum = ConfigUtil.Instance.PrintSerial;
                _currentPrintSerial = _dsPrintSerial.PrintNum;
                _dsPrintSerialNumBusiness.UpdatePrintSerialNum(_dsPrintSerial);
            }
        }
        #endregion
        #region <<Properties>>
        /// <summary>
        /// 当前已选择药理分类
        /// </summary>
        private List<MSysDictionary> _currentSelectPharmacology = new List<MSysDictionary>();
        private string[] _currentPharmacology;
        /// <summary>
        /// 当前处方详情信息
        /// </summary>
        private List<DsPrescriptionDetail> _currentPrescriptionDetail = new List<DsPrescriptionDetail>();
        private List<DsPrescriptionDetail> _currentPrescriptionDetailMainDrug = new List<DsPrescriptionDetail>();
        private List<DsPrescriptionDetail> _currentPrescriptionDetailMenstruum = new List<DsPrescriptionDetail>();
        /// <summary>
        /// 当前批次选择
        /// </summary>
        private string[] _currentBatchNo;
        private List<string> _selectedBatchNo = new List<string>();
        //当前汇总的主药信息，批次信息
        private List<MainDrugGroup> CurrentMainDrugs = new List<MainDrugGroup>();
        //当前汇总主药溶媒信息
        private List<MenstruumGroup> CurrentMenstruumGroup = null;
        //存储临常信息
        //private string[] _currentStandingOrder;
        //private List<MSysDictionary> _currentSelectStandingOrder = new List<MSysDictionary>();
        /// <summary>
        /// 当前打印的分组
        /// </summary>
        private string _dicCurrentKey = string.Empty;
        /// <summary>
        /// 当前分组完成数据
        /// </summary>
        private Dictionary<string, List<DsPrescriptionDetail>> _currentGroupDsPrescriptionDetail = new Dictionary<string, List<DsPrescriptionDetail>>();
        #endregion
        #region IPlugin 成员
        public ContainerStandard ParentContainer { get; set; }
        public void Refresh() { }
        public void Stop() { }
        public void Destory() { }
        public void ReviceMessage(string receiverName, string messageType, MessageOption option, Action<MessageOption> callback = null) { }
        public string GetName() { return this.ToString(); }
        public string startTime = string.Empty;
        public string endTime = string.Empty;
        public string batchName = string.Empty;
        public void Initialize()
        {
            double WidthCoefficient = 0.5;
            gridLeft.Width = new GridLength(SystemParameters.WorkArea.Width * WidthCoefficient);
            //药理分类字典信息
            List<MSysDictionary> temp = _msysDictionaryBusiness.GetMSysDictionaryDatas("YLFL");
            //List<MSysDictionary> tempStandingOrder = _msysDictionaryBusiness.GetMSysDictionaryDatas("LCYZ");
            this.cbPharmacology.ItemsSource = temp;
            //this.cbStandingOrder.ItemsSource = tempStandingOrder;
            this.cbBatchID.ItemsSource = SysMemory.Instance.ListDsBatchSetting;
            LabelQueueProc.Instance.OnBatchCompleteArgs = OnBatchCompleteArgs;
            LabelQueueProc.Instance.OnBatchLabelingArgs = OnBatchLabelingArgs;
            this._currentBatchNo = new string[SysMemory.Instance.ListDsBatchSetting.Count];
            _currentPharmacology = new string[temp.Count];
            //药理分类
            for (int i = 0; i < temp.Count; i++)
            {
                this._currentSelectPharmacology.Add(temp[i]);
                this.cbPharmacology.Text += temp[i].DictionaryValue + ",";
                this._currentPharmacology[i] = temp[i].DictionaryKey;
            }
            ////临时长期医嘱搜索框
            //_currentStandingOrder = new string[tempStandingOrder.Count];
            //for (int i = 0; i < tempStandingOrder.Count; i++)
            //{               
            //    this._currentSelectStandingOrder.Add(tempStandingOrder[i]);
            //    this.cbStandingOrder.Text += tempStandingOrder[i].DictionaryValue + ",";
            //    this._currentStandingOrder[i] = tempStandingOrder[i].DictionaryKey;
            //}
        }
        #endregion
        #region <<Event>>
        //#region 临时长期医嘱选择
        ///// <summary>
        ///// 病理分析
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //private void cbStandingOrder_Checked(object sender, RoutedEventArgs e)
        //{
        //    CheckBox cbs = sender as CheckBox;
        //    MSysDictionary temp = cbs.Tag as MSysDictionary;
        //    if (cbs.IsChecked == true)
        //    {
        //        if (_currentSelectStandingOrder.FirstOrDefault(p => p.DictionaryKey == temp.DictionaryKey) == null)
        //        {
        //            _currentSelectStandingOrder.Add(temp);
        //        }
        //    }
        //    else if (cbs.IsChecked == false)
        //    {
        //        MSysDictionary model = _currentSelectStandingOrder.FirstOrDefault(p => p.DictionaryKey == temp.DictionaryKey);
        //        if (model != null)
        //        {
        //            _currentSelectStandingOrder.Remove(model);
        //        }
        //    }
        //}
        ///// <summary>
        ///// 选择下拉框关闭时，对TEXT赋值
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //private void cbStandingOrder_DropDownClosed(object sender, EventArgs e)
        //{
        //    this.cbStandingOrder.Text = string.Empty;
        //    this._currentStandingOrder = new string[_currentSelectStandingOrder.Count];
        //    int i = 0;
        //    foreach (MSysDictionary item in _currentSelectStandingOrder)
        //    {
        //        this.cbStandingOrder.Text += item.DictionaryValue + ",";
        //        _currentStandingOrder[i] = item.DictionaryKey;
        //        i++;
        //    }
        //}
        //#endregion
        /// <summary>
        /// 查询溶媒
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(this.txtSDate.Text))
            {
                startTime = ((DateTime)txtSDate.Value).ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                startTime = TimeUtil.GetTodayBegin().ToString("yyyy-MM-dd HH:mm:ss");
            }
            //没选时间，默认当天时间
            if (!string.IsNullOrWhiteSpace(this.txtEDate.Text))
            {
                endTime = ((DateTime)txtEDate.Value).ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                endTime = TimeUtil.GetTodayEnd().ToString("yyyy-MM-dd HH:mm:ss");
            }
            if (_selectedBatchNo.Count == 0)
            {
                MessageBox.Show("请选择批次再进行查询！");
                return;
            }
            //所有的处方信息（过滤掉长期和临时）
            _currentPrescriptionDetail = _dsPrescriptionDetailBusiness.GetPrescriptionDetailDatas(startTime, endTime, "0", batchName);//.Where(p => p.Standingorder.In<string>(_currentStandingOrder)).ToList();
            #region   过滤掉没有溶媒的数据
            //所有主药
            _currentPrescriptionDetailMenstruum = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 0 && p.Pharmacology.In<string>(_currentPharmacology)).ToList();
            List<DsPrescriptionDetail> ddTemp = new List<DsPrescriptionDetail>();
            foreach (DsPrescriptionDetail item in _currentPrescriptionDetailMenstruum)
            {
                List<DsPrescriptionDetail> presDatas = this._currentPrescriptionDetail.Where(p => p.PrescriptionID == item.PrescriptionID).ToList();
                ddTemp.AddRange(presDatas);
            }
            //过滤后的数据进行赋值
            _currentPrescriptionDetail = ddTemp;
            #endregion
            //按照柜号进行排序
            CurrentMainDrugs = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 1 && p.Pharmacology.In<string>(_currentPharmacology)).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(x => new MainDrugGroup
                {
                    DrugName = x.First().DrugName,
                    DrugId = x.First().DrugID,
                    DrugSpec = x.First().DrugSpec,
                    ScheduleName = x.First().ScheduleName,
                    ScheduleId = x.First().ScheduleID,
                    Pharmacology = x.First().Pharmacology,
                    BatchColor = x.First().BatchColor,
                    ShelfNumber = x.First().Extended2,//药架货位号
                    TotalCountQty = x.Count(),//总数
                    CurrentCountQty = 0  //已经贴标数量
                }).OrderBy(t => t.ShelfNumber).ToList();//按照柜号进行排序；再按照货位号进行排序
            ////过滤出溶媒=>溶媒分组=>统计分组结果
            CurrentMenstruumGroup = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 0).GroupBy(s => s.DrugID).Select(x => new MenstruumGroup
            {
                MenstruumDrugName = x.First().DrugName,
                MenstruumDrugID = x.First().DrugID,
                MenstruumDrugSpec = x.First().DrugSpec,
                TotalCountQty = x.Count(),
                CurrentCountQty = 0
            }).ToList();
            if (CurrentMenstruumGroup != null)
            {
                this.lblTotal.Text = string.Format("总数:{0}", CurrentMenstruumGroup.Sum(t => t.TotalCountQty));
            }
            listWrapPanel.Items.Clear();
            SysMemory.Instance.MenoryMainDrugs.Clear();
            foreach (var item in CurrentMainDrugs)
            {
                Drawer_dcyh btn = new Drawer_dcyh();
                btn.SetData(item);
                double znyhWidth = (gridLeft.Width.Value) - 60;
                btn.Width = znyhWidth;
                btn.OnClickDrawerEventArgs += OnClickDrawerEventArgs;
                listWrapPanel.Items.Add(btn);
                string key = string.Format("{0}-{1}", item.DrugId, item.ScheduleId);
                SysMemory.Instance.MenoryMainDrugs.Add(key, btn);
            }
        }
        string mainDrugName = "";
        public void OnClickDrawerEventArgs(MainDrugGroup model)
        {
            this.lblBatch.Text = string.Format("批号：{0}", model.ScheduleName);
            this.lblBatch.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(model.BatchColor.Replace("System.Windows.Media.Color", "")));
            this.lblComplete.Text = "0";
            this.lblDrugSpec.Text = string.Format("规格:{0}", model.DrugSpec);
            mainDrugName = model.DrugName;
            //清空队列
            _currentGroupDsPrescriptionDetail.Clear();
            List<DsPrescriptionDetail> LstMainDrug = this._currentPrescriptionDetail.Where(p => p.DrugID == model.DrugId && p.IsMenstruum == 1 && p.ScheduleID == model.ScheduleId && p.PrescriptionStatus == "0").ToList();
            List<DsPrescriptionDetail> lstPresc = new List<DsPrescriptionDetail>();
            foreach (var item in LstMainDrug)
            {
                lstPresc.AddRange(this._currentPrescriptionDetail.Where(p => p.PrescriptionID == item.PrescriptionID));
            }
            //过滤出溶媒=>溶媒分组=>统计分组结果
            CurrentMenstruumGroup = lstPresc.Where(p => p.IsMenstruum == 0).GroupBy(s => s.DrugID).Select(x => new MenstruumGroup
           {
               MenstruumDrugName = x.First().DrugName,
               MenstruumDrugID = x.First().DrugID,
               MenstruumDrugSpec = x.First().DrugSpec,
               MainDrugId = model.DrugId,//主药的id
               ScheduleId = model.ScheduleId,
               TotalCountQty = x.Count(),
               CurrentCountQty = 0
           }).OrderBy(t => t.MenstruumNameOrderBy).ToList();
            this.dgSolventList.ItemsSource = CurrentMenstruumGroup;
            if (CurrentMenstruumGroup != null)
            {
                this.lblTotal.Text = string.Format("总数:{0}", CurrentMenstruumGroup.Sum(t => t.TotalCountQty));
            }
            foreach (var item in CurrentMenstruumGroup)
            {
                List<DsPrescriptionDetail> tempDatas = lstPresc.Where(p => p.DrugID == item.MenstruumDrugID).ToList();
                List<DsPrescriptionDetail> lstDetail = new List<DsPrescriptionDetail>();
                foreach (var itemPresc in tempDatas)
                {
                    List<DsPrescriptionDetail> list = lstPresc.Where(p => p.PrescriptionID == itemPresc.PrescriptionID).ToList();
                    lstDetail.AddRange(list);
                }
                _currentGroupDsPrescriptionDetail.Add(item.MenstruumDrugID, lstDetail);
            }
            //显示
            InitGroupPrescriptionData();
        }
        /// <summary>
        /// 加载当前分组后的数据
        /// </summary>
        void InitGroupPrescriptionData()
        {
            if (_currentGroupDsPrescriptionDetail.Keys.Count >= 1)
            {
                string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 0);
                List<DsPrescriptionDetail> lstDetail = _currentGroupDsPrescriptionDetail[index];
                if (lstDetail.Count > 0)
                {
                    List<DsPrescriptionDetail> dsPrescriptionMenstruum = _currentGroupDsPrescriptionDetail[index].Where(p => p.IsMenstruum == 0).ToList();
                    DsPrescriptionDetail dsPrescriptionDrug = _currentGroupDsPrescriptionDetail[index].FirstOrDefault(p => p.IsMenstruum == 1);
                    DsPrescriptionDetail temp = lstDetail[0];
                    txtCurrentryi.Text = "溶液名称:" + dsPrescriptionMenstruum[0].DrugName;
                    txtCurrentsumqty.Text = "总贴标数:" + dsPrescriptionMenstruum.Count.ToString();
                    txtCurrentbatchyi.Text = "批次:" + dsPrescriptionMenstruum[0].ScheduleName;
                    string temp1 = dsPrescriptionMenstruum[0].BatchColor.Replace("System.Windows.Media.Color", "");
                    txtCurrentbatchyi.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(temp1));
                    txtCurrentendqty.Text = "0";// dsPrescriptionMenstruum[0].LabelCompleteQty.ToString();
                    txtCurrentdurgryi.Text = "药品名称:" + dsPrescriptionDrug.DrugName;
                }
            }
            if (_currentGroupDsPrescriptionDetail.Keys.Count >= 2)
            {
                string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 1);
                if (string.IsNullOrWhiteSpace(index)) { return; }
                List<DsPrescriptionDetail> dsPrescriptionMenstruum = _currentGroupDsPrescriptionDetail[index].Where(p => p.IsMenstruum == 0).ToList();
                DsPrescriptionDetail dsPrescriptionDrug = _currentGroupDsPrescriptionDetail[index].FirstOrDefault(p => p.IsMenstruum == 1);
                txtNextryi.Text = "溶液名称:" + dsPrescriptionMenstruum[0].DrugName;
                txtNextsumqty.Text = "总贴标数:" + dsPrescriptionMenstruum.Count.ToString();
                txtNextbatchyi.Text = "批次:" + dsPrescriptionMenstruum[0].ScheduleName;
                string temp = dsPrescriptionMenstruum[0].BatchColor.Replace("System.Windows.Media.Color", "");
                txtNextbatchyi.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(temp));
                txtNextendqty.Text = "已贴标数: " + dsPrescriptionMenstruum[0].LabelCompleteQty.ToString();
                txtNextdurgryi.Text = "药品名称:" + dsPrescriptionDrug.DrugName;
            }
            else
            {
                txtNextryi.Text = "溶液名称:无";
                txtNextsumqty.Text = "总贴标数:无";
                txtNextbatchyi.Text = "批次:无";
                txtNextendqty.Text = "已贴标数:无 ";
                txtNextdurgryi.Text = "药品名称:无";
            }
        }
        /// <summary>
        /// 批号选择
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbBatch_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox cbs = sender as CheckBox;
            DsBatchSetting temp = cbs.Tag as DsBatchSetting;
            if (cbs.IsChecked == true)
            {
                if (!_selectedBatchNo.Contains(temp.ScheduleName))
                {
                    _selectedBatchNo.Add(temp.ScheduleName);
                }
            }
            else if (cbs.IsChecked == false)
            {
                if (_selectedBatchNo.Contains(temp.ScheduleName))
                {
                    _selectedBatchNo.Remove(temp.ScheduleName);
                }
            }
        }
        /// <summary>
        /// 下拉框关闭时触发TEXT显示名称
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbBatchID_DropDownClosed(object sender, EventArgs e)
        {
            this._currentBatchNo = new string[_selectedBatchNo.Count];
            this.cbBatchID.Text = string.Empty;
            batchName = "";
            int i = 0;
            foreach (string item in _selectedBatchNo)
            {
                this.cbBatchID.Text += item + ",";
                batchName += "'" + item + "',";
                _currentBatchNo[i] = item;
                i++;
            }
            if (batchName.Length > 0)
                batchName = batchName.Remove(batchName.Length - 1);
            //return;
        }
        /// <summary>
        /// 病理分析
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbPharmacology_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox cbs = sender as CheckBox;
            MSysDictionary temp = cbs.Tag as MSysDictionary;
            if (cbs.IsChecked == true)
            {
                if (_currentSelectPharmacology.FirstOrDefault(p => p.DictionaryKey == temp.DictionaryKey) == null)
                {
                    _currentSelectPharmacology.Add(temp);
                }
            }
            else if (cbs.IsChecked == false)
            {
                MSysDictionary model = _currentSelectPharmacology.FirstOrDefault(p => p.DictionaryKey == temp.DictionaryKey);
                if (model != null)
                {
                    _currentSelectPharmacology.Remove(model);
                }
            }
        }
        /// <summary>
        /// 选择下拉框关闭时，对TEXT赋值
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbPharmacology_DropDownClosed(object sender, EventArgs e)
        {
            this.cbPharmacology.Text = string.Empty;
            this._currentPharmacology = new string[_currentSelectPharmacology.Count];
            int i = 0;
            foreach (MSysDictionary item in _currentSelectPharmacology)
            {
                this.cbPharmacology.Text += item.DictionaryValue + ",";
                _currentPharmacology[i] = item.DictionaryKey;
                i++;
            }
        }
        #endregion
        #region 自动贴标事件
        /// <summary>
        /// 自动贴标
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAutoLabeling_Click(object sender, RoutedEventArgs e)
        {
            if (string.Compare(this.btnAutoLabeling.Tag.ToString(), "1") == 0)
            {
                if (_currentGroupDsPrescriptionDetail.Keys.Count > 0)
                {
                    //默认取第一个字典数据
                    string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 0);
                    _dicCurrentKey = index;
                    List<DsPrescriptionDetail> lstPrescription = _currentGroupDsPrescriptionDetail[index];
                    List<DsPrescriptionDetail> tempLstPrescription = lstPrescription.Where(p => p.IsMenstruum == 0).ToList();
                    LabelQueueProc.Instance.CurrentDsPrescriptionDetailDatas = lstPrescription;
                    foreach (DsPrescriptionDetail item in tempLstPrescription)
                    {
                        //当前贴标溶媒批次
                        _currentScheduleID = item.ScheduleID;
                        LabelQueueProc.Instance.TaskProc(item);
                    }
                    this.btnAutoLabeling.Tag = "0";
                    this.btnAutoLabeling.Content = "停止贴标";
                    if (tempLstPrescription.Count > 0)
                    {
                        SendRMJMsg(tempLstPrescription[0]);
                    }
                    #region 现在的逻辑03（位置）=》02(高度)=》 01(启动)
                    DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.MenstruumDrugID == tempLstPrescription[0].DrugID);
                    //左标签位置，右标签位置 03（位置）
                    byte[] buffTime = FactoryCommand.SpecWidthCmd(setting);
                    SerialAgrMian.Instance.AddSendQueue(buffTime);
                    //贴标高度，贴标延时，感应延时02(高度)
                    byte[] buffHeght = FactoryCommand.SpecCmd(setting);
                    SerialAgrMian.Instance.AddSendQueue(buffHeght);
                    //01(启动) 
                    byte[] buff = FactoryCommand.StartCmd();
                    SerialAgrMian.Instance.AddSendQueue(buff);
                    #endregion
                    string temp = tempLstPrescription[0].BatchColor.Replace("System.Windows.Media.Color", "");
                    string indexNext = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 1);
                    if (!string.IsNullOrWhiteSpace(indexNext))
                    {
                        List<DsPrescriptionDetail> lstNextPrescription = _currentGroupDsPrescriptionDetail[indexNext];
                        List<DsPrescriptionDetail> tempNextPrescription = lstNextPrescription.Where(p => p.IsMenstruum == 0).ToList();
                        string tempNext = tempNextPrescription[0].BatchColor.Replace("System.Windows.Media.Color", "");
                        SendSmallDisplay(tempLstPrescription[0].DrugName, tempLstPrescription.Count.ToString(), tempLstPrescription[0].ScheduleName, (tempLstPrescription.Count - tempLstPrescription[0].LabelCompleteQty).ToString(), "false", tempNextPrescription[0].DrugName, tempNextPrescription.Count.ToString(), tempNextPrescription[0].ScheduleName, (tempNextPrescription.Count - tempNextPrescription[0].LabelCompleteQty).ToString(), tempLstPrescription[0].DrugName, tempNextPrescription[0].DrugName, temp, tempNext);
                    }
                    else
                    {
                        SendSmallDisplay(tempLstPrescription[0].DrugName, tempLstPrescription.Count.ToString(), tempLstPrescription[0].ScheduleName, (tempLstPrescription.Count - tempLstPrescription[0].LabelCompleteQty).ToString(), "false", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, temp, string.Empty);
                    }
                }
            }
            else
            {
                //如果队列不为空，则清空队列
                if (LabelQueueProc.Instance.QueueCount > 0)
                {
                    LabelQueueProc.Instance.ClearQueue();
                }
                string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 0);
                if (string.IsNullOrWhiteSpace(index))
                {
                    //MessageBox.Show("请选择需要贴标的溶媒");
                    byte[] buff1 = FactoryCommand.StopCmd();
                    SerialAgrMian.Instance.AddSendQueue(buff1);
                    this.btnAutoLabeling.Tag = "1";
                    this.btnAutoLabeling.Content = "自动贴标";
                    return;
                }
                List<DsPrescriptionDetail> lstPrescription = _currentGroupDsPrescriptionDetail[index];
                DsPrescriptionDetail tempStopPrescrption = lstPrescription.FirstOrDefault(p => p.IsMenstruum == 0);
                //DsPrescriptionDetail temp = CurrentUIDatas.FirstOrDefault(p => p.PrescriptionID == tempStopPrescrption.PrescriptionID);
                tempStopPrescrption.PrescriptionStatus = "0";
                App.Current.Dispatcher.BeginInvoke((Action)(() =>
                {
                    this.dgSolventList.Items.Refresh();
                }));
                byte[] buff = FactoryCommand.StopCmd();
                SerialAgrMian.Instance.AddSendQueue(buff);
                this.btnAutoLabeling.Tag = "1";
                this.btnAutoLabeling.Content = "自动贴标";
            }
        }
        #endregion
        #region 返回事件
        /// <summary>
        /// 贴标中
        /// </summary>
        /// <param name="sender"></param>
        private void OnBatchLabelingArgs(object sender)
        {
            try
            {
                DsPrescriptionDetail detail = sender as DsPrescriptionDetail;
                List<DsPrescriptionDetail> dictTemp = _currentGroupDsPrescriptionDetail[_dicCurrentKey];
                DsPrescriptionDetail temp = dictTemp.FirstOrDefault(p => p.DrugID == detail.DrugID && p.ScheduleID == detail.ScheduleID);
                if (temp == null) return;
                temp.LabelCompleteQty++;
                temp.PrescriptionStatus = "2";
                temp.FinishTime = System.DateTime.Now;//溶媒关联出信息
                //当前界面数据更新
                Dispatcher.BeginInvoke((Action)delegate
                {
                    MenstruumGroup tiemp = CurrentMenstruumGroup.FirstOrDefault(p => p.MenstruumDrugID == _dicCurrentKey);
                    tiemp.CurrentCountQty++;
                    this.dgSolventList.Items.Refresh();
                });
                if (_dsPrescriptionDetailBusiness.UpdateDsPrescription(detail))
                {
                    App.Current.Dispatcher.BeginInvoke((System.Action)(() =>
                    {
                        int completeNum = int.Parse(this.lblComplete.Text);
                        completeNum++;
                        this.lblComplete.Text = completeNum.ToString();
                        int Currentendqty = int.Parse(this.txtCurrentendqty.Text);
                        Currentendqty++;
                        this.txtCurrentendqty.Text = Currentendqty.ToString();
                        this.dgSolventList.Items.Refresh();
                    }));
                    //保存贴标记录
                    SaveLabelRecord(temp);
                    //开始回传
                    CallBackStatus(detail);
                }
                //小屏，更换
                string isChanage = "false";
                if (temp.Qty - temp.LabelCompleteQty == 0)
                {
                    isChanage = "true";
                }
                string temp1 = temp.BatchColor.Replace("System.Windows.Media.Color", "");
                string indexNext = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 1);
                if (!string.IsNullOrWhiteSpace(indexNext))
                {
                    List<DsPrescriptionDetail> lstNextPrescription = _currentGroupDsPrescriptionDetail[indexNext];
                    List<DsPrescriptionDetail> tempNextPrescription = lstNextPrescription.Where(p => p.IsMenstruum == 0).ToList();
                    string tempNext = tempNextPrescription[0].BatchColor.Replace("System.Windows.Media.Color", "");
                    SendSmallDisplay(temp.DrugName, dictTemp.Where(p => p.IsMenstruum == 0).ToList().Count().ToString(), temp.ScheduleName, (dictTemp.Where(p => p.IsMenstruum == 0).ToList().Count() - temp.LabelCompleteQty).ToString(), isChanage, tempNextPrescription[0].DrugName, tempNextPrescription.Count().ToString(), tempNextPrescription[0].ScheduleName, (tempNextPrescription.Count() - tempNextPrescription[0].LabelCompleteQty).ToString(), temp.DrugName, tempNextPrescription[0].DrugName, temp1, tempNext);
                }
                else
                {
                    SendSmallDisplay(temp.DrugName, dictTemp.Where(p => p.IsMenstruum == 0).ToList().Count().ToString(), temp.ScheduleName, (dictTemp.Where(p => p.IsMenstruum == 0).ToList().Count() - temp.LabelCompleteQty).ToString(), isChanage, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, temp1, string.Empty);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public delegate void delegate1();//定义委托
        /// <summary>
        /// 本溶媒完成事件
        /// </summary>
        /// <param name="sender"></param>
        private void OnBatchCompleteArgs(object sender)
        {
            try
            {
                DsPrescriptionDetail detail = sender as DsPrescriptionDetail;
                //更新数据库
                List<DsPrescriptionDetail> lstPrescription = _currentGroupDsPrescriptionDetail[_dicCurrentKey];
                //获取第一组溶媒信息Id
                string index = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 0);
                //移除第一组溶媒信息
                this._currentGroupDsPrescriptionDetail.Remove(index);
                //移除界面溶媒信息
                //获取当前第一组溶媒信息
                string indexNext = Extend.DictionaryKeyByIndex<string, List<DsPrescriptionDetail>>(_currentGroupDsPrescriptionDetail, 0);
                if (!string.IsNullOrWhiteSpace(indexNext))
                {
                    _dicCurrentKey = indexNext;
                    Dispatcher.BeginInvoke(DispatcherPriority.Normal, new delegate1(UpdateUI));
                    List<DsPrescriptionDetail> lstNextPrescription = _currentGroupDsPrescriptionDetail[_dicCurrentKey];
                    DsPrescriptionDetail nextPrescription = lstNextPrescription[0];
                    //  MainToolUtil.VoiceMessage("请 更 改 发 药 批 次" + nextPrescription.ScheduleName);
                    if (string.Compare(_currentScheduleID, nextPrescription.ScheduleID) != 0)
                    {
                        //打印小标签
                        PrintSamll(_currentScheduleID);
                        _currentScheduleID = nextPrescription.ScheduleID;
                    }
                    LabelQueueProc.Instance.CurrentDsPrescriptionDetailDatas = lstNextPrescription;
                    List<DsPrescriptionDetail> tempLstPrescription = lstNextPrescription.Where(p => p.IsMenstruum == 0).ToList();
                    foreach (DsPrescriptionDetail item in tempLstPrescription)
                    {
                        //当前贴标溶媒批次
                        _currentScheduleID = item.ScheduleID;
                        LabelQueueProc.Instance.TaskProc(item);
                    }
                    #region 换溶媒的逻辑03（位置）=》02(高度)=》 01(启动)
                    //此时需要变更宽度
                    DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.MenstruumDrugID == tempLstPrescription[0].DrugID);
                    //左标签位置，右标签位置03（位置）
                    byte[] buffTime = FactoryCommand.SpecWidthCmd(setting);
                    SerialAgrMian.Instance.AddSendQueue(buffTime);
                    //贴标高度，贴标延时，感应延时02(高度)
                    byte[] buffHeght = FactoryCommand.SpecCmd(setting);
                    SerialAgrMian.Instance.AddSendQueue(buffHeght);
                    //01(启动) 
                    byte[] buff = FactoryCommand.StartCmd();
                    SerialAgrMian.Instance.AddSendQueue(buff);
                    #endregion
                }
                else
                {
                    this.Dispatcher.BeginInvoke((Action)delegate
                    {
                        this.btnAutoLabeling.Tag = "1";
                        this.btnAutoLabeling.Tag = "1";
                        this.btnAutoLabeling.Content = "自动贴标";
                        //获取到溶媒分组信息
                        MenstruumGroup menstrnGroup = CurrentMenstruumGroup.FirstOrDefault(p => p.MenstruumDrugID == detail.DrugID);
                        //通过主药Id去删除对象
                        CurrentMainDrugs.Remove(CurrentMainDrugs.FirstOrDefault(p => p.DrugId == menstrnGroup.MainDrugId));
                        //删除界面数据
                        IDrawerControl btn = SysMemory.Instance.MenoryMainDrugs[menstrnGroup.MainDrugId + "-" + menstrnGroup.ScheduleId];
                        this.listWrapPanel.Items.Remove(btn);
                        this.listWrapPanel.Items.Refresh();
                        //列表清空
                        CurrentMenstruumGroup.Clear();
                        this.dgSolventList.Items.Refresh();
                    });
                    //Log4netManager.WriteInfo("发送针剂消息");
                    // SendZJKBMsg(_currentPrescriptionDetail.Where(p => p.DrugID == detail.DrugID && p.ScheduleID == detail.ScheduleID).ToList());
                    //停止进程
                    PrintSamll(_currentScheduleID);
                    //等待贴标完成后，溶媒出来
                    MainToolUtil.VoiceMessage("当前主药贴标完成， 请 确 认 ！");
                    Thread.Sleep(ConfigUtil.Instance.StopTime);
                    //完成贴标
                    byte[] buff = FactoryCommand.StopCmd();
                    SerialAgrMian.Instance.AddSendQueue(buff);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
        #region 更新界面
        private void UpdateUI()
        {
            InitGroupPrescriptionData();
        }
        #endregion
        #region 保存贴标记录
        /// <summary>
        /// 保存贴标记录
        /// </summary>
        /// <param name="detail"></param>
        private void SaveLabelRecord(DsPrescriptionDetail detail)
        {
            DsRecord record = new DsRecord();
            record.RecordID = Guid.NewGuid().ToString("N");
            record.OpUserID = OwnerUser.Instance.CurrentLoginUser.UserID;
            record.LabelID = detail.PrescriptionID;
            record.LabelState = detail.PrescriptionStatus;
            record.CreateTime =  DateTime.Now;
            record.DrugID = detail.DrugID;
            record.PrescriptionID = detail.PrescriptionID;
            record.BatchName = detail.ScheduleName;
            _dsRecordBusiness.AddRecord(record);
            ServerLog.Instance.MainLog.Info(string.Format("保存贴标记录：{0}；结果：{1}", detail.PrescriptionID, detail.PrescriptionStatus));
        }
        #endregion
        #region 发送消息给针剂
        /// <summary>
        /// 发送针剂取药信息
        /// </summary>
        /// <param name="detailDatas"></param>
        private void SendZJKBMsg(List<DsPrescriptionDetail> detailDatas)
        {
            try
            {
                #region 针剂头
                TCPSendZJCommand command = new TCPSendZJCommand();
                command.MessageType = "2";
                command.IsCrowd = true;
                command.SendTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                command.SendToMachineType = "9";
                command.SendToIP = "127.0.0.1";
                #endregion
                #region 空包头
                TCPSendZJCommand commandKb = new TCPSendZJCommand();
                commandKb.MessageType = "2";
                commandKb.IsCrowd = true;
                commandKb.SendTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                //发送给空包打印机
                commandKb.SendToMachineType = "15";
                commandKb.SendToIP = "127.0.0.1";
                #endregion
                //获得所有处方的ID
                string[] list = new string[detailDatas.Count];
                for (int i = 0; i < detailDatas.Count; i++)
                {
                    list[i] = detailDatas[i].PrescriptionID;
                }
                #region 得到所有数量
                List<DsPrescriptionDetail> czDrugInfos = new List<DsPrescriptionDetail>();
                foreach (string prescriptionId in list)
                {
                    //得到所有处方的非溶媒子信息
                    List<DsPrescriptionDetail> presDatas = this._currentPrescriptionDetail.Where(p => p.PrescriptionID == prescriptionId && p.IsMenstruum != 0).ToList();
                    czDrugInfos.AddRange(presDatas);
                }
                #endregion
                //去掉只发送主药 p.DrugID == _currentSelectMainDrug;
                List<DsPrescriptionDetail> lstTemp = czDrugInfos.Where(p => p.PrescriptionID.In<string>(list)).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(ss => new DsPrescriptionDetail
                {
                    Qty = ss.Sum(z => Util.TryInt(z.Quality)),
                    PrescriptionStatus = ss.First().PrescriptionStatus,
                    DrugName = ss.First().DrugName,
                    DrugID = ss.First().DrugID,
                    DrugSpec = ss.First().DrugSpec,
                    IsMenstruum = ss.First().IsMenstruum,
                    ScheduleName = ss.First().ScheduleName,
                    ScheduleID = ss.First().ScheduleID,
                    Diagnostic = ss.First().Diagnostic
                }).ToList();
                foreach (DsPrescriptionDetail item in lstTemp)
                {
                    if (item.IsMenstruum != 0)
                    {
                        #region 针剂内容
                        Data d = new Data();
                        d.DrugId = item.DrugID;
                        //d.Qty = item.UseQty;
                        d.ScheduleId = item.ScheduleName;
                        d.DrugName = item.DrugName;
                        if (!string.IsNullOrWhiteSpace(item.DrugAttribute))
                        {
                            d.DrugAttribute = item.DrugAttribute;
                        }
                        else
                        {
                            d.DrugAttribute = "0";
                        }
                        d.SendMachineType = "TBJ";
                        d.PrintNum = _currentPrintSerial;
                        command.Datas.Add(d);
                        #endregion
                        #region 空包内容
                        if (item.IsMenstruum == 1)
                        {
                            Data kb = new Data();
                            kb.DrugId = item.DrugID;
                            kb.ScheduleName = item.ScheduleName;
                            kb.ScheduleId = item.ScheduleID;
                            kb.DrugName = item.DrugName;
                            kb.SendMachineType = "TBJ";
                            kb.MachineChildType = "KB";
                            kb.StartTime = startTime;
                            kb.FinishTime = endTime;
                            commandKb.Datas.Add(kb);
                        }
                        #endregion
                    }
                }
                #region 发送针剂内容
                string msg = JSON.ToJSON(command);
                TCPClientManage.Instance.SendMsg(msg);
                #endregion
                #region 发送给空包内容
                string msgKb = JSON.ToJSON(commandKb);
                TCPClientManage.Instance.SendMsg(msgKb);
                #endregion
                czDrugInfos = new List<DsPrescriptionDetail>();
                //打印
                StartSmallPrint(lstTemp);
                //保存本序号
                int printSerial = int.Parse(_currentPrintSerial);
                printSerial++;
                _currentPrintSerial = printSerial.ToString();
                _dsPrintSerial.PrintNum = printSerial.ToString();
                _dsPrintSerialNumBusiness.UpdatePrintSerialNum(_dsPrintSerial);
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error("发送针剂失败："+new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                //throw;
            }
        }
        #endregion
        #region 发送消息给溶媒架
        /// <summary>
        /// 发送溶媒架信息
        /// </summary>
        /// <param name="detailData"></param>
        private void SendRMJMsg(DsPrescriptionDetail detailData)
        {
            if (detailData == null) return;
            TCPSendZJCommand command = new TCPSendZJCommand();
            command.MessageType = "2";
            command.IsCrowd = true;
            command.SendTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            command.SendToMachineType = "4";
            command.SendToIP = OwnerUser.Instance.CurrentMachine.NetworkIP;
            Data d = new Data();
            d.DrugId = detailData.DrugID;
            // d.Qty = detailData.UseQty;
            d.MachineChildType = "RM";
            d.ScheduleId = detailData.ScheduleID;
            command.Datas.Add(d);
            string msg = JSON.ToJSON(command);
            TCPClientManage.Instance.SendMsg(msg);
            //TCPSendManagerProc.Instance.TaskProc(msg);
        }
        #endregion
        #region 小打印机打印
        /// <summary>
        /// 小打印机
        /// </summary>
        /// <param name="currentScheduleID"></param>
        private void PrintSamll(string currentScheduleID)
        {
            List<DsPrescriptionDetail> tempList = _currentPrescriptionDetail.Where(p => p.ScheduleID == currentScheduleID).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(ss => new DsPrescriptionDetail
            {
                Qty = ss.Sum(z => Util.TryInt(z.Quality)),
                PrescriptionStatus = ss.First().PrescriptionStatus,
                DrugName = ss.First().DrugName,
                DrugID = ss.First().DrugID,
                DrugSpec = ss.First().DrugSpec,
                IsMenstruum = ss.First().IsMenstruum,
                ScheduleName = ss.First().ScheduleName,
                ScheduleID = ss.First().ScheduleID,
                Diagnostic = ss.First().Diagnostic
            }).ToList();
            //保存本序号
            int printSerial = int.Parse(_currentPrintSerial);
            printSerial++;
            _currentPrintSerial = printSerial.ToString();
            _dsPrintSerial.PrintNum = printSerial.ToString();
            _dsPrintSerialNumBusiness.UpdatePrintSerialNum(_dsPrintSerial);
            //打印小标签
            // StartSmallPrint(tempList);
        }
        /// <summary>
        /// 小打印机打印条码
        /// </summary>
        /// <param name="labelInfoDatas"></param>
        private void StartSmallPrint(List<DsPrescriptionDetail> labelInfoDatas)
        {
            try
            {
                SmallPrint.Instance.Close();
                //打印机串口打开
                SmallPrint.Instance.Open();
                //设置对其方式
                SmallPrint.Instance.SetAlignment(Alignment.CENTER_ALIGN);
                //设置字体
                SmallPrint.Instance.SetAlignment(Alignment.LEFT_ALIGN);
                //设置字体
                // SmallPrint.Instance.PrintString("--------------------------------");
                foreach (DsPrescriptionDetail item in labelInfoDatas)
                {
                    SmallPrint.Instance.SetFontSize(0, 0);
                    SmallPrint.Instance.PrintString("********************************");
                    SmallPrint.Instance.SetFontSize(1, 0);
                    SmallPrint.Instance.PrintString("序列号：" + _currentPrintSerial);
                    SmallPrint.Instance.SetFontSize(0, 0);
                    SmallPrint.Instance.PrintString("批次：" + item.ScheduleName);
                    SmallPrint.Instance.PrintString("名称：" + item.DrugName);
                    SmallPrint.Instance.PrintString("规格：" + item.DrugSpec);
                    SmallPrint.Instance.PrintString("数量：" + item.UseQty.ToString());
                    SmallPrint.Instance.PrintString("********************************");
                }
                ////切纸,半切纸
                SmallPrint.Instance.CutPaper(0);
                ////让纸往前面推一段时间，将上一张纸推出来；
                //设置自动返回
                SmallPrint.Instance.SetAutoReturnState();
                //回调结果没来之前我就等待
                int n = 0;
                //等待回调
                while (!SmallPrint.Instance.IsCallBackComple)
                {
                    Thread.Sleep(100);
                    n++;
                    //3s还没有完成，那就应该跳出来了；不然要卡界面了;用户体验不好
                    if (n > 20)
                    {
                        break;
                    }
                }
                //这是把回调状态重置为false
                SmallPrint.Instance.IsCallBackComple = false;
                //如果这时候有状态（），那么就将状态打印出来；缺纸
                if (!string.IsNullOrEmpty(SmallPrint.Instance.receivStatus))
                {
                    MessageBox.Show(SmallPrint.Instance.receivStatus);
                    //缺纸状态重置为空；
                    SmallPrint.Instance.receivStatus = "";
                    //为空，就不再继续往下执行
                    return;
                }
                //关闭打印机串口
                SmallPrint.Instance.Close();
            }
            catch (Exception ex)
            {
                //OwnerLog.Instance.MainLog.Info(ex.Message + ex.StackTrace);
            }
        }
        #endregion
        #region 小屏幕显示更新--还有BUG未修复
        /// <summary>
        /// 修改小屏的参数数据信息
        /// </summary>
        private void SendSmallDisplay(string currentName, string currentCount, string currentBatch, string currentWaitCount,
            string isChange, string nextName, string nextCount, string nextBatch, string nextWaitCount, string currentDrugName, string nextDrugName, string currentColor, string nextColor)
        {
            currentDrugName = mainDrugName;
            nextDrugName = mainDrugName;
            byte[] buffName = ConvertUtil.StrToGB(string.Format("t0.txt=\"{0}\"", "溶媒：" + currentName));
            SmallDisPlaySerialPortService.Instance.SendContent(buffName);
            byte[] buffCount = ConvertUtil.StrToGB(string.Format("t1.txt=\"{0}\"", "总贴标数：" + currentCount));
            SmallDisPlaySerialPortService.Instance.SendContent(buffCount);
            byte[] buffWaitCount = ConvertUtil.StrToGB(string.Format("t2.txt=\"{0}\"", "待贴标数：" + currentWaitCount));
            SmallDisPlaySerialPortService.Instance.SendContent(buffWaitCount);
            byte[] buffBatch = ConvertUtil.StrToGB(string.Format("t3.txt=\"{0}\"", "批次名称：" + currentBatch));
            SmallDisPlaySerialPortService.Instance.SendContent(buffBatch);
            byte[] buffDrugName = ConvertUtil.StrToGB(string.Format("t4.txt=\"{0}\"", "药品名称：" + currentDrugName));
            SmallDisPlaySerialPortService.Instance.SendContent(buffDrugName);
            byte[] buffIsChange = ConvertUtil.StrToGB(string.Format("t5.txt=\"{0}\"", "是否换筐：" + isChange));
            SmallDisPlaySerialPortService.Instance.SendContent(buffIsChange);
            byte[] buffNextName = ConvertUtil.StrToGB(string.Format("t6.txt=\"{0}\"", "下一溶媒：" + nextName));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextName);
            byte[] buffNextCount = ConvertUtil.StrToGB(string.Format("t7.txt=\"{0}\"", "总贴标数：" + nextCount));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextCount);
            byte[] buffNextWaitCount = ConvertUtil.StrToGB(string.Format("t8.txt=\"{0}\"", "待贴标数：" + nextCount));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextWaitCount);
            byte[] buffNextBatch = ConvertUtil.StrToGB(string.Format("t9.txt=\"{0}\"", "批次名称：" + nextBatch));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextBatch);
            byte[] buffNextDrugName = ConvertUtil.StrToGB(string.Format("t10.txt=\"{0}\"", "药品名称：" + nextDrugName));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextDrugName);
            byte[] buffCurrColor = ConvertUtil.StrToGB(string.Format("t0.pco={0}", currentColor));
            SmallDisPlaySerialPortService.Instance.SendContent(buffCurrColor);
            byte[] buffNextColor = ConvertUtil.StrToGB(string.Format("t6.pco={0}", nextColor));
            SmallDisPlaySerialPortService.Instance.SendContent(buffNextColor);
        }
        #endregion
        #region 回传状态给Pivas
        void CallBackStatus(DsPrescriptionDetail pre)
        {
            string pUserId = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
            string pPreId = pre.Extended1;
            int errorno = 0;
            string erromsg = "";
            CheckPreCALL(pPreId, pUserId, 5, out errorno, out erromsg);
        }
        public void CheckPreCALL(string aPreId, string bUserId, int cPreStatus, out int errno, out string errmsg)
        {
            string sqlstatem = string.Format("CALL interface.p_hc_prescription('{0}','{1}',5)", aPreId, bUserId);
            using (OracleConnection conn = new OracleConnection(ConfigUtil.Instance.OracleConnectionString))
            {
                try
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand(sqlstatem, conn);
                    int rows = cmd.ExecuteNonQuery();
                    errno = 1;
                    errmsg = "OK";
                }
                catch (Exception ex)
                {
                    errno = 3;
                    errmsg = ex.Message;
                    ServerLog.Instance.MainLog.Error("贴标机回传失败;失败原因：" + ex.Message + ex.StackTrace);
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        #endregion
    }
}
