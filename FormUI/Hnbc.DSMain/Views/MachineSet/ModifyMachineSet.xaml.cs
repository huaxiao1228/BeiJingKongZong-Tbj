using Hnbc.Models;
using System.Windows;
using Hnbc.Tools.Logs;
using Hnbc.Access.BusinessServer;
using System.Windows.Controls;
using Hnbc.DSMain.Common;
using Hnbc.Tools.SrtImgResoures;
namespace Hnbc.DSMain.Views.MachineSet
{
    /// <summary>
    /// ModifyMachineSet.xaml 的交互逻辑
    /// </summary>
    public partial class ModifyMachineSet : Window
    {
        private DsDevmatchSetting _currentData;
        public DsDevmatchSetting CurrentData
        {
            get { return _currentData; }
            set { _currentData = value; }
        }
        MSysDrugBusiness drugbus = new MSysDrugBusiness();
        public ModifyMachineSet(DsDevmatchSetting dsDevMatchSetting)
        {
            InitializeComponent();
            this.Loaded += ModifyMachineSet_Loaded;
            _currentData = dsDevMatchSetting;
        }
        void ModifyMachineSet_Loaded(object sender, RoutedEventArgs e)
        {
            this.txtResponseDelayed.Value = Util.TryInt(CurrentData.ResponseDelayed);
            this.txtStickLabelHeight.Value = Util.TryInt(CurrentData.StickLabelHeight);
            this.txtLabelLeft.Value = Util.TryInt(CurrentData.PrintingLeft);
            this.txtLabelRight.Value = Util.TryInt(CurrentData.PrintingRight);
            this.txtStickLabelDelayed.Value = Util.TryInt(CurrentData.StickLabelDelayed);
            this.txtBatchSortNum.Value = Util.TryInt(CurrentData.BatchSortNum);

            this.txtGuoYao.Text = CurrentData.GuoYaoJuLi;
            this.txtSuDu.Text = CurrentData.PiDaiSuDu;
            selectedName.SelectedIndex = Util.TryInt(CurrentData.BaoZhuangCaiZhi);
            
            ConfigUtil.Instance.PrintTime = CurrentData.PrintTime;
            //this.txtBaoZhuang.Text = CurrentData.BaoZhuangCaiZhi;
            this.txtPanduan1.Text = CurrentData.FuZhuPanDuan1;
            this.txtPanduan2.Text = CurrentData.FuZhuPanDuan2;
            this.txtWeishu.Text = CurrentData.PanDuanWeiShu;
            this.txtChuFa.Text = CurrentData.ChuFaWeiJu;

            int rotateAngle = CurrentData.RotateAngle;
            // 根据角度值选择对应的ComboBoxItem
            foreach (ComboBoxItem item in txtRotateAngle.Items)
            {
                string itemValue = item.Tag.ToString();
                if (itemValue == rotateAngle.ToString())
                {
                    this.txtRotateAngle.SelectedItem = item;
                    break;
                }
            }
            this.txtBrightnessValue.Value = Util.TryInt(CurrentData.BrightnessValue.ToString());
            double zoomValue = Util.TryDouble(CurrentData.ZoomValue.ToString());
            this.txtZoomValue.Value = zoomValue;
            this.txtFZPD.Text = CurrentData.FuZhuPanDuan1;
            this.txtCutLeft.Text = CurrentData.CutLeft.ToString();
            this.txtCutRight.Text = CurrentData.CutRight.ToString();
            this.txtCutUp.Text = CurrentData.CutUp.ToString();
            this.txtCutDown.Text = CurrentData.CutDown.ToString();

            this.chkVison.IsChecked = new bool?(this.CurrentData.IsVision == "1");
            object obj = drugbus.GetDrugGyzz(CurrentData.MenstruumDrugID);
            if (obj != null && !string.IsNullOrEmpty(obj.ToString()))
            {
                this.txtGYZZ.Text = obj.ToString();
            }

            if (this.txtBrightnessValue.Value < -50) this.txtBrightnessValue.Value = -50;
            if (this.txtBrightnessValue.Value > 100) this.txtBrightnessValue.Value = 100;
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // 直接读取 UpDownNumeric 内部文本框的值
            CurrentData.ResponseDelayed = GetUpDownNumericText(txtResponseDelayed);
            CurrentData.StickLabelDelayed = GetUpDownNumericText(txtStickLabelDelayed);
            CurrentData.StickLabelHeight = GetUpDownNumericText(txtStickLabelHeight);
            CurrentData.BatchSortNum = GetUpDownNumericValue(txtBatchSortNum);
            CurrentData.PrintingRight = GetLeftRightNumericText(txtLabelRight);
            CurrentData.PrintTime = GetUpDownNumericText(PrintTime);
            CurrentData.BrightnessValue = GetUpDownNumericValue(txtBrightnessValue);

            double labelLeft = this.txtLabelLeft.Value ?? 71.00;
            CurrentData.PrintingLeft = labelLeft.ToString();

            // 获取 DoubleUpDown 控件的值
            double zoomValue = this.txtZoomValue.Value ?? 1.00;
            CurrentData.ZoomValue = zoomValue;
            CurrentData.FuZhuPanDuan1 = this.txtFZPD.Text;

            // 增加旋转角度的保存逻辑
            if (txtRotateAngle.SelectedItem is ComboBoxItem selectedItem)
            {
                CurrentData.RotateAngle = Util.TryInt(selectedItem.Tag.ToString());
            }
            

            CurrentData.CutLeft = Util.TryInt(this.txtCutLeft.Text.ToString());
            CurrentData.CutRight = Util.TryInt(this.txtCutRight.Text.ToString());
            CurrentData.CutUp = Util.TryInt(this.txtCutUp.Text.ToString());
            CurrentData.CutDown = Util.TryInt(this.txtCutDown.Text.ToString());

            CurrentData.GuoYaoJuLi = this.txtGuoYao.Text;
            CurrentData.PiDaiSuDu = this.txtSuDu.Text;

            CurrentData.BaoZhuangCaiZhi = selectedName.SelectedIndex.ToString();
            //CurrentData.BaoZhuangCaiZhi = this.txtBaoZhuang.Text;
            //CurrentData.FuZhuPanDuan1 = this.txtPanduan1.Text;
            CurrentData.FuZhuPanDuan2 = this.txtPanduan2.Text;
            CurrentData.PanDuanWeiShu = this.txtWeishu.Text;
            CurrentData.ChuFaWeiJu = this.txtChuFa.Text;
            CurrentData.DrugGYZZ = this.txtGYZZ.Text;
            CurrentData.PrintTime = this.PrintTime.Value.ToString();
            ConfigUtil.Instance.PrintTime = this.PrintTime.Value.ToString();

            //保存国药准字
            try
            {

                int IsVision = (bool)this.chkVison.IsChecked ? 1 : 0;
                // CurrentData.MenstruumDrugID
                if (!string.IsNullOrEmpty(txtGYZZ.Text))
                {
                    bool f = drugbus.UpdDrugGyzz(CurrentData.MenstruumDrugID, IsVision, txtGYZZ.Text);
                }
            }
            catch (System.Exception)
            {
            }
            this.DialogResult = true;
            this.Close();
        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
        private void chkIsVision_Click(object sender, RoutedEventArgs e)
        {
            CheckBox box = sender as CheckBox;
            if (box.IsChecked == true)
            {
                this.CurrentData.IsVision = "1";
                this.PrintTime.Value = 10;
            }
            else
            {
                this.CurrentData.IsVision = "0";
                this.PrintTime.Value = 500;
            }
        }

        private string GetUpDownNumericText(UpDownNumeric control)
        {
            // 通过查找名称来获取内部 TextBox
            var textBox = control.FindName("txtNum") as TextBox;
            if (textBox != null && !string.IsNullOrEmpty(textBox.Text))
            {
                return textBox.Text;
            }
            return control.Value.ToString();
        }

        private string GetLeftRightNumericText(LeftRightNumeric control)
        {
            // 通过查找名称来获取内部 TextBox
            var textBox = control.FindName("txtNum") as TextBox;
            if (textBox != null && !string.IsNullOrEmpty(textBox.Text))
            {
                return textBox.Text;
            }
            return control.Value.ToString();
        }

        // 从 UpDownNumeric 控件的内部 TextBox 获取整数值
        private int GetUpDownNumericValue(UpDownNumeric control)
        {
            string text = GetUpDownNumericText(control);
            int value;
            if (int.TryParse(text, out value))
            {
                return value;
            }
            return control.Value;
        }
    }
}
