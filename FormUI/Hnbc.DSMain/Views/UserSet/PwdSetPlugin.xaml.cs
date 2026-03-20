using Hnbc.Access.BusinessServer;
using Hnbc.Models;
using Hnbc.Tools.Analy;
using Hnbc.Tools.Fpeng;
using Hnbc.DSMain.Common;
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
using MessageBox = Xceed.Wpf.Toolkit.MessageBox;

namespace Hnbc.DSMain.Views
{
    /// <summary>
    /// 用户密码修改
    /// </summary>
    public partial class PwdSetPlugin : UserControl, IPlugin
    {
        public PwdSetPlugin()
        {
            InitializeComponent();
        }
        public ContainerStandard ParentContainer { get; set; }
        public void Initialize()
        {
            if (OwnerUser.Instance.CurrentLoginUser != null)
                labUser.Content = "账户:" + OwnerUser.Instance.CurrentLoginUser.LoginName;
        }
        public void Refresh() { }
        public void Stop() { }
        public void Destory() { }
        public void ReviceMessage(string receiverName, string messageType, MessageOption option, Action<MessageOption> callback = null) { }
        public string GetName() { return this.ToString(); }

        MSysUserFramBusiness business = new MSysUserFramBusiness();
        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnUpdatePwd_Click(object sender, RoutedEventArgs e)
        {
            //密码不为空
            if (txtOldPwd.Password != "")
            {
                //如果输入的密码不相符，则需要重新输入


               
                if (txtOldPwd.Password != PasswordEncryption.Instance.Decode(OwnerUser.Instance.CurrentLoginUser.PWD))
                {
                    txtOldPwd.Password = "";
                    txtOldPwd.Focus();
                    return;
                }
            }
            //新密码不能为空
            if (txtNewPwd.Password == "")
            {
                txtNewPwd.Focus();
                return;
            }

            //两次密码不一致，请重新输入
            if (txtNewPwd.Password != txtNewCfPwd.Password)
            {
                txtNewCfPwd.Focus();
                return;
            }


            string pwdCode = PasswordEncryption.Instance.Encode(txtNewPwd.Password);
            if (business.UpdateUserPwd(OwnerUser.Instance.CurrentLoginUser.UserID, pwdCode))
            {
                //密码修改成功，修改系统中的密码
                OwnerUser.Instance.CurrentLoginUser.PWD = pwdCode;

                foreach (MSysFramUser ouser in OwnerUser.Instance.SysListUser)
                {
                    if (ouser.UserID == OwnerUser.Instance.CurrentLoginUser.UserID)
                    {
                        ouser.PWD = pwdCode;
                        break;
                    }
                }
                MessageBox.Show("密码修改成功!");
            }

        }

        ///// <summary>
        ///// 指纹(从1-3)
        ///// </summary>
        //int FingerNumber { get; set; }

        ///// <summary>
        ///// 指纹1
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //private void btnFinger1_Click(object sender, RoutedEventArgs e)
        //{
        //    FingerNumber = 1;
        //    OnSaveFinger();
        //}
        ///// <summary>
        ///// 指纹二
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //private void btnFinger2_Click(object sender, RoutedEventArgs e)
        //{
        //    FingerNumber = 2;
        //    OnSaveFinger();
        //}
        ///// <summary>
        ///// 指纹三
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //private void btnFinger3_Click(object sender, RoutedEventArgs e)
        //{
        //    FingerNumber = 3;
        //    OnSaveFinger();
        //}

        ///// <summary>
        ///// 检查指纹是否已被注册
        ///// </summary>
        //public MSysFramUser CheckIsFingerMatch(byte[] formFpengine)
        //{

        //    MSysFramUser uer = null;
        //    try
        //    {
        //        if (OwnerUser.Instance.SysListUser != null && OwnerUser.Instance.SysListUser.Count > 0)
        //        {
        //            foreach (var item in OwnerUser.Instance.SysListUser)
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
        ///// 指纹录入
        ///// </summary>
        //private void OnSaveFinger()
        //{
        //    RegisterForm screen = new RegisterForm();
        //    if (screen.ShowDialog() == true)
        //    {
        //        if (screen == null || string.IsNullOrEmpty(screen.RegisterData) || string.IsNullOrEmpty(OwnerUser.Instance.CurrentLoginUser.EmployeeID))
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
        //        MSysEmployeeDetail model = business.GetSysEmployeeDetail(OwnerUser.Instance.CurrentLoginUser.EmployeeID);

        //        bool result = false;
        //        //如果返回值为null，则说明当前职员指纹登记信息不存在；反之，存在
        //        if (model == null)
        //        {
        //            model = new MSysEmployeeDetail();
        //            model.sys_EmployeeID = Guid.NewGuid().ToString("N");
        //            model.EmployeeID = OwnerUser.Instance.CurrentLoginUser.EmployeeID;
        //            //设置指纹数据
        //            OnSetFingerData(model, screen.RegisterData);
        //            //保存数据
        //            result = business.AddMsSysEmployeeDetail(model);
        //        }
        //        else
        //        {
        //            //设置指纹数据
        //            OnSetFingerData(model, screen.RegisterData);
        //            result = business.UpdateMsSysEmployeeDetail(model);
        //        }
        //        //新增或更新成功，则更新内存对应的指纹信息
        //        if (result)
        //        {
        //            OwnerUser.Instance.CurrentLoginUser.SgFingerPrint1 = model.SgFingerPrint1;
        //            OwnerUser.Instance.CurrentLoginUser.SgFingerPrint2 = model.SgFingerPrint2;
        //            OwnerUser.Instance.CurrentLoginUser.SgFingerPrint3 = model.SgFingerPrint3;

        //            foreach (MSysFramUser ouser in OwnerUser.Instance.SysListUser)
        //            {
        //                if (ouser.EmployeeID == model.EmployeeID)
        //                {
        //                    ouser.SgFingerPrint1 = model.SgFingerPrint1;
        //                    ouser.SgFingerPrint2 = model.SgFingerPrint2;
        //                    ouser.SgFingerPrint3 = model.SgFingerPrint3;
        //                    break;
        //                }
        //            }
        //        }
        //    }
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
    
    }
}
