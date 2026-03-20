using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Hnbc.Access.BusinessServer;
using Hnbc.Models;
using MessageBox = Xceed.Wpf.Toolkit.MessageBox;
using Hnbc.Tools.Fpeng;
using Hnbc.Tools.Analy;
using Hnbc.DSMain.Common;
using AForge.Video.DirectShow;

namespace Hnbc.DSMain.Views
{
    /// <summary>
    ///用户设置
    /// </summary>
    public partial class UserSetPlugin : UserControl, IPlugin
    {
        /// <summary>
        /// 操作职员指纹信息业务逻辑类
        /// </summary>
        public readonly static MSysUserFramBusiness msysUserFramBusiness = new MSysUserFramBusiness();

        /// <summary>
        /// 用户信息列表
        /// </summary>
        private BindingListView<MSysFramUser> bindingListView = new BindingListView<MSysFramUser>();

        private bool boolLuru = false;
        private bool BoolLuru
        {
            get { return boolLuru; }
            set { boolLuru = value; }
        }

        /// <summary>
        /// 选择的项目
        /// </summary>
        MSysFramUser SelectedItem { get; set; }
        /// <summary>
        /// 指纹(从1-3)
        /// </summary>
        int FingerNumber { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public UserSetPlugin()
        {
            InitializeComponent();

        }

        public void Initialize()
        {
            // OwnerUser.Instance.SysListUser = OwnerUser.Instance.SysListUser.FindAll(x => x.OrganizationID == OwnerUser.Instance.CurrentLoginUser.OrganizationID);

            // OwnerUser.Instance.SysListUser =

            List<MSysFramUser> list = new MSysEmployeeBusiness().GetSysFramUserList(OwnerUser.Instance.CurrentLoginUser.OrganizationID);
            foreach (var item in list)
            {
                bindingListView.Add(item);
            }
            this.dataGrid.ItemsSource = OwnerUser.Instance.SysListEmployeeUser = bindingListView;// bindingListView = OwnerUser.Instance.SysListUser;

            //OwnerUser.Instance.SysListEmployeeUser = new MsysEmployeeBusiness().GetSysFramUserList(OwnerUser.Instance.CurrentLoginUser.OrganizationID);
            //this.dataGrid.ItemsSource = bindingListView = OwnerUser.Instance.SysListEmployeeUser;// bindingListView = OwnerUser.Instance.SysListUser;

        }

        /// <summary>
        /// 搜索用户信息
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">参数</param>
        private void txtSelectUser_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = txtSelectUser.Text.ToUpper();
            bindingListView.RaiseListChangedEvents = false;
            //bindingListView.Filter = string.Format("[MaterialName]<like>'{0}'#string#<|>[PingYin]<like>'{0}'#string#<|>", searchText);
            bindingListView.Where(p => p.LoginName.ToUpper().Contains(searchText) || p.EmployeeName.ToUpper().Contains(searchText));
            bindingListView.RaiseListChangedEvents = true;
            bindingListView.ResetBindings();


        }
        /// <summary>
        /// 列表单元格选择
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">参数</param>
        private void dataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            SelectedItem = this.dataGrid.SelectedItem as MSysFramUser;
        }



        private void btnAddAcc_Click(object sender, RoutedEventArgs e)
        {

            MSysFramUser item = dataGrid.SelectedItem as MSysFramUser;

            if (item != null)
            {
                AddUser au = new AddUser();
                au.UserInfo = item;
                au.OnSuccessAndFailureEvgs += SuccessAndFailureEvgs;
                au.ShowDialog();
            }
        }
        public void SuccessAndFailureEvgs(SuccessFailureEvgs evgs)
        {
            if (evgs == SuccessFailureEvgs.Success)
            {
                this.dataGrid.Items.Refresh();
            }
        }

        ///// <summary>
        ///// 检查指纹是否已被注册
        ///// </summary>
        //public MSysFramUser CheckIsFingerMatch(byte[] formFpengine)
        //{

