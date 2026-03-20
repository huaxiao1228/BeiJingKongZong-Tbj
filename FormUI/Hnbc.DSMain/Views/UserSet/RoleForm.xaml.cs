//using Hnbc.Access.BusinessServer.SS;
using Hnbc.Models;
using Hnbc.DSMain.Common;
using Hnbc.Tools.Analy;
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
using System.Windows.Shapes;
using MessageBox=Xceed.Wpf.Toolkit.MessageBox;
using Hnbc.Access.BusinessServer;
using System.Data;

namespace Hnbc.DSMain.Views
{
    /// <summary>
    /// 绑定界面
    /// </summary>
    public partial class RoleForm : Window
    {

        public SuccessAndFailureEvgs OnSuccessAndFailureEvgs;
        //private SsBasketDepartBusiness ssBasketDepartBusiness = new SsBasketDepartBusiness();
        /// <summary>
        /// 点击上级页面跳转重要对象
        /// </summary>
        public MSysFramUser Department { set; get; }
        /// <summary>
        /// 当前上架的药品信息
        /// </summary>
        public RoleForm()
        {
            InitializeComponent();
            this.btnClose.Click += btnClose_Click;
            this.btnBaskTo.Click += btnBaskTo_Click;
            this.Loaded += DrugPutForm_Loaded;
        }


        void DrugPutForm_Loaded(object sender, RoutedEventArgs e)
        {
            //all machine right
            List<MSysRole> all = new SysRoleBusiness().GetSysRoleByMachineType(OwnerUser.Instance.CurrentMachine.MachineType.ToString(), OwnerUser.Instance.CurrentMachine.MachineID, Department.UserID);

          // DataTable dt = new SysRoleBusiness().GetSysRoleListByUserID(Department.UserID);
           List<string> dtIDs = new SysRoleBusiness().GetSysRoleIDList(Department.UserID);

           if (dtIDs !=null && dtIDs.Count > 0) {
               foreach (string it in dtIDs) { 
                foreach(MSysRole itm in all){
                    if (it == itm.RoleID) {
                        itm.IsSelect = true; continue;
                    }
                }
               }
           }
            
           
            //bind
            this.dataGridInfo.ItemsSource = all;
        }

        void btnBaskTo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<string> listTempBasketNo = new List<string>();
                string basketIds = "";
                foreach (var item in this.dataGridInfo.Items)
                {
                    MSysRole r = item as MSysRole;

                    if (r.IsSelect)
                    {
                        basketIds += "'" + r.RoleID + "',";
                        listTempBasketNo.Add(r.RoleID);
                    }
                }
                if (basketIds.Length > 1)
                    basketIds = basketIds.Remove(basketIds.Length - 1);


                List<SysUserRole> model = new List<SysUserRole>();
                foreach (string item in listTempBasketNo) {
                    SysUserRole r = new SysUserRole();
                    r.ID = Guid.NewGuid().ToString().Replace("-", "");
                    r.UserID = Department.UserID;
                    r.RoleID = item;
                    model.Add(r);
                }

                bool f = new SysRoleBusiness().SaveSysUserRole(model, Department.UserID, OwnerUser.Instance.CurrentMachine.MachineType.ToString());
                if (f) {
                    MessageBox.Show("用户 “"+Department.EmployeeName+"” 权限更新成功. ", "提示", MessageBoxButton.OK);
                }
                //if (ssBasketDepartBusiness.UpdateBangingBasketDepartmentID(Department.OrganizationID, basketIds, OwnerUser.Instance.CurrentMachine.MachineID))
                //{
                    //更新成功之后需要更新内存
                    foreach (var item in this.dataGridInfo.Items)
                    {
                        //SsBasketDepart basket = item as SsBasketDepart;
                        //if (basket.IsSelect)
                        //{
                        //    SysMemory.Instance.DicBaseketDepartment[basket.BasketID].OrganizationName = Department.OrganizationName;
                        //    SysMemory.Instance.DicBaseketDepartment[basket.BasketID].DepartmentID = Department.OrganizationID;
                        //}
                        //else
                        //{
                        //    SysMemory.Instance.DicBaseketDepartment[basket.BasketID].OrganizationName = "";
                        //    SysMemory.Instance.DicBaseketDepartment[basket.BasketID].DepartmentID = "0";
                        //}
                    }

                    if (OnSuccessAndFailureEvgs != null)
                    {
                        //OnSuccessAndFailureEvgs(SuccessFailureEvgs.Success);
                    }
               // }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("权限更新失败 " + this.ToString(), "提示", MessageBoxButton.OK);
            }
        }

        /// <summary>
        /// 关闭该界面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txtSelect_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void dataGridInfo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //SsBasketDepart item = this.dataGridInfo.SelectedItem as SsBasketDepart;

            //if (item.IsSelect)
            //    item.IsSelect = false;
            //else
            //    item.IsSelect = true;

            //this.dataGridInfo.Items.Refresh();

        }

        private void CheckBox_Click(object sender, RoutedEventArgs e)
        {
            CheckBox cj = sender as CheckBox;
            if (cj.IsChecked == true)
            {
                foreach (var item in this.dataGridInfo.Items)//all
                {
                    MSysRole r = item as MSysRole;

                    if (r.RoleID == cj.Tag.ToString())
                    {
                        r.IsSelect = true;
                        break;
                    }
                }
            }
            else
            {
                foreach (var item in this.dataGridInfo.Items)//all
                {
                    MSysRole r = item as MSysRole;

                    if (r.RoleID == cj.Tag.ToString())
                    {
                        r.IsSelect = false;
                        break;
                    }
                }
            }
            //   this.dataGridInfo.Items.Refresh();

        }


    }
}
