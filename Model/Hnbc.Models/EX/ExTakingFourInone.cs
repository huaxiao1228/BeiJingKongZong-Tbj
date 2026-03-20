using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 退药
    /// 报损
    /// 回收
    /// 销毁
    /// Back、Recycl、Break、Destroye
    /// 简称为四合一对象
    /// </summary>
    [Serializable]
    public partial class ExTakingFourInone
    {
        public ExTakingFourInone()
        { }
        #region Model
        private string _takingid;
        private string _opid;
        private string _drawerid;
        private int _takingtype = 1;
        private string _drugid;
        private string _batchid;
        
        private int _qty = 0;
        private int _returnqty = 0;
        private int _breakageqty = 0;
        private int _emptyqty = 0;
        private decimal _destroyedqty = 0.000M;
        private DateTime _optime;
        private int _opstatus = 1;
        private string _opuseri = "0";
        private string _opuserii = "0";
        private string _machineid;
        private string _drawerpos;
        private string _frameid;
        private int _drawertype = 4;
        private string _drawerbatchid;
        private string _drugname;
        private string _drugspec;
        private int _drugtype = 1;
        private string _operationname;
        private string _patientid;
        private string _patientname;
        private int _patientage;
        private string _patientsex;
        /// <summary>
        /// 取药记录Id
        /// </summary>
        public string TakingId
        {
            set { _takingid = value; }
            get { return _takingid; }
        }
        /// <summary>
        /// 处方和手术Id
        /// </summary>
        public string OPID
        {
            set { _opid = value; }
            get { return _opid; }
        }
        /// <summary>
        /// 药盒Id
        /// </summary>
        public string DrawerId
        {
            set { _drawerid = value; }
            get { return _drawerid; }
        }
        /// <summary>
        /// 取药类型
        /// 1、应急取药
        /// 2、手术取药
        /// 3、处方取药
        /// </summary>
        public int TakingType
        {
            set { _takingtype = value; }
            get { return _takingtype; }
        }
        /// <summary>
        /// 药盒Id
        /// </summary>
        public string DrugId
        {
            set { _drugid = value; }
            get { return _drugid; }
        }
        /// <summary>
        /// 取药时药品批号
        /// </summary>
        public string BatchId
        {
            set { _batchid = value; }
            get { return _batchid; }
        }
        /// <summary>
        /// 取药批号
        /// </summary>
        public string BatchNo { set; get; }

        /// <summary>
        /// 实际取药数量
        /// </summary>
        public int ActualQty { set; get; }
        /// <summary>
        /// 取药数量
        /// </summary>
        public int Qty
        {
            set { _qty = value; }
            get { return _qty; }
        }
        /// <summary>
        /// 退药数量
        /// </summary>
        public int ReturnQty
        {
            set { _returnqty = value; }
            get { return _returnqty; }
        }
        /// <summary>
        /// 报损数量
        /// </summary>
        public int BreakageQty
        {
            set { _breakageqty = value; }
            get { return _breakageqty; }
        }
        /// <summary>
        /// 空瓶数量
        /// </summary>
        public int EmptyQty
        {
            set { _emptyqty = value; }
            get { return _emptyqty; }
        }
        /// <summary>
        /// 销毁数量
        /// </summary>
        public decimal DestroyedQty
        {
            set { _destroyedqty = value; }
            get { return _destroyedqty; }
        }
        /// <summary>
        /// 取药时间
        /// </summary>
        public DateTime OpTime
        {
            set { _optime = value; }
            get { return _optime; }
        }
        /// <summary>
        /// 取药状态
        /// 1.取药,2.生成医嘱,3.空瓶已经提取
        /// </summary>
        public int OpStatus
        {
            set { _opstatus = value; }
            get { return _opstatus; }
        }
        /// <summary>
        /// 取药第一用户人
        /// </summary>
        public string OpUserI
        {
            set { _opuseri = value; }
            get { return _opuseri; }
        }
        /// <summary>
        /// 取药第二用户人
        /// </summary>
        public string OpUserII
        {
            set { _opuserii = value; }
            get { return _opuserii; }
        }
        /// <summary>
        /// 第一用户
        /// </summary>
        public string EmployeeNameI { set; get; }
        /// <summary>
        /// 第二用户
        /// </summary>
        public string EmployeeNameII { set; get; }
        /// <summary>
        /// 机器号码
        /// </summary>
        public string MachineId
        {
            set { _machineid = value; }
            get { return _machineid; }
        }
        /// <summary>
        /// 坐标Y
        /// </summary>
        public string DrawerPos
        {
            set { _drawerpos = value; }
            get { return _drawerpos; }
        }
        /// <summary>
        /// 坐标X
        /// </summary>
        public string FrameID
        {
            set { _frameid = value; }
            get { return _frameid; }
        }
        /// <summary>
        /// 药盒类型
        /// </summary>
        public int DrawerType
        {
            set { _drawertype = value; }
            get { return _drawertype; }
        }
        /// <summary>
        /// 药盒当前批号
        /// </summary>
        public string DrawerBatchID
        {
            set { _drawerbatchid = value; }
            get { return _drawerbatchid; }
        }
        /// <summary>
        /// 药品名称
        /// </summary>
        public string DrugName
        {
            set { _drugname = value; }
            get { return _drugname; }
        }
        /// <summary>
        /// 药品规格
        /// </summary>
        public string DrugSPEC
        {
            set { _drugspec = value; }
            get { return _drugspec; }
        }
        /// <summary>
        /// 药品类型
        /// 1、管控
        /// 2、普通药品
        /// </summary>
        public int DrugType
        {
            set { _drugtype = value; }
            get { return _drugtype; }
        }
        /// <summary>
        /// 名称(手术)
        /// </summary>
        public string OperationName
        {
            set { _operationname = value; }
            get { return _operationname; }
        }
        /// <summary>
        /// 病人Id
        /// </summary>
        public string PatientID
        {
            set { _patientid = value; }
            get { return _patientid; }
        }
        /// <summary>
        /// 病人姓名
        /// </summary>
        public string PatientName
        {
            set { _patientname = value; }
            get { return _patientname; }
        }
        /// <summary>
        /// 年龄
        /// </summary>
        public int PatientAge
        {
            set { _patientage = value; }
            get { return _patientage; }
        }
        /// <summary>
        /// 性别
        /// </summary>
        public string PatientSex
        {
            set { _patientsex = value; }
            get 
            {
                if (_patientsex == "1")
                    return "男";
                else
                    return "女";
                return _patientsex; 
            }
        }
        #endregion Model

       
        /// <summary>
        /// 当前上架的药品
        /// </summary>
        public string DrawerDrugId { get; set; }

        public string Position { get; set; }

        /// <summary>
        /// 流水标志（主要用于回收层使用，通过这个值查询哪一条数据）
        /// </summary>
        public byte IndexNo { set; get; }

        public int PackageQty { get; set; }

        public int TotalQuality { get; set; }

        public int BQty { get; set; }

        public int SQty { get; set; }
    }

}