        //    MSysFramUser uer = null;
        //    try
        //    {
        //        if (bindingListView != null && bindingListView.Count > 0)
        //        {
        //            foreach (var item in bindingListView)
        //            {
        //                //指纹一
        //                if (!string.IsNullOrEmpty(item.SgFingerPrint1) && item.SgFingerPrint1.Trim().Length > 10)
        //                {
        //                    if (Fpengine.MatchTemplateEx(formFpengine, Convert.FromBase64String(item.SgFingerPrint1)) > ConfigUtil.Instance.FpengineLevel)
        //                    {
        //                        uer = item;
        //                        break;
        //                    }
        //                }
        //                //指纹二
        //                if (!string.IsNullOrEmpty(item.SgFingerPrint2) && item.SgFingerPrint2.Trim().Length > 10)
        //                {
        //                    if (Fpengine.MatchTemplateEx(formFpengine, Convert.FromBase64String(item.SgFingerPrint2)) > ConfigUtil.Instance.FpengineLevel)
        //                    {
        //                        uer = item;
        //                        break;
        //                    }
        //                }
        //                //指纹三
        //                if (!string.IsNullOrEmpty(item.SgFingerPrint3) && item.SgFingerPrint3.Trim().Length > 10)
        //                {
        //                    if (Fpengine.MatchTemplateEx(formFpengine, Convert.FromBase64String(item.SgFingerPrint3)) > ConfigUtil.Instance.FpengineLevel)
        //                    {
        //                        uer = item;
        //                        break;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        uer = null;
        //    }
        //    return uer;
        //}

        ///// <summary>
        ///// 录入指纹1
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //private void btnRegFinger1_Click(object sender, RoutedEventArgs e)
        //{
        //    FingerNumber = 1;
        //    OnSaveFinger();
        //}
        ///// <summary>
        ///// 录入指纹2
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //private void btnRegFinger2_Click(object sender, RoutedEventArgs e)
        //{
        //    FingerNumber = 2;
        //    OnSaveFinger();
        //}

        ///// <summary>
        ///// 录入指纹3
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //private void btnRegFinger3_Click(object sender, RoutedEventArgs e)
        //{
        //    FingerNumber = 3;
        //    OnSaveFinger();
        //}



        ///// <summary>
        ///// 设置指纹数据
        ///// </summary>
        ///// <param name="model">实体对象</param>
        ///// <param name="fingerData">指纹数据</param>
        //private void OnSetFingerData(MSysEmployeeDetail model, string fingerData)
        //{
        //    switch (FingerNumber)
        //    {
        //        case 1: model.SgFingerPrint1 = fingerData; break;
        //        case 2: model.SgFingerPrint2 = fingerData; break;
        //        case 3: model.SgFingerPrint3 = fingerData; break;
        //    }
        //}
        ///// <summary>
        ///// 指纹录入
        ///// </summary>
        //private void OnSaveFinger()
        //{
        //    RegisterForm screen = new RegisterForm();
        //    if (screen.ShowDialog() == true)
        //    {
        //        if (screen == null || string.IsNullOrEmpty(screen.RegisterData) || string.IsNullOrEmpty(SelectedItem.EmployeeID))
        //        {
        //            return;
        //        }
        //        if (screen.ISRegisterData)
        //        {
        //            MessageBox.Show("录入指纹失败");
        //            return;
        //        }

        //        byte[] formFpengine = Convert.FromBase64String(screen.RegisterData);
        //        MSysFramUser user = CheckIsFingerMatch(formFpengine);
        //        if (user != null)
        //        {
        //            MessageBox.Show("该指纹已被 " + user.LoginName + " 录入，请换手指");
        //            return;
        //        }

        //        //根据职员ID获取职员登记指纹信息
        //        MSysEmployeeDetail model = msysUserFramBusiness.GetSysEmployeeDetail(SelectedItem.EmployeeID);

        //        bool result = false;
        //        //如果返回值为null，则说明当前职员指纹登记信息不存在；反之，存在
        //        if (model == null)
        //        {
        //            model = new MSysEmployeeDetail();
        //            model.sys_EmployeeID = Guid.NewGuid().ToString("N");
        //            model.EmployeeID = SelectedItem.EmployeeID;
        //            //设置指纹数据
        //            OnSetFingerData(model, screen.RegisterData);
        //            //保存数据
        //            result = msysUserFramBusiness.AddMsSysEmployeeDetail(model);
        //        }
        //        else
        //        {
        //            //设置指纹数据
        //            OnSetFingerData(model, screen.RegisterData);
        //            result = msysUserFramBusiness.UpdateMsSysEmployeeDetail(model);
        //        }
        //        //新增或更新成功，则更新内存对应的指纹信息
        //        if (result)
        //        {
        //            SelectedItem.SgFingerPrint1 = model.SgFingerPrint1;
        //            SelectedItem.SgFingerPrint2 = model.SgFingerPrint2;
        //            SelectedItem.SgFingerPrint3 = model.SgFingerPrint3;

