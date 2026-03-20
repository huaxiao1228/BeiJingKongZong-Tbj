using Hnbc.Access.BusinessServer;
using Hnbc.Access.BusinessServer.DS;
using Hnbc.DSMain.Common;
using Hnbc.DSMain.Controls;
using Hnbc.DSMain.Print;
using Hnbc.DSMain.ViewsHandle;
using Hnbc.Models;
using Hnbc.Models.DS;
using Hnbc.Protocol.SerialCode;
using Hnbc.Protocol.SerialCode.DS;
using Hnbc.Tools.Analy;
using Hnbc.Tools.Logs;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Hnbc.DSMain.Controls
{
    /// <summary>
    /// ChooseEmployee.xaml 的交互逻辑
    /// </summary>
    public partial class ChooseEmployee : Window
    {
        List<string> name1 = new List<string>();
        List<string> name2 = new List<string>();
        public ChooseEmployee()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            List<MSysFramUser> list = new MSysEmployeeBusiness().GetSysFramUserList(OwnerUser.Instance.CurrentLoginUser.OrganizationID);
            this.cbbName1.ItemsSource = list;
            this.cbbname2.ItemsSource = list;
            if (!string.IsNullOrEmpty(SysMemory.Instance.DisAdjustName))
            {
                this.cbbname2.Text = SysMemory.Instance.DisAdjustName;
                string[] names2 = SysMemory.Instance.DisAdjustName.Split(',');
                foreach(var v in names2)
                {
                    name2.Add(v);
                }
            }
            if (!string.IsNullOrEmpty(SysMemory.Instance.DrugEjectorName))
            {
                this.cbbName1.Text = SysMemory.Instance.DrugEjectorName;
                string[] names1 = SysMemory.Instance.DrugEjectorName.Split(',');
                foreach (var v in names1)
                {
                    name1.Add(v);
                }
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if(name1.Count <=0 || name2.Count <=0)
            {
                MessageBox.Show("请选择排药人和核对人！");
            }
            else
            {
               
                string DisAdjustName = string.Empty;
                foreach (var v in name2)
                {
                    DisAdjustName += v+",";

                }
                SysMemory.Instance.DisAdjustName = DisAdjustName.Remove(DisAdjustName.Length - 1);
                string DrugEjectorName = string.Empty;
                foreach (var v in name1)
                {
                    DrugEjectorName += v+",";

                }
                SysMemory.Instance.DrugEjectorName = DrugEjectorName.Remove(DrugEjectorName.Length - 1); ;
                this.DialogResult = true;
            }
            
        }
        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox cbs = sender as CheckBox;
            MSysFramUser temp = cbs.Tag as MSysFramUser;
            if (cbs.IsChecked == true)
            {
                if (!name1.Contains(temp.EmployeeName))
                    name1.Add(temp.EmployeeName);
            }
            else if (cbs.IsChecked == false)
            {

                if (name1.Contains(temp.EmployeeName))
                    name1.Remove(temp.EmployeeName);
            }
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckBox cbs = sender as CheckBox;
            MSysFramUser temp = cbs.Tag as MSysFramUser;

            if (cbs.IsChecked == true)
            {
                if (!name1.Contains(temp.EmployeeName))
                    name1.Add(temp.EmployeeName);
            }
            else if (cbs.IsChecked == false)
            {

                if (name1.Contains(temp.EmployeeName))
                    name1.Remove(temp.EmployeeName);
            }
        }

        private void cbbName1_DropDownClosed(object sender, EventArgs e)
        {
          
            this.cbbName1.Text = string.Empty;
        
            foreach (var item in name1)
            {
                this.cbbName1.Text += item + ",";
            }
        }

        private void cbbname2_DropDownClosed(object sender, EventArgs e)
        {
            this.cbbname2.Text = string.Empty;
            foreach (var item in name2)
            {
                this.cbbname2.Text += item + ",";
            }
        }

        private void CheckBox_Checked_1(object sender, RoutedEventArgs e)
        {
            CheckBox cbs = sender as CheckBox;
            MSysFramUser temp = cbs.Tag as MSysFramUser;
            if (cbs.IsChecked == true)
            {
                if (!name2.Contains(temp.EmployeeName))
                    name2.Add(temp.EmployeeName);
            }
            else if (cbs.IsChecked == false)
            {

                if (name2.Contains(temp.EmployeeName))
                    name2.Remove(temp.EmployeeName);
            }
        }

        private void CheckBox_Unchecked_1(object sender, RoutedEventArgs e)
        {
            CheckBox cbs = sender as CheckBox;
            MSysFramUser temp = cbs.Tag as MSysFramUser;
            if (cbs.IsChecked == true)
            {
                if (!name2.Contains(temp.EmployeeName))
                    name2.Add(temp.EmployeeName);
            }
            else if (cbs.IsChecked == false)
            {

                if (name2.Contains(temp.EmployeeName))
                    name2.Remove(temp.EmployeeName);
            }
        }

        private void BtnCancle_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void btnClear1_Click(object sender, RoutedEventArgs e)
        {
            this.cbbName1.Text = "";
            name1.Clear();
            SysMemory.Instance.DisAdjustName = string.Empty;

        }

        private void btnClear2_Click(object sender, RoutedEventArgs e)
        {
            this.cbbname2.Text = "";
            name2.Clear();
            SysMemory.Instance.DrugEjectorName = string.Empty;
        }
    }
}
