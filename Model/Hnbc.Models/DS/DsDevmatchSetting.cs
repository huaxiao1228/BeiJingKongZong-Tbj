using System;
namespace Hnbc.Models
{
    [Serializable]
    //对应贴标机 溶媒参数设置表（贴标延时，感应延时，贴标高度，）
    public class DsDevmatchSetting
    {
        //	药品ID
        public string MenstruumDrugID { get; set; }
        //	溶媒规格和名称（便于开发人员进行规格设置）
        public string MenstruumDrugSpecName { get; set; }
        //	溶媒的排序顺序
        public int BatchSortNum { get; set; }
        //	感应延时
        public string ResponseDelayed { get; set; }
        //	贴标延时
        public string StickLabelDelayed { get; set; }
        //	贴标高度
        public string StickLabelHeight { get; set; }
        //	左边距
        public string PrintingLeft { get; set; }
        //	右边距
        public string PrintingRight { get; set; }
        //	设备类型
        public string MachineID { get; set; }

        public string GuoYaoJuLi { get; set; }
        public string PiDaiSuDu { get; set; }
        public string BaoZhuangCaiZhi { get; set; }
        public string ChuFaWeiJu { get; set; }
        public string FuZhuPanDuan1 { get; set; }
        public string FuZhuPanDuan2 { get; set; }
        public string PanDuanWeiShu { get; set; }


        #region 兼容加入相应的属性
        //药品名称
        public string DrugName { get; set; }
        //药品规格
        public string DrugSpec { get; set; }
        //厂家名称
        public string ProducerName { get; set; }
        public string IsVision { get; set; }
        public string DrugGYZZ { get; set; }
        public string PrintTime { get; set; }
        //旋转角度
        public int RotateAngle { get; set; }
        //视觉亮度值
        public int BrightnessValue { get; set; }
        //缩放值
        public double ZoomValue { get; set; }
        //裁剪左侧值
        public int CutLeft { get; set; }
        //裁剪右侧值
        public int CutRight { get; set; }
        //裁剪上侧值
        public int CutUp { get; set; }
        //裁剪下侧值
        public int CutDown { get; set; }

        #endregion

    }
}
