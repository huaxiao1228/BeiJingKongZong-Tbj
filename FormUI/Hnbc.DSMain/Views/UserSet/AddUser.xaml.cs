using Hnbc.Access.BusinessServer;
using Hnbc.Models;
using Hnbc.Tools.Analy;
using Hnbc.Tools.Logs;
using Hnbc.DSMain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MessageBox = Xceed.Wpf.Toolkit.MessageBox;

namespace Hnbc.DSMain.Views
{
    /// <summary>
    /// AddUser.xaml 的交互逻辑
    /// </summary>
    public partial class AddUser : Window
    {
        public MSysFramUser UserInfo { set; get; }
        public AddUser()
        {
            InitializeComponent();

        }
        private void window_contentRendered(object sender, EventArgs e)
        {
            labUname.Text = UserInfo.LoginName;
            if (!string.IsNullOrEmpty(UserInfo.UserID))
            {
                
                Confirm.Content = "修改";
            }
            labUname.Focus();
        }
        public AccSuccessAndFailureEvgs OnSuccessAndFailureEvgs;
        MSysUserFramBusiness sysFramBusiness = new MSysUserFramBusiness();

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string logname = labUname.Text.Trim();
            string pw1 = Pwd1.Password.Trim();
            string pw2 = Pwd2.Password.Trim();
            try
            {
                if (string.IsNullOrEmpty(logname))
                {
                    MessageBox.Show("登录名不能为空", "提示", MessageBoxButton.OK);
                    return;
                }

                Regex regexAccount = new Regex(@"^[a-zA-Z0-9]+$");//为字母或数字
                if (!regexAccount.IsMatch(logname))
                {
                    MessageBox.Show("登录名只能为字母或数字", "提示", MessageBoxButton.OK);
                    return;
                }
                //Regex regex = new Regex(@"^[0-9]+$");//只能是数字
                if (!regexAccount.IsMatch(pw1))
                {
                    MessageBox.Show("密码只能为字母或数字!", "提示", MessageBoxButton.OK);
                    return;
                }
                if (pw1.Length > 6)
                {
                    MessageBox.Show("密码长度不能超过6位!", "提示", MessageBoxButton.OK);
                    return;
                }
                if (!string.IsNullOrEmpty(pw1) && pw1 == pw2)
                {
                    string pwdCode = PasswordEncryption.Instance.Encode(pw1);

                    bool isOK = false;
                    string uType = "";

                    if (!string.IsNullOrEmpty(UserInfo.UserID))
                    {//如果有用户ID，说明已有账号信息，是修改账号
                        //修改时判断重复方法:有一个相同的登录名且不是本账号
                        BindingListView<MSysFramUser> SysListUser = OwnerUser.Instance.SysListEmployeeUser.FindAll(x => x.LoginName.ToLower() == logname && x.UserID != UserInfo.UserID);
                        if (SysListUser.Count > 0)
                        {
                            MessageBox.Show("登录名重复，请修改", "提示", MessageBoxButton.OK);
                            return;
                        }
                        uType = "修改";
                        UserInfo.LoginName = logname;
                        UserInfo.PWD = PasswordEncryption.Instance.Encode(pw1);
                        isOK = sysFramBusiness.UpdateSysUser(UserInfo);
                    }
                    else
                    {//否则就是新增账号
                        //新增时判断重复方法:有相同的登录名
                        BindingListView<MSysFramUser> SysListUser = OwnerUser.Instance.SysListEmployeeUser.FindAll(x => x.LoginName.ToLower() == logname && x.UserID != "");
                        if (SysListUser.Count > 0)
                        {
                            MessageBox.Show("登录名重复，请修改", "提示", MessageBoxButton.OK);
                            return;
                        }
                        uType = "新增";
                        MSysFramUser user = new MSysFramUser();
                        user.UserID = UserInfo.UserID = Guid.NewGuid().ToString("N");
                        user.LoginName = logname;
                        user.PWD = PasswordEncryption.Instance.Encode(pw1);
                        user.EmployeeID = UserInfo.EmployeeID.ToString();
                        isOK = sysFramBusiness.AddSysUser(user);


                        MSysEmployeeDetail model = new MSysEmployeeDetail();
                        model.sys_EmployeeID = Guid.NewGuid().ToString("N");
                        model.EmployeeID = UserInfo.EmployeeID;
                        sysFramBusiness.AddMsSysEmployeeDetail(model);
                    }


                    if (isOK)
                    {
                        MessageBox.Show(uType + "成功!", "提示", MessageBoxButton.OK);
                        if (OnSuccessAndFailureEvgs != null)
                        {
                            //OwnerUser.Instance.SysListEmployeeUser.Where(p => p.EmployeeID == user.EmployeeID).ForEach(t => t.LoginName = logname);
                            foreach (MSysFramUser ouser in OwnerUser.Instance.SysListEmployeeUser)
                            {
                                if (ouser.EmployeeID == UserInfo.EmployeeID)
                                {
                                    ouser.UserID = UserInfo.UserID;
                                    ouser.LoginName = logname;
                                    ouser.PWD = PasswordEncryption.Instance.Encode(pw1);
                                    break;
                                }
                            }

                            if (uType == "新增")
                            {
                                OwnerUser.Instance.SysListUser.Add(UserInfo);
                            }
                            else
                            {
                                foreach (MSysFramUser ouser in OwnerUser.Instance.SysListUser)
                                {
                                    if (ouser.EmployeeID == UserInfo.EmployeeID)
                                    {
                                        ouser.UserID = UserInfo.UserID;
                                        ouser.LoginName = logname;
                                        ouser.PWD = PasswordEncryption.Instance.Encode(pw1);
                                        break;
                                    }
                                }
                            }
                            OnSuccessAndFailureEvgs(SuccessFailureEvgs.Success);
                        }
                    }
                    else
                    {
                        UserInfo = null;
                        MessageBox.Show(uType + "失败", "提示", MessageBoxButton.OK);
                    }
                    this.Close();
                }
                else
                {
                    MessageBox.Show("密码格式不对", "提示", MessageBoxButton.OK);
                    return;
                }
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
            }
        }


        private void BtnCancle_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
