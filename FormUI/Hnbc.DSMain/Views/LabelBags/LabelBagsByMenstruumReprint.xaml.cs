using Hnbc.Access.BusinessServer;
using Hnbc.Access.BusinessServer.DS;
using Hnbc.DSMain.Common;
using Hnbc.DSMain.ViewsHandle;
using Hnbc.Models;
using Hnbc.Models.DS;
using Hnbc.Protocol.SerialCode;
using Hnbc.Protocol.SerialCode.DS;
using Hnbc.Tools.Analy;
using Hnbc.Tools.FastJson;
using Hnbc.Tools.Logs;
using System;
using System.Collections;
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
    /// LabelBagsByMenstruum.xaml 的交互逻辑
    /// </summary>
    public partial class LabelBagsByMenstruumReprint : UserControl, IPlugin
    {
        #region 定义变量
        /// <summary>
        /// 数据库业务层
        /// </summary>
        private DsPrescriptionDetailBusiness _dsPrescriptionDetailBusiness = new DsPrescriptionDetailBusiness();
        private MSysDictionaryBusiness _msysDictionaryBusiness = new MSysDictionaryBusiness();
        private DsBatchSettingBusiness dsBatchSettingBusiness = new DsBatchSettingBusiness();
        private DsRecordBusiness _dsRecordBusiness = new DsRecordBusiness();
        private DsPrintSerialNumBusiness _dsPrintSerialNumBusiness = new DsPrintSerialNumBusiness();
        /// <summary>
        /// 当前选择的主药ID
        /// </summary>
        public LabelBagsByMenstruumReprint()
        {
            InitializeComponent();
            this.Width = SystemParameters.PrimaryScreenWidth;
            this.Height = SystemParameters.PrimaryScreenHeight - 120;
            this.txtSDate.Value = TimeUtil.GetDateBegin(System.DateTime.Now);
            this.txtEDate.Value = TimeUtil.GetDateEnd(System.DateTime.Now);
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
            if (_dsPrintSerial.RefreshTime.Day == DateTime.Now.Day)
            {
                _currentPrintSerial = _dsPrintSerial.PrintNum;
            }
            else
            {
                _dsPrintSerial.RefreshTime = DateTime.Now;
                _dsPrintSerial.PrintNum = ConfigUtil.Instance.PrintSerial;
                _currentPrintSerial = _dsPrintSerial.PrintNum;
                _dsPrintSerialNumBusiness.UpdatePrintSerialNum(_dsPrintSerial);
            }
            LabelQueueProc.Instance.OnBatchCompleteArgs = OnBatchCompleteArgs;
            LabelQueueProc.Instance.OnBatchLabelingArgs = OnBatchLabelingArgs;
            //语音提示事件
            //LabelQueueProc.Instance.OnOrgCateGoryChange = OnOrgCateGoryChange;
            //换主药，进行提示
            LabelQueueProc.Instance.OnMainDrugChange = OnMainDrugChange;

            SysMemory.Instance.PrintOrRepint = 1;
        }
        #endregion
        #region <<Properties>>
        /// <summary>
        /// 当前已选择药理分类
        /// </summary>
        private string[] _currentPharmacology;
        private List<MSysDictionary> _currentSelectPharmacology = new List<MSysDictionary>();
        /// <summary>
        /// 当前批次选择
        /// </summary>
        private string[] _currentBatchNo;
        private List<string> _selectedBatchNo = new List<string>();
        /// <summary>
        /// 当前疗区分组选择
        /// </summary>
        private string[] _currentOrgCateGory;
        private List<string> _selectedOrgCateGory = new List<string>();
        /// <summary>
        /// 当前处方详情信息
        /// </summary>
        private List<DsPrescriptionDetail> _currentPrescriptionDetail = new List<DsPrescriptionDetail>();
        //当前汇总主药溶媒信息
        private List<MenstruumGroup> CurrentMenstruumGroup = null;
        //总数
        private int CurrentMenstruumCount = 0;
        //主药数量list
        List<MainDrugGroupCount> mainDrugCountList = new List<MainDrugGroupCount>();
        /// <summary>
        /// 当前分组完成数据
        /// </summary>
        private Dictionary<MenstruumGroup, List<DsPrescriptionDetail>> _currentGroupDsPrescriptionDetail = new Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>();
        string scheduleName = "";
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
        public string categoryName = string.Empty;
        public void Initialize()
        {
            double WidthCoefficient = 0.5;
            gridLeft.Width = new GridLength(SystemParameters.WorkArea.Width * WidthCoefficient);
            //药理分类字典信息
            List<MSysDictionary> temp = _msysDictionaryBusiness.GetMSysDictionaryDatas("YLFL");
            this.cbPharmacology.ItemsSource = temp;
            this.cbBatchID.ItemsSource = SysMemory.Instance.ListDsBatchSetting;
            List<MSysOrganization> OrgCateGoryList = dsBatchSettingBusiness.GetOrgCateGoryDatas();
            this.cbOrgCateGory.ItemsSource = OrgCateGoryList;
            LabelQueueProc.Instance.OnBatchCompleteArgs = OnBatchCompleteArgs;
            LabelQueueProc.Instance.OnBatchLabelingArgs = OnBatchLabelingArgs;
            //语音提示事件
            //LabelQueueProc.Instance.OnOrgCateGoryChange = OnOrgCateGoryChange;
            //换主药，进行提示
            LabelQueueProc.Instance.OnMainDrugChange = OnMainDrugChange;
            this._currentBatchNo = new string[SysMemory.Instance.ListDsBatchSetting.Count];
            this._currentPharmacology = new string[temp.Count];
            this._currentOrgCateGory = new string[OrgCateGoryList.Count];
            //药理分类
            for (int i = 0; i < temp.Count; i++)
            {
                this._currentSelectPharmacology.Add(temp[i]);
                this.cbPharmacology.Text += temp[i].DictionaryValue + ",";
                this._currentPharmacology[i] = temp[i].DictionaryKey;
            }
            InitializeTimer();
        }
        #endregion
        #region 初始化定时器
        void InitializeTimer()
        {
            DispatcherTimer stopBeltTimer = new DispatcherTimer();
            stopBeltTimer.Interval = new TimeSpan(0, 0, 5);//每隔5s检测一下
            stopBeltTimer.Tick += StopBelt;
            stopBeltTimer.Start();
        }
        void StopBelt(object sender, EventArgs e)
        {
            //未进行任何时间赋值时，ReceiveInfoTime.Year的值是1；
            if (SysMemory.Instance.ReceiveInfoTime.Year != 1)
            {
                TimeSpan span = DateTime.Now - SysMemory.Instance.ReceiveInfoTime;
                //如果时间大于 15s，就将传送带给停掉；避免串口接收处的停止
                if (span.TotalSeconds > 30)//不停
                {
                    this.Dispatcher.BeginInvoke((Action)delegate
                    {
                        this.btnAutoLabeling.Tag = "1";
                        this.btnAutoLabeling.Content = "自动贴标";
                    });
                    if (LabelQueueProc.Instance.QueueCount > 0)
                    {
                        LabelQueueProc.Instance.ClearQueue();
                    }
                    //等待下压一下出来
                    Thread.Sleep(ConfigUtil.Instance.StopTime);
                    byte[] buff = FactoryCommand.StopCmd();
                    SerialAgrMian.Instance.AddSendQueue(buff);
                    //重新赋初始值
                    SysMemory.Instance.ReceiveInfoTime = default(DateTime);
                }
            }
        }
        #endregion
        #region  查询溶媒
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(this.txtSDate.Text))
                startTime = ((DateTime)txtSDate.Value).ToString("yyyy-MM-dd HH:mm:ss");
            else
                startTime = TimeUtil.GetTodayBegin().ToString("yyyy-MM-dd HH:mm:ss");
            //没选时间，默认当天时间
            if (!string.IsNullOrWhiteSpace(this.txtEDate.Text))
                endTime = ((DateTime)txtEDate.Value).ToString("yyyy-MM-dd HH:mm:ss");
            else
                endTime = TimeUtil.GetTodayEnd().ToString("yyyy-MM-dd HH:mm:ss");
            if (_selectedBatchNo.Count == 0)
            {
                MessageBox.Show("请选择批次再进行查询！");
                return;
            }
            if (_selectedOrgCateGory.Count == 0)
            {
                MessageBox.Show("请选择分组再进行查询！");
                return;
            }
            ServerLog.Instance.MainLog.Info(string.Format("补贴标查询：时间：{0}，批次：{1}，科室：{2}；", startTime + "至" + endTime, batchName, categoryName));

            _currentPrescriptionDetail = _dsPrescriptionDetailBusiness.DsPrescriptionDetailDatas(startTime, endTime, "0", batchName, OwnerUser.Instance.CurrentMachine.MachineID, categoryName, "1");
            //_currentPrescriptionDetail = _currentPrescriptionDetail.Where(p => p.Pharmacology.In<string>(_currentPharmacology)).ToList();
            //_currentPrescriptionDetail = _currentPrescriptionDetail.Where(p => p.OrgCateGory.In<string>(_currentOrgCateGory)).ToList();
            //找到所有溶媒信息
            CurrentMenstruumGroup = _currentPrescriptionDetail.Where(p => p.IsMenstruum == 0).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(x => new MenstruumGroup
            {
                MenstruumDrugName = x.First().DrugName,
                MenstruumDrugId = x.First().DrugID,
                MenstruumDrugSpec = x.First().DrugSpec,
                TotalCountQty = x.Count(),
                BatchColor = x.First().BatchColor,
                ScheduleName = x.First().ScheduleName,
                ScheduleId = x.First().ScheduleID,
                MenstruumNameOrderBy = Util.TryInt(x.First().BatchSortNum),
                CurrentCountQty = 0//搜索以后，重新访问数据库，所有已经完成数量重置为
            }).OrderBy(t => t.ScheduleId).ThenBy(t => t.MenstruumDrugName).ToList();//先按照批次，再按照順序排序
            //if (CurrentMenstruumGroup != null)
            //    this.lblTotal.Text = string.Format("处方总数:{0}", CurrentMenstruumGroup.Sum(t => t.TotalCountQty));
            if (CurrentMenstruumGroup != null)
            {
                CurrentMenstruumCount = CurrentMenstruumGroup.Sum(t => t.TotalCountQty);
                this.lblTotal.Text = string.Format("处方总数:{0}", CurrentMenstruumCount);
                //SysMemory.Instance.AllNum = CurrentMenstruumCount;
            }
            //每次查询都从0开始
            //SysMemory.Instance.RePrintNum = 0;
            InitIndex();
            SelectFirstIndex(0);
        }
        //初始化界面内存中溶媒对应索引
        void InitIndex()
        {
            listWrapPanel.Items.Clear();
            SysMemory.Instance.MenoryMenstruum.Clear();
            //每个溶媒的排序索引
            int index = 0;
            foreach (var item in CurrentMenstruumGroup)
            {
                Drawer_dcyh btn = new Drawer_dcyh();
                item.Index = index.ToString();
                btn.SetData(item);
                btn.Width = gridLeft.Width.Value - 60;
                btn.OnClickMenstruumDrawerEventArgs += OnClickMenstruumDrawerEventArgs;
                listWrapPanel.Items.Add(btn);
                SysMemory.Instance.MenoryMenstruum.Add(item.Index, btn);
                index++;
            }
        }
        //默认选择第一个溶媒
        public void SelectFirstIndex(int selectIndex)
        {
            if (CurrentMenstruumGroup.Count > 0)
            {
                //溶媒版本点击事件(选择第一个溶媒)         
                MenstruumGroup currentdata = CurrentMenstruumGroup[selectIndex];
                //点击的item
                string thisKey = currentdata.Index;
                //清楚
                foreach (Drawer_dcyh dcyh in SysMemory.Instance.MenoryMenstruum.Values)
                {
                    //遍历所有的溶媒数据
                    string Key = dcyh.menstruumGroup.Index;
                    if (Key != thisKey)
                    {
                        //将颜色重置为原来的颜色
                        dcyh.ClearColor();
                    }
                    else
                    {
                        dcyh.PaintColor();
                    }
                }
                SysMemory.Instance.ClickIndex = thisKey;
                //默认选择第一个
                OnClickMenstruumDrawerEventArgs(currentdata);
            }
            else//选择的全部批次都已经贴完以后
            {
                #region 右上文本进行赋值
                txtCurrentryi.Text = "当前搜索溶媒贴完啦~~";
                txtCurrentsumqty.Content = 0;
                txtCurrentendqty.Content = 0;
                txtCurrentbatchyi.Text = "批次:空";
                txtCurrentendqty.Content = 0;
                #endregion
                #region 坐下文本进行赋值
                this.lblBatch.Text = "批次:空";
                this.lblComplete.Text = "0";
                this.lblDrugSPEC.Text = "规格: ";
                this.lblTotal.Text = "总数:0";
                #endregion
                //贴完以后
                mainDrugCountList = new List<MainDrugGroupCount>();
                this.dgMainDrugList.ItemsSource = mainDrugCountList;
            }
        }
        #endregion
        #region 点击单个溶媒事件
        public void OnClickMenstruumDrawerEventArgs(MenstruumGroup model)
        {
            //清空队列
            _currentGroupDsPrescriptionDetail.Clear();
            //根据溶媒找出所有的处方子信息//去掉条件 && p.PrescriptionStatus == "0"
            List<string> listPre = this._currentPrescriptionDetail.Where(p => p.DrugID == model.MenstruumDrugId && p.IsMenstruum == 0 && p.ScheduleID == model.ScheduleID).ToList().Select(t => t.PrescriptionID).ToList();
            //查询所有处方,将已经贴过的处方过滤掉(p.PrescriptionStatus == "0")
            //找到所有的溶媒
            List<DsPrescriptionDetail> MenstruumPre = this._currentPrescriptionDetail.Where(p => p.DrugID == model.MenstruumDrugId && p.IsMenstruum == 0 && p.ScheduleID == model.ScheduleID && p.PrescriptionStatus == "0").ToList();
            List<DsPrescriptionDetail> lstPresc = this._currentPrescriptionDetail.Where(q => q.PrescriptionID.In<string>(MenstruumPre.Select(t => t.PrescriptionID).ToArray())).ToList();

            //SysMemory.Instance.MenstruumGroupMemory = model;

            //显示内容
            ShowLeftDownInfo(model);
            _currentGroupDsPrescriptionDetail.Add(model, lstPresc);
            //显示
            InitGroupPrescriptionData();
            //加载右下的数据
            GetMainDrugList(ref  lstPresc);
            //显示小屏信息
            SmallScreenShow();
        }
        //显示左下侧内容
        void ShowLeftDownInfo(MenstruumGroup model)
        {
            this.lblBatch.Text = string.Format("批号：{0}", model.ScheduleName);
            this.lblBatch.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(model.BatchColor.Replace("System.Windows.Media.Color", "")));
            //已经完成的数量
            this.lblComplete.Text = model.CurrentCountQty.ToString();
            this.lblDrugSPEC.Text = string.Format("规格:{0}", model.MenstruumDrugSPEC);
            if (CurrentMenstruumGroup != null)
            {
                this.lblTotal.Text = string.Format("总数:{0}", model.TotalCountQty);
            }
        }
        //右侧内容动态变化
        void InitGroupPrescriptionData()
        {
            //当前溶媒信息
            MenstruumGroup nowMenstruumInfo = _currentGroupDsPrescriptionDetail.Keys.First();
            txtCurrentryi.Text = string.Format("{0} {1}", nowMenstruumInfo.MenstruumDrugName, nowMenstruumInfo.MenstruumDrugSPEC);
            txtCurrentsumqty.Content = nowMenstruumInfo.TotalCountQty;
            txtCurrentendqty.Content = nowMenstruumInfo.CurrentCountQty;
            txtCurrentbatchyi.Text = "批次:" + nowMenstruumInfo.ScheduleName;
            string temp1 = nowMenstruumInfo.BatchColor.Replace("System.Windows.Media.Color", "");
            txtCurrentbatchyi.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(temp1));
            txtCurrentendqty.Content = nowMenstruumInfo.CurrentCountQty;
            //下一个溶媒信息
            string nextMenstrumInfoIndex = (Util.TryInt(nowMenstruumInfo.Index) + 1).ToString();
            MenstruumGroup nextMenstruumInfo = CurrentMenstruumGroup.FirstOrDefault(p => p.Index == nextMenstrumInfoIndex);
            //如果队列不为空，则清空队列；不停传送带，但是需要重新点击自动贴标，保证对列的完备性
            if (LabelQueueProc.Instance.QueueCount > 0)
            {
                LabelQueueProc.Instance.ClearQueue();
            }
            this.btnAutoLabeling.Tag = "1";
            this.btnAutoLabeling.Content = "自动贴标";
        }
        void GetMainDrugList(ref  List<DsPrescriptionDetail> lstPrescription)
        {
            //将已经贴过标签的给过滤掉（不算在即将要贴的里面）
            List<string> listPreId = lstPrescription.Where(p => p.PrescriptionStatus == "0").Where(p => p.IsMenstruum == 0).Select(p => p.PrescriptionID).Distinct().ToList();
            foreach (string preId in listPreId)
            {
                string mainDrugName = "";
                string drugSpec = "";
                string orgnizationName = "";
                //主药名称
                if (lstPrescription.Where(p => p.IsMenstruum == 1).Where(p => p.PrescriptionID == preId).Count() > 0)
                {

                    mainDrugName = lstPrescription.Where(p => p.IsMenstruum == 1).Where(p => p.PrescriptionID == preId).FirstOrDefault().DrugName;
                    drugSpec = lstPrescription.Where(p => p.IsMenstruum == 1).Where(p => p.PrescriptionID == preId).FirstOrDefault().DrugSPEC;
                    orgnizationName = lstPrescription.Where(p => p.IsMenstruum == 1).Where(p => p.PrescriptionID == preId).FirstOrDefault().OrganizationName;
                }
                //主药进行赋值
                lstPrescription.Where(p => p.PrescriptionID == preId).ForEach(t => t.MainDrugName = mainDrugName + drugSpec);
            }
            //阳江要按照科室出来，后面维护注意了,是group by OrganizationName
            mainDrugCountList = lstPrescription.Where(p => p.IsMenstruum == 1).GroupBy(s => s.MainDrugName).Select(x => new MainDrugGroupCount
            {
                OrganizationName = x.First().OrganizationName,
                MainDrugName = x.First().MainDrugName,
                MenstruumCount = x.Count(),//对应溶媒总数量
                MainDrugCount = x.Sum(z => Util.TryDouble(z.Quantity)),//主药总数量
                MainDrugOrderNum = x.First().DrugOrderNum,//主药排序
                HasPrintNum = 0,//默認賦值為0，用於打印
                DoctorRemark = x.First().DoctorRemark,
            }).OrderBy(t => t.DoctorRemark).ThenByDescending(t => t.MainDrugName).ToList();//此处排序是用于显示
            //.OrderBy(t => t.MainDrugOrderNum).ThenBy(t => t.MainDrugName).ToList();
            this.dgMainDrugList.ItemsSource = mainDrugCountList;
        }
        #endregion
        #region 选择批次事件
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
                if (!_selectedBatchNo.Contains(temp.BatchCHName))
                {
                    _selectedBatchNo.Add(temp.BatchCHName);
                }
            }
            else if (cbs.IsChecked == false)
            {
                if (_selectedBatchNo.Contains(temp.BatchCHName))
                {
                    _selectedBatchNo.Remove(temp.BatchCHName);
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
        #endregion
        #region 选择分组事件
        /// <summary>
        /// 分组选择
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbOrgCateGory_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox cbs = sender as CheckBox;
            MSysOrganization temp = cbs.Tag as MSysOrganization;

            //if (cbs.IsChecked == true)
            //{
            //    if (_selectedOrgCateGory.FirstOrDefault(p => p.OrgCateGory == temp.OrgCateGory) == null)
            //    {
            //        _selectedOrgCateGory.Add(temp);
            //    }
            //}
            //else if (cbs.IsChecked == false)
            //{
            //    MSysOrganization model = _selectedOrgCateGory.FirstOrDefault(p => p.OrgCateGory == temp.OrgCateGory);
            //    if (model != null)
            //    {
            //        _selectedOrgCateGory.Remove(model);
            //    }
            //}

            if (cbs.IsChecked == true)
            {
                if (!_selectedOrgCateGory.Contains(temp.OrgCateGory))
                {
                    _selectedOrgCateGory.Add(temp.OrgCateGory);
                }
            }
            else if (cbs.IsChecked == false)
            {
                if (_selectedOrgCateGory.Contains(temp.OrgCateGory))
                {
                    _selectedOrgCateGory.Remove(temp.OrgCateGory);
                }
            }

        }
        /// <summary>
        /// 下拉框关闭时触发TEXT显示名称
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbOrgCateGory_DropDownClosed(object sender, EventArgs e)
        {
            this._currentOrgCateGory = new string[_selectedOrgCateGory.Count];
            this.cbOrgCateGory.Text = string.Empty;
            categoryName = "";
            int i = 0;
            foreach (string item in _selectedOrgCateGory)
            {
                this.cbOrgCateGory.Text += item + ",";
                categoryName += "'" + item + "',";
                _currentOrgCateGory[i] = item;
                i++;
            }

            if (categoryName.Length > 0)
                categoryName = categoryName.Remove(categoryName.Length - 1);

            //如果选了全部，就用全部
            if (categoryName.Contains("全部"))
            {
                this.cbOrgCateGory.Text = "全部";
                categoryName = "全部";
            }
            //return;
        }
        #endregion

        #region 选择药理分类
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
        #region 点击自动贴标
        private void btnAutoLabeling_Click(object sender, RoutedEventArgs e)
        {
            if (string.Compare(this.btnAutoLabeling.Tag.ToString(), "1") == 0)
            {
                if (_currentGroupDsPrescriptionDetail.Keys.Count > 0)
                {
                    //赋值总数
                    //SysMemory.Instance.AllNum = CurrentMenstruumCount;
                    //点击开始的时候，将药品名称置为空
                    LabelQueueProc.Instance.strOldMainDrug = "";
                    MenstruumGroup nowMenstruumInfo = _currentGroupDsPrescriptionDetail.Keys.First();
                    //该溶媒所有处方信息（且为没有贴过标的信息）(防止贴过数据以后，点击两次自动贴标按钮)    
                    List<DsPrescriptionDetail> lstPrescription = _currentGroupDsPrescriptionDetail[nowMenstruumInfo].Where(p => p.PrescriptionStatus == "0").ToList();
                    GetMainDrugList(ref   lstPrescription);
                    if (mainDrugCountList.Count > 0)
                        SysMemory.Instance.MainDrugGroup = mainDrugCountList[0];
                    foreach (MainDrugGroupCount preInfo in mainDrugCountList)
                    {
                        //溶媒數量賦值//主药排序赋值
                        lstPrescription.Where(p => p.MainDrugName == preInfo.MainDrugName).ForEach(t => { t.MenstruumCount = preInfo.MenstruumCount; t.MainDrugOrderNum = preInfo.MainDrugOrderNum; });
                        //主药排序赋值
                        //lstPrescription.Where(p => p.MainDrugName == preInfo.MainDrugName).ForEach(t => t.MainDrugOrderNum = preInfo.MainDrugOrderNum);
                    }
                    List<DsPrescriptionDetail> tempLstPrescription = new List<DsPrescriptionDetail>();
                    //先通过配置台排序，再通过数量排序
                    tempLstPrescription = lstPrescription.Where(p => p.IsMenstruum == 0).OrderByDescending(t => t.MainDrugName).ToList();
                    //tempLstPrescription = lstPrescription.Where(p => p.IsMenstruum == 0).OrderByDescending(t => t.MainDrugName).ToList();
                    LabelQueueProc.Instance.CurrentDsPrescriptionDetailDatas = lstPrescription;
                    //重新将未贴标处方添加到对列
                    foreach (DsPrescriptionDetail item in tempLstPrescription)
                    {
                        LabelQueueProc.Instance.TaskProc(item);
                    }
                    this.btnAutoLabeling.Tag = "0";
                    this.btnAutoLabeling.Content = "停止贴标";
                    if (tempLstPrescription.Count > 0)
                    {
                        #region 现在的逻辑03（位置）=》02(高度)=》 01(启动)
                        // 溶媒表里面的药品ID命名为ScheduleID  不能更改了
                        DsDevmatchSetting setting = SysMemory.Instance.ListDsDevmatchSetting.FirstOrDefault(p => p.ScheduleID == tempLstPrescription[0].DrugID);
                        if (setting == null)
                        {
                            MessageBox.Show("该溶媒不存在，请进行设置");
                            return;
                        }
                        if (setting.PrintingLeft == "" || setting.PrintingRight == "" || setting.LeftRimPos == "" || setting.RightRimPos == "")
                        {
                            MessageBox.Show("溶媒部分参数为空，请重新设置");
                            return;
                        }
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
                        //给定时器赋值；若20s后无操作，自动停止
                        SysMemory.Instance.ReceiveInfoTime = DateTime.Now;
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
                byte[] buff = FactoryCommand.StopCmd();
                SerialAgrMian.Instance.AddSendQueue(buff);
                this.btnAutoLabeling.Tag = "1";
                this.btnAutoLabeling.Content = "自动贴标";
                SysMemory.Instance.ReceiveInfoTime = default(DateTime);//定时器停掉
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
                //拿到溶媒的，然后将
                // 得到该处方信息 更新子信息内存状态，更改为已经贴标
                MenstruumGroup nowMenstruumInfo = _currentGroupDsPrescriptionDetail.Keys.First();
                //将状态更新为2//处方id相同，且批次相同，（不然有问题；因为郑州数据中处方id会重复;不需要加批次id，因为前面的分组已经过滤掉不同批次相同处方id的数据了）
                _currentGroupDsPrescriptionDetail[nowMenstruumInfo].Where(p => p.PrescriptionID == detail.PrescriptionID).ForEach(t => t.PrescriptionStatus = "2");
                DsPrescriptionDetail temp = _currentGroupDsPrescriptionDetail[nowMenstruumInfo].FirstOrDefault(p => p.PrescriptionID == detail.PrescriptionID && p.IsMenstruum == 0);
                if (temp == null) return;
                //当前界面数据更新
                if (_dsPrescriptionDetailBusiness.UpdateDsPrescription(detail))
                {
                    App.Current.Dispatcher.BeginInvoke((Action)(() =>
                    {
                        nowMenstruumInfo.CurrentCountQty++;
                        this.lblComplete.Text = nowMenstruumInfo.CurrentCountQty.ToString();
                        this.txtCurrentendqty.Content = nowMenstruumInfo.CurrentCountQty.ToString();
                    }));
                    ////开始回传
                    //if (detail != null)
                    //    CallBackQueue.Enqueue(detail);


                    //回传状态给Pivas
                    ////申明一个字典，将数据都传输进队列
                    //Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail> dicValue = new Dictionary<Dictionary<MenstruumGroup, List<DsPrescriptionDetail>>, DsPrescriptionDetail>();
                    //dicValue.Add(_currentGroupDsPrescriptionDetail, detail);
                    //WriteBack.Instance.AddQueue(dicValue);
                    WriteBack.Instance.AddQueue(detail);
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", Util.GetFunctionName(), message));
            }
        }

        //换主药的时候，对其进行切换
        void OnMainDrugChange(object sender)
        {
            DsPrescriptionDetail detail = sender as DsPrescriptionDetail;
            //拿到溶媒的，然后将
            DsPrescriptionDetail temp = _currentGroupDsPrescriptionDetail[_currentGroupDsPrescriptionDetail.Keys.First()].FirstOrDefault(p => p.PrescriptionID == detail.PrescriptionID && p.IsMenstruum == 0);
            string strNewMainDrug = temp.MainDrugName;
            if (LabelQueueProc.Instance.strOldMainDrug == "")
            {
                LabelQueueProc.Instance.strOldMainDrug = strNewMainDrug;
            }
            string strVoice = "";
            if (LabelQueueProc.Instance.strOldMainDrug != strNewMainDrug)
            {
                string oldMainDrugName = LabelQueueProc.Instance.strOldMainDrug;
                MainDrugGroupCount mainDrugInfo = mainDrugCountList.FirstOrDefault(t => t.MainDrugName == oldMainDrugName);//移除主药            
                mainDrugCountList.Remove(mainDrugInfo);
                if (mainDrugCountList.Count > 0)
                    SysMemory.Instance.MainDrugGroup = mainDrugCountList[0];
                App.Current.Dispatcher.BeginInvoke((Action)(() =>
                {
                    //打印/ 执行时间半天
                    //PrintDrugInfo(mainDrugInfo, detail);
                    //刷新界面   
                    dgMainDrugList.Items.Refresh();
                    //显示小屏信息//执行时间半天
                    SmallScreenShow();
                }));
                strVoice = "请换筐";
                LabelQueueProc.Instance.strOldMainDrug = strNewMainDrug;
                //语音播报
                try
                {
                    MainToolUtil.VoiceMessage(strVoice);
                }
                catch (Exception ex)
                {
                    string message = Util.ReturnExceptInfo(ex);
                    ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
                }

            }

            //如果只有一种药，也需要打印出汇总的
            if (mainDrugCountList.Count == 1 && LabelQueueProc.Instance.QueueCount == 0)
            {
                App.Current.Dispatcher.BeginInvoke((Action)(() =>
               {
                   //打印
                   //PrintDrugInfo(mainDrugCountList[0], detail);
               }));
            }
        }

        ////语音提示医生
        //void OnOrgCateGoryChange(object sender, ref bool isStop)
        //{
        //    DsPrescriptionDetail detail = sender as DsPrescriptionDetail;
        //    //拿到溶媒的，然后将
        //    DsPrescriptionDetail temp = _currentGroupDsPrescriptionDetail[_currentGroupDsPrescriptionDetail.Keys.First()].FirstOrDefault(p => p.PrescriptionID == detail.PrescriptionID && p.IsMenstruum == 0);
        //    string strNewpharmacology = GetPharmacology(temp.Pharmacology);
        //    string strNewOrgCateGory = temp.Extended2;
        //    if (LabelQueueProc.Instance.strOldPharmacology == "" && LabelQueueProc.Instance.strOldOrgCateGory == "")
        //    {
        //        LabelQueueProc.Instance.strOldPharmacology = strNewpharmacology;
        //        LabelQueueProc.Instance.strOldOrgCateGory = strNewOrgCateGory;
        //    }
        //    string strVoice = "";
        //    if (LabelQueueProc.Instance.strOldPharmacology != strNewpharmacology)
        //    {
        //        isStop = true;
        //        strVoice = string.Format("开始由{0}切换到{1}", LabelQueueProc.Instance.strOldPharmacology, strNewpharmacology);
        //        LabelQueueProc.Instance.strOldPharmacology = strNewpharmacology;
        //        //语音播报
        //        MainToolUtil.VoiceMessage(strVoice);
        //        if (LabelQueueProc.Instance.strOldOrgCateGory != strNewOrgCateGory)
        //        {
        //            LabelQueueProc.Instance.strOldOrgCateGory = strNewOrgCateGory;
        //            strVoice = "科室切换啦";
        //            MainToolUtil.VoiceMessage(strVoice);
        //        }
        //    }
        //    else
        //    {
        //        if (LabelQueueProc.Instance.strOldOrgCateGory != strNewOrgCateGory)
        //        {
        //            isStop = true;
        //            LabelQueueProc.Instance.strOldOrgCateGory = strNewOrgCateGory;
        //            strVoice = "科室切换啦";
        //            MainToolUtil.VoiceMessage(strVoice);
        //        }
        //    }
        //    if (isStop)
        //    {
        //        this.Dispatcher.BeginInvoke((Action)delegate
        //        {
        //            this.btnAutoLabeling.Tag = "1";
        //            this.btnAutoLabeling.Content = "自动贴标";
        //        });
        //        if (LabelQueueProc.Instance.QueueCount > 0)
        //        {
        //            LabelQueueProc.Instance.ClearQueue();
        //        }
        //        //等待下压一下出来
        //        Thread.Sleep(ConfigUtil.Instance.StopTime);
        //        byte[] buff = FactoryCommand.StopCmd();
        //        SerialAgrMian.Instance.AddSendQueue(buff);
        //    }
        //}

        string GetPharmacology(string Pharmacology)
        {
            string tempStr = "";
            switch (Pharmacology)
            {
                case "1":
                    tempStr = "普通药";
                    break;
                case "2":
                    tempStr = "抗生素";
                    break;
                case "3":
                    tempStr = "化疗药";
                    break;
                case "4":
                    tempStr = "营养液";
                    break;
            }
            return tempStr;
        }
        /// <summary>
        /// 本溶媒完成事件
        /// </summary>
        /// <param name="sender"></param>
        private void OnBatchCompleteArgs(object sender)
        {
            Thread.Sleep(500);//先等上一个溶媒回传完成
            try
            {
                DsPrescriptionDetail detail = sender as DsPrescriptionDetail;
                //获取当前溶媒分组信息
                MenstruumGroup menstrnGroup = _currentGroupDsPrescriptionDetail.Keys.First();
                //SysMemory.Instance.MenstruumGroupMemory = menstrnGroup;
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    this.btnAutoLabeling.Tag = "1";
                    this.btnAutoLabeling.Tag = "1";
                    this.btnAutoLabeling.Content = "自动贴标";
                    //删除界面数据
                    IDrawerControl btn = SysMemory.Instance.MenoryMenstruum[menstrnGroup.Index];
                    this.listWrapPanel.Items.Remove(btn);
                    this.listWrapPanel.Items.Refresh();
                });
                //移除溶媒分组数据
                CurrentMenstruumGroup.Remove(CurrentMenstruumGroup.FirstOrDefault(t => t.Index == menstrnGroup.Index));
                //重新赋值索引
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    InitIndex();
                    //如果选择中间，则是该溶媒移除掉以后，下一个溶媒的index还是和这个溶媒一样
                    if (Util.TryInt(SysMemory.Instance.ClickIndex) < CurrentMenstruumGroup.Count)
                        SelectFirstIndex(Util.TryInt(SysMemory.Instance.ClickIndex));
                    else//如果选择的是最后一个溶媒，下一个溶媒就默认是第一个溶媒(Index为0的溶媒)
                        SelectFirstIndex(0);
                });
                //语音播报
                MainToolUtil.VoiceMessage("当前溶媒贴标完成， 请 确 认 ！");
                //等待溶媒出来
                Thread.Sleep(ConfigUtil.Instance.StopTime);
                //将全局变量变为空
                LabelQueueProc.Instance.strOldPharmacology = "";
                LabelQueueProc.Instance.strOldOrgCateGory = "";
                LabelQueueProc.Instance.strOldMainDrug = "";
                //完成贴标
                byte[] buff = FactoryCommand.StopCmd();
                SerialAgrMian.Instance.AddSendQueue(buff);
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }
        #endregion
        //#region 保存贴标记录
        ///// <summary>
        ///// 保存贴标记录
        ///// </summary>
        ///// <param name="detail"></param>
        //private void SaveLabelRecord(DsPrescriptionDetail detail)
        //{
        //    DsRecord record = new DsRecord();
        //    //处方号，条码号，住院号都拼到这个字段里了
        //    record.RecordId = detail.LabelBarCode + "_" + detail.PrescriptionID + "_" + detail.ReceiptID;
        //    record.OpUserId = OwnerUser.Instance.CurrentLoginUser.UserID;
        //    record.LabelID = detail.PrintNum.ToString();
        //    record.LabelState = detail.PrescriptionStatus;
        //    record.CreateTime = DateTime.Now;
        //    record.DrugId = detail.DrugID;
        //    record.PrescriptionId = detail.PrescriptionID;
        //    record.LabelState = "2";
        //    record.BatchNo = detail.ScheduleName;

        //    record.ReceiptID = detail.ReceiptID;
        //    record.MainDrugName = detail.MainDrugName;
        //    record.MachineNO = ConfigUtil.Instance.MachineNo;
        //    _dsRecordBusiness.AddRecord(record);
        //    ServerLog.Instance.MainLog.Info(string.Format("保存贴标记录：{0}；结果：{1}", detail.PrescriptionID, detail.PrescriptionStatus));
        //}
        //#endregion
        //#region 静配中心设备通讯
        ////发送消息给针剂
        //private void SendZJKBMsg(List<DsPrescriptionDetail> detailDatas)
        //{
        //    try
        //    {
        //        #region 针剂头
        //        TCPSendZJCommand command = new TCPSendZJCommand();
        //        command.MessageType = "2";
        //        command.IsCrowd = true;
        //        command.SendTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        //        command.SendToMachineType = "9";
        //        command.SendToIP = "127.0.0.1";
        //        #endregion
        //        #region 空包头
        //        TCPSendZJCommand commandKb = new TCPSendZJCommand();
        //        commandKb.MessageType = "2";
        //        commandKb.IsCrowd = true;
        //        commandKb.SendTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        //        //发送给空包打印机
        //        commandKb.SendToMachineType = "15";
        //        commandKb.SendToIP = "127.0.0.1";
        //        #endregion
        //        //获得所有处方的ID
        //        string[] list = new string[detailDatas.Count];
        //        for (int i = 0; i < detailDatas.Count; i++)
        //        {
        //            list[i] = detailDatas[i].PrescriptionID;
        //        }
        //        #region 得到所有数量
        //        List<DsPrescriptionDetail> czDrugInfos = new List<DsPrescriptionDetail>();
        //        foreach (string prescriptionId in list)
        //        {
        //            //得到所有处方的非溶媒子信息
        //            List<DsPrescriptionDetail> presDatas = this._currentPrescriptionDetail.Where(p => p.PrescriptionID == prescriptionId && p.IsMenstruum != 0).ToList();
        //            czDrugInfos.AddRange(presDatas);
        //        }
        //        #endregion
        //        //去掉只发送主药 p.DrugID == _currentSelectMainDrug;
        //        List<DsPrescriptionDetail> lstTemp = czDrugInfos.Where(p => p.PrescriptionID.In<string>(list)).GroupBy(s => s.ScheduleID).SelectMany(t => t.GroupBy(d => d.DrugID)).Select(ss => new DsPrescriptionDetail
        //        {
        //            Qty = ss.Sum(z => Util.TryInt(z.Quantity)),
        //            PrescriptionStatus = ss.First().PrescriptionStatus,
        //            DrugName = ss.First().DrugName,
        //            DrugID = ss.First().DrugID,
        //            DrugSPEC = ss.First().DrugSPEC,
        //            IsMenstruum = ss.First().IsMenstruum,
        //            ScheduleName = ss.First().ScheduleName,
        //            ScheduleID = ss.First().ScheduleID,
        //            Diagnostic = ss.First().Diagnostic
        //        }).ToList();
        //        foreach (DsPrescriptionDetail item in lstTemp)
        //        {
        //            if (item.IsMenstruum != 0)
        //            {
        //                #region 针剂内容
        //                Data d = new Data();
        //                d.DrugId = item.DrugID;
        //                //d.Qty = item.UseQty;
        //                d.ScheduleID = item.ScheduleName;
        //                d.DrugName = item.DrugName;
        //                if (!string.IsNullOrWhiteSpace(item.DrugAttribute))
        //                {
        //                    d.DrugAttribute = item.DrugAttribute;
        //                }
        //                else
        //                {
        //                    d.DrugAttribute = "0";
        //                }
        //                d.SendMachineType = "TBJ";
        //                d.PrintNum = _currentPrintSerial;
        //                command.Datas.Add(d);
        //                #endregion
        //                #region 空包内容
        //                if (item.IsMenstruum == 1)
        //                {
        //                    Data kb = new Data();
        //                    kb.DrugId = item.DrugID;
        //                    kb.ScheduleName = item.ScheduleName;
        //                    kb.ScheduleID = item.ScheduleID;
        //                    kb.DrugName = item.DrugName;
        //                    kb.SendMachineType = "TBJ";
        //                    kb.MachineChildType = "KB";
        //                    kb.StartTime = startTime;
        //                    kb.FinishTime = endTime;
        //                    commandKb.Datas.Add(kb);
        //                }
        //                #endregion
        //            }
        //        }
        //        #region 发送针剂内容
        //        string msg = JSON.ToJSON(command);
        //        TCPClientManage.Instance.SendMsg(msg);
        //        #endregion
        //        #region 发送给空包内容
        //        string msgKb = JSON.ToJSON(commandKb);
        //        TCPClientManage.Instance.SendMsg(msgKb);
        //        #endregion
        //        czDrugInfos = new List<DsPrescriptionDetail>();
        //        //保存本序号
        //        int printSerial = int.Parse(_currentPrintSerial);
        //        printSerial++;
        //        _currentPrintSerial = printSerial.ToString();
        //        _dsPrintSerial.PrintNum = printSerial.ToString();
        //        _dsPrintSerialNumBusiness.UpdatePrintSerialNum(_dsPrintSerial);
        //    }
        //    catch (Exception ex)
        //    {
        //        string message = Util.ReturnExceptInfo(ex);
        //        ServerLog.Instance.MainLog.Error("针剂发送失败：" + Util.GetFunctionName() + message);
        //    }
        //}
        ////发送溶媒架信息
        //private void SendRMJMsg(DsPrescriptionDetail detailData)
        //{
        //    if (detailData == null) return;
        //    TCPSendZJCommand command = new TCPSendZJCommand();
        //    command.MessageType = "2";
        //    command.IsCrowd = true;
        //    command.SendTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        //    command.SendToMachineType = "4";
        //    command.SendToIP = OwnerUser.Instance.CurrentMachine.NetworkIP;
        //    Data d = new Data();
        //    d.DrugId = detailData.DrugID;
        //    // d.Qty = detailData.UseQty;
        //    d.MachineChildType = "RM";
        //    d.ScheduleID = detailData.ScheduleID;
        //    command.Datas.Add(d);
        //    string msg = JSON.ToJSON(command);
        //    TCPClientManage.Instance.SendMsg(msg);
        //    //TCPSendManagerProc.Instance.TaskProc(msg);
        //}
        //#endregion
        #region 小打印机打印
        //小打印机打印条码
        private void PrintDrugInfo(MainDrugGroupCount mainDrugInfo, DsPrescriptionDetail detail)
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
                SmallPrint.Instance.PrintString("****************");
                SmallPrint.Instance.SetFontSize(1, 0);
                SmallPrint.Instance.PrintString("批次：" + detail.ScheduleName);
                SmallPrint.Instance.PrintString("----------------");
                SmallPrint.Instance.PrintString("溶媒名称：" + _currentGroupDsPrescriptionDetail.Keys.First().MenstruumDrugName);
                SmallPrint.Instance.PrintString("溶媒数量：" + mainDrugInfo.MenstruumCount + " 袋");
                SmallPrint.Instance.PrintString("----------------");
                SmallPrint.Instance.PrintString("主药名称：" + mainDrugInfo.MainDrugName);
                SmallPrint.Instance.PrintString("主药数量：" + mainDrugInfo.MainDrugCount + " 支");
                SmallPrint.Instance.PrintString("****************");
                ////切纸,半切纸
                SmallPrint.Instance.CutPaper(1);
                ////让纸往前面推一段时间，将上一张纸推出来；
                //设置自动返回
                SmallPrint.Instance.SetAutoReturnState();
                #region 回调注释
                //回调结果没来之前我就等待
                // int n = 0;
                //等待回调
                //while (!SmallPrint.Instance.IsCallBackComple)
                //{
                //    Thread.Sleep(100);
                //    n++;
                //    //2s还没有完成，那就应该跳出来了；不然要卡界面了;用户体验不好
                //    if (n > 20)
                //    {
                //        break;
                //    }
                //}
                #endregion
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
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(Util.GetFunctionName() + message);
            }
        }
        #endregion
        #region 小屏幕显示
        /// 修改小屏的参数数据信息
        #region 小屏幕显示
        /// 修改小屏的参数数据信息         
        void SmallScreenShow()
        {
            //主药信息
            MainDrugGroupCount mainDrugInfo = new MainDrugGroupCount();
            if (mainDrugCountList.Count() > 0)
            {
                mainDrugInfo = mainDrugCountList[0];
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t0.txt=\"{0}\"", "溶媒：" + _currentGroupDsPrescriptionDetail.Keys.First().MenstruumDrugName + "  " + _currentGroupDsPrescriptionDetail.Keys.First().MenstruumDrugSpec)));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t1.txt=\"{0}\"", "主药：" + mainDrugInfo.MainDrugName)));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t2.txt=\"{0}\"", "对应溶媒数量：" + mainDrugInfo.MenstruumCount)));
            }
            else
            {
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t0.txt=\"{0}\"", "溶媒：无")));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t1.txt=\"{0}\"", "主药：无")));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t2.txt=\"{0}\"", "对应溶媒数量：无")));
            }

            if (mainDrugCountList.Count() > 1)
            {
                mainDrugInfo = mainDrugCountList[1];
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t3.txt=\"{0}\"", "溶媒：" + _currentGroupDsPrescriptionDetail.Keys.First().MenstruumDrugName + "  " + _currentGroupDsPrescriptionDetail.Keys.First().MenstruumDrugSpec)));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t4.txt=\"{0}\"", "主药：" + mainDrugInfo.MainDrugName)));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t5.txt=\"{0}\"", "对应溶媒数量：" + mainDrugInfo.MenstruumCount)));
            }
            else
            {
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t3.txt=\"{0}\"", "溶媒：无" )));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t4.txt=\"{0}\"", "主药：无")));
                SmallDisPlaySerialPortService.Instance.SendContent(ConvertUtil.StrToGB(string.Format("t5.txt=\"{0}\"", "对应溶媒数量：无")));
            }
        }
        #endregion

        private void txtSDate_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            //endTime = ((DateTime)txtSDate.Value).AddDays(1).ToString("yyyy-MM-dd HH:mm:ss");
            //txtEDate.Value = ((DateTime)txtSDate.Value).AddDays(1);
            txtEDate.Value = TimeUtil.GetDateEnd((DateTime)txtSDate.Value);



        }
        #endregion

    }
}
