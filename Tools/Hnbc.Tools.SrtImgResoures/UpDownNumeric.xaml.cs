using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Text.RegularExpressions;
namespace Hnbc.Tools.SrtImgResoures
{
    /// <summary>
    /// NumericUpDown.xaml 的交互逻辑
    /// </summary>
    public partial class UpDownNumeric : StackPanel
    {
        public UpDownNumeric()
        {
            InitializeComponent();
            Value = 0;
            MaxNumeric = 1000;
            MinNumeric = 0;
            txtNum.Text = MinNumeric.ToString();
            InitializedtionEvents();
        }
        #region 属性
        /// <summary>
        /// 最大值
        /// </summary>
        public int MaxNumeric { get; set; }
        /// <summary>
        /// 最小值
        /// </summary>
        public int MinNumeric { get; set; }
        /// <summary>
        /// 值
        /// </summary>
        public int Value
        {
            get { return (int)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }
        public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register("Value", typeof(int), typeof(UpDownNumeric),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, new PropertyChangedCallback(OnValueChanged)));
        /// <summary>
        /// 图片文件夹信息更改时
        /// </summary>
        private static void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
        {
            try
            {
                var control = sender as UpDownNumeric;
                int curValue = control.Value;
                if (control.Value < control.MinNumeric) { curValue = control.MinNumeric; }
                else if (control.Value > control.MaxNumeric) { curValue = control.MaxNumeric; }
                if (curValue != control.Value) { control.Value = curValue; }
                control.txtNum.Text = curValue.ToString();
                control.txtNum.SelectionStart = control.txtNum.Text.Length;
            }
            catch (Exception) { }
        }
        #endregion
        #region Events
        /// <summary>
        /// 初始化事件
        /// </summary>
        private void InitializedtionEvents()
        {
            UpNum.Click += OnUpNum;
            DownNum.Click += OnDownNum;
            txtNum.PreviewKeyUp += OnNumKeyUp;
            txtNum.TextChanged += txtNum_TextChanged;
            this.Loaded += OnUpDownLoaded;
        }
        void OnUpDownLoaded(object sender, RoutedEventArgs e)
        {
            txtNum.Text = Value.ToString();
        }
        void txtNum_TextChanged(object sender, TextChangedEventArgs e)
        {
            txtNum.SelectionStart = Value.ToString().Length;
        }
        private void OnNumKeyUp(object sender, KeyEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNum.Text) && !IsNumber(txtNum.Text)) { txtNum.Text = MinNumeric.ToString(); }
            if (!string.IsNullOrEmpty(txtNum.Text) && txtNum.IsFocused && MinNumeric >= 0)
            {
                txtNum.Text = txtNum.Text.Replace("-", "");
                if (string.IsNullOrEmpty(txtNum.Text)) { txtNum.Text = MinNumeric.ToString(); }
                Value = Convert.ToInt32(txtNum.Text.Trim());
            }
        }
        ///<summary>
        ///是否数字字符串
        ///</summary>
        ///<param name="inputData">输入字符串</param>
        ///<returns></returns>
        public static bool IsNumber(string inputData)
        {
            Match m = RegNumber.Match(inputData);
            return m.Success;
        }
        private static Regex RegNumber = new Regex("^[0-9]+$"); //数字字符串
        /// <summary>
        /// 加值
        /// </summary>
        private void OnUpNum(object sender, RoutedEventArgs e)
        {
            Value = Value + 1;
        }
        /// <summary>
        /// 减值
        /// </summary>
        private void OnDownNum(object sender, RoutedEventArgs e)
        {
            Value = Value - 1;
        }
        #endregion
    }
}
