using System;
namespace Hnbc.Models
{
    [Serializable]
    //医嘱处方表
    public class DsPrescription
    {
        #region 最新子表必须属性
        //处方的唯一编号
        public string PrescriptionID { get; set; }
        //住院号
        public string ReceiptID { get; set; }
        //医生ID
        public string DoctorID { get; set; }
        //生成时间
        public DateTime CreateTime { get; set; }
        //用药时间
        public DateTime FinishTime { get; set; }
        //诊断症状
        public string Diagnostic { get; set; }
        //长期临时医嘱
        public string Standingorder { get; set; }
        //床号
        public string BedNo { get; set; }
        //病区ID
        public string WarkAreaID { get; set; }
        //病区名称
        public string WarkAreaName { get; set; }
        public string Printnums { get; set; }
        public string PrintNumsAll { get; set; }
        public string Nos { get; set; }
        public string AllNos { get; set; }
        public int AllQty { get; set; }
        //科室ID
        public string OrganizationID { get; set; }
        //执行科室ID
        public string ExecuteOrganizationID { get; set; }
        //医嘱类型
        public string PrescriptionType { get; set; }
        //处方状态
        public string State { get; set; }
        //判断处方是否空包
        public string IsEmptypacket { get; set; }
        //静配输液批次ID
        public string ScheduleID { get; set; }
        //HIS静配输液批次名称
        public string ScheduleName { get; set; }
        //二维码或条码信息
        public string LabelBarCode { get; set; }
        //输液类型
        public string DrugSpecies { get; set; }
        //处方频次
        public string Frequency { get; set; }
        //审方人ID
        public string TrialPersonID { get; set; }
        //排药人ID
        public string DrugEjectorID { get; set; }
        //核对人ID
        public string DisAdjustID { get; set; }
        //配置人（冲配人）ID
        public string DisConfigID { get; set; }
        //复核人ID
        public string DisReviewID { get; set; }

        //审方人ID
        public string TrialPersonName { get; set; }
        //排药人ID
        public string DrugEjectorName { get; set; }
        //核对人ID
        public string DisAdjustName { get; set; }
        //配置人（冲配人）ID
        public string DisConfigName { get; set; }
        //复核人ID
        public string DisReviewName { get; set; }
        //修改时间
        public string RefreshTime { get; set; }
        //病人ID
        public string PatientID { get; set; }
        //住院号
        public string PatientNo { get; set; }
        //姓名
        public string PatientName { get; set; }
        //病人年龄
        public string PatientAge { get; set; }
        //病人性别
        public string PatientSex { get; set; }
        //出生年月
        public string PatientBirthday { get; set; }
        //总输液量
        public string SumLiquidQuality { get; set; }
        //输液量等级标识
        public string LiquidStandard { get; set; }
        //Pivas打印顺序
        public string PivasPrintNum { get; set; }
        //药品属性
        public string DrugAttribute { get; set; }
        //备注
        public string Remark { get; set; }
        //预留1
        public string Extended1 { get; set; }
        //预留2
        public string Extended2 { get; set; }
        //预留3
        public string Extended3 { get; set; }
        //预留4
        public string Extended4 { get; set; }
        //预留5
        public string Extended5 { get; set; }
        //预留6
        public string Extended6 { get; set; }

       
        //主药名称
        public string MainDrugName { get; set; }
        //主药数量
        public double MainDrugCount { get; set; }
        //处方状态 （默认状态是0 贴标完成为2）
        public string PrescriptionStatus { get; set; }
        //处方药理分类
        public string Pharmacology { get; set; }
        //人员姓名
        public string EmployeeName { get; set; }
        //科室名称
        public string OrganizationName { get; set; }
        //打印编号
        public int  PrintNum { get; set; }
        //打印时间
        public string PrintDateTime { get; set; }
        //批次颜色
        public string BatchColor { get; set; }
        //打印用户名称
        public string PrintUserName { get; set; }
        //溶媒排序
        public string BatchSortNum { get; set; }
        //旋转角度
        public int RotateAngle { get; set; }
        //亮度值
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
        //贴标完成数量
        public int LabelCompleteQty { get; set; }


        public string Doctor { get; set; }
        public string Pharmacist { get; set; }
        public string Tqr { get; set; }
        public string pyr { get; set; }
        public string pyhdr { get; set; }
        public string cpr { get; set; }
        public string fhr { get; set; }
        public string is_new { get; set; }
        public string TsMsg { get; set; }
        public string UsedMachineID { get; set; }
        public string useStatues { get; set; }

        #endregion
        #region  兼容以前需要添加的属性(深圳儿童医院，宿迁人民，孝感中心，郑大附院，阳江医院，昆明儿童)
        //每天服用几次
        public string UseTime { get; set; }
        //每次服用数量
        public string UseQty { get; set; }
        //服用方法
        public string Usage { get; set; }
        //输液批次序号
        public string ScheduleSort { get; set; }
        //错误状态码
        public string StatusError { get; set; }
        //执行时间\频率
        public string PerformFreq { get; set; }
        //数量
        public int Qty { get; set; }
        //配药台号配药间 如：3号配药间
        public string DispensingRoom { get; set; }
        /// <summary>
        /// 是否补打
        /// </summary>
        public string IsHistory { get; set; }
        #endregion
    }
}