        //            foreach (MSysFramUser ouser in OwnerUser.Instance.SysListUser)
        //            {
        //                if (ouser.EmployeeID == model.EmployeeID)
        //                {
        //                    ouser.SgFingerPrint1 = model.SgFingerPrint1;
        //                    ouser.SgFingerPrint2 = model.SgFingerPrint2;
        //                    ouser.SgFingerPrint3 = model.SgFingerPrint3;
        //                }
        //            }
        //        }
        //        this.dataGrid.Items.Refresh();

        //    }
        //}

        public ContainerStandard ParentContainer { set; get; }
        public void Refresh() { }
        public void Stop() { }
        public void Destory() { }
        public void ReviceMessage(string receiverName, string messageType, MessageOption option, Action<MessageOption> callback = null) { }
        public string GetName()
        {
            return ToString();
        }

        //角色编辑
        private void btnEditRole_Click(object sender, RoutedEventArgs e)
        {
            MSysFramUser item = dataGrid.SelectedItem as MSysFramUser;
            // MSysOrganization item = dtGridBasketSysOrganization.SelectedItem as MSysOrganization;

            if (item != null)
            {
                if (!string.IsNullOrEmpty(item.LoginName))
                {
                    RoleForm basketFrm = new RoleForm();
                    basketFrm.Department = item;
                    //basketFrm.OnSuccessAndFailureEvgs += SuccessAndFailureEvgs;
                    basketFrm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("请先添加登录账号");
                    return;
                }
            }
        }



        private void btnFaceInfo_Click(object sender, RoutedEventArgs e)
        {
            OnSaveFace();
        }

        ///// <summary>
        ///// 人脸录入
        ///// </summary>
        private void OnSaveFace()
        {

            if (SelectedItem == null || string.IsNullOrEmpty(SelectedItem.UserID) || string.IsNullOrEmpty(SelectedItem.EmployeeID)) return;

            //videoHelper.Stop();
            //MainView.Instance.videoHelper.Stop();

            RegisterFaceForm screen = new RegisterFaceForm(SelectedItem.EmployeeID);

            if (screen.ShowDialog() == true)
            {
                MessageBox.Show("录入成功");
            }
            else
            {
                //MessageBox.Show("fail");
            }

        }
        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            MSysFramUser item = dataGrid.SelectedItem as MSysFramUser;
            if (item != null)
            {
                if (item.LoginName.ToLower() == "admin")
                {
                    MessageBox.Show("内置管理员账号不能删除！");
                    return;
                }
                MessageBoxResult Result = MessageBox.Show("确认删除[" + item.EmployeeName + "]用户和相关权限?", "删除提示", MessageBoxButton.OKCancel, MessageBoxImage.Question);
                if (Result == MessageBoxResult.OK)
                {
                    //删除数据库
                    bool isOk = msysUserFramBusiness.DeleteSysUser(item);
                    //删除本页数据
                    bindingListView.Remove(item);
                    //删除登录数据
                    OwnerUser.Instance.SysListUser.Remove(item);
                    //刷新本页数据
                    this.dataGrid.Items.Refresh();
                }
            }
        }

        private void BtnCancle_Click(object sender, RoutedEventArgs e)
        {//只有一个摄像头，不需要这个
            FilterInfoCollection filterInfoCollection = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (filterInfoCollection.Count > 0)
            {
                int i = 1;
                foreach (FilterInfo filter in filterInfoCollection)
                {
                    MSysCaptureDevice capture = new MSysCaptureDevice();
                    capture.Id = i++;
                    capture.CaptureDeviceId = filter.MonikerString;
                    capture.CaptureDeviceName = filter.Name;
                    capture.ModifyTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    msysUserFramBusiness.InsertCaptureDevice(capture);
                }
            }
        }
    }
}