using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Hnbc.DSMain.Common;
using Hnbc.DSMain.GroupModel;
using System;
namespace Hnbc.DSMain
{
    /// <summary>
    /// 大抽屉药盒
    /// </summary>
    public partial class Drawer_dcyh : UserControl, IDrawerControl
    {
        /// <summary>
        /// 药盒点击事件
        /// </summary>
        public event Action<MainDrugGroup, bool> OnClickDrawerEventArgs;
        public event Action<MenstruumGroup> OnClickMenstruumDrawerEventArgs;
        /// <summary>
        /// 药盒当前数据
        /// </summary>
        public Drawer_dcyh()
        {
            InitializeComponent();
        }
        public MainDrugGroup mainDrugGroup { set; get; }
        public MenstruumGroup menstruumGroup { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        /// <param name="drawer"></param>
        public void SetData(MainDrugGroup model,bool isShowName)
        {
            mainDrugGroup = model;
            lb_BacthNo.Content = model.ScheduleName;
            try
            {
                lb_BacthNo.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(model.BatchColor.Replace("System.Windows.Media.Color", "")));
            }
            catch
            {
                lb_BacthNo.Foreground = new SolidColorBrush(Colors.Red);
            }
           
            string kind = string.Empty;
           
            switch (model.Pharmacology)
            {
                case "1":
                    if (isShowName)
                        kind = "["+model.WarkAreaName+"  普]";
                    else
                        kind = "[普]";
                    break;
                case "2":
                    if (isShowName)
                        kind = "[" + model.WarkAreaName + "  抗]";
                    else
                        kind = "[抗]";
                    break;
                case "3":
                    if (isShowName)
                        kind = "[" + model.WarkAreaName + "  化]";
                    else
                        kind = "[化]";
                    break;
                case "4":
                    if (isShowName)
                        kind = "[" + model.WarkAreaName + "  营]";
                    else
                        kind = "[营]";
                    break;
                default:
                    kind = string.Empty;
                    break;

            }
            lb_DrugName.Content = string.Format("{0} {1}", model.DrugName, model.DrugSPEC);
            lb_Count.Content = string.Format("{0}   ({1}) 货位号[{2}] ", kind, model.TotalCountQty, model.ShelfNumber);
            bd_container.DataContext = model;
        }
        public void SetData(MenstruumGroup model)
        {
            menstruumGroup = model;
            lb_BacthNo.Content = model.ScheduleName;
            try
            {
                lb_BacthNo.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(model.BatchColor.Replace("System.Windows.Media.Color", "")));
            }
            catch (Exception ex)
            {
                lb_BacthNo.Foreground = new SolidColorBrush() ;
            }
            string kind = string.Empty;
            switch(model.Pharmacology)
            {
                case "1":
                    kind = "[普]";
                    break;
                case "2":
                    kind = "[抗]";
                    break;
                case "3":
                    kind = "[化]";
                    break;
                case "4":
                    kind = "[营]";
                    break;
                default:
                    kind = string.Empty;
                    break;

            }
            lb_DrugName.Content = string.Format("{0} {1}", model.MenstruumDrugName, model.MenstruumDrugSpec);
            lb_Count.Content = string.Format("{0}   ({1})  ",kind, model.TotalCountQty);
            bd_container.DataContext = model;
        }
        /// <summary>
        /// 点击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bd_container_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            bd_container.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("Chartreuse"));
            var item = sender as Grid;
            //溶媒版本点击事件
            if (OnClickMenstruumDrawerEventArgs != null)
            {
                MenstruumGroup currentdata = item.DataContext as MenstruumGroup;   
                //点击的item
                string thisKey = currentdata.Index;
                //清除
                foreach (Drawer_dcyh dcyh in SysMemory.Instance.MenoryMenstruum.Values)
                {
                    //遍历所有的溶媒数据
                    string Key = dcyh.menstruumGroup.Index;
                    if (Key != thisKey)
                    {
                        //将颜色重置为原来的颜色
                        dcyh.ClearColor();
                    }
                }
                //当前点当前
                if (SysMemory.Instance.ClickIndex == currentdata.Index)
                {
                    return;
                }
                OnClickMenstruumDrawerEventArgs(currentdata);
                SysMemory.Instance.ClickIndex = thisKey;
            }
            //主药版本点击事件
            if (OnClickDrawerEventArgs != null)
            {
                MainDrugGroup currentdata = item.DataContext as MainDrugGroup;
                foreach (Drawer_dcyh dcyh in SysMemory.Instance.MenoryMainDrugs.Values)
                {
                    string Key = string.Format("{0}-{1}", dcyh.mainDrugGroup.DrugId, dcyh.mainDrugGroup.ScheduleId);
                    string thisKey = string.Format("{0}-{1}", currentdata.DrugId, currentdata.ScheduleId);
                    if (Key != thisKey)
                    {
                        dcyh.ClearColor();
                    }
                }
                OnClickDrawerEventArgs(currentdata,false);
            }
        }
        //清除颜色
        public void ClearColor()
        {
            bd_container.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(" #ffd9ecff"));
        }
        //画颜色
        public void PaintColor()
        {
            bd_container.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("Chartreuse"));
        }
    }
}