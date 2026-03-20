using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 取药记录表
    /// </summary>
    [Serializable]
    public partial class ExTakingdrug
    {
        public ExTakingdrug()
        { }
        #region Model
        private string _takingid=Guid.NewGuid().ToString("N");
        private string _opid ="1";
        private string _drawerid;
        private int _takingtype = 1;
        private string _drugid;
        private string _batchid;
        private int _bqty = 0;
        private int _sqty = 0;
        private int _returnqty = 0;
        private int _breakageqty = 0;
        private int _emptyqty = 0;
        private decimal _destroyedqty = 0.000M;
        private DateTime _optime;
        private int _opstatus = 1;
        private string _opuseri = "0";
        private string _opuserii = "0";
        private string _machineid;
        private string _extend1;
        private string _extend2;
        private string _extend3;
        /// <summary>
        /// 取药记录Id
        /// </summary>
        public string TakingId
        {
            set { _takingid = value; }
            get { return _takingid; }
        }
        /// <summary>
        /// 手术Id或者处方Id，后续可能是套餐Id
        /// 如果是应急取药则为1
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
        ///  取药类型 1-应急取药  2-手术取药 3 处方取药 
        ///  与指令类型自定义码CustomType 对应起来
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
        /// 批号Id
        /// </summary>
        public string BatchId
        {
            set { _batchid = value; }
            get { return _batchid; }
        }
        /// <summary>
        /// 盒装数量
        /// </summary>
        public int BQty
        {
            set { _bqty = value; }
            get { return _bqty; }
        }

        /// <summary>
        /// 散装数量
        /// </summary>
        public int SQty
        {
            set { _sqty = value; }
            get { return _sqty; }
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
        /// 空瓶回收数量
        /// </summary>
        public int EmptyQty
        {
            set { _emptyqty = value; }
            get { return _emptyqty; }
        }
        /// <summary>
        /// 销毁量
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
        /// 操作状态
        /// 1.取药,2.生成医嘱,3.空瓶已经提取
        /// </summary>
        public int OpStatus
        {
            set { _opstatus = value; }
            get { return _opstatus; }
        }
        /// <summary>
        /// 用户I
        /// </summary>
        public string OpUserI
        {
            set { _opuseri = value; }
            get { return _opuseri; }
        }
        /// <summary>
        /// 用户II
        /// </summary>
        public string OpUserII
        {
            set { _opuserii = value; }
            get { return _opuserii; }
        }
        /// <summary>
        /// 机器Id
        /// </summary>
        public string MachineId
        {
            set { _machineid = value; }
            get { return _machineid; }
        }
        /// <summary>
        /// 扩展1
        /// </summary>
        public string Extend1
        {
            set { _extend1 = value; }
            get { return _extend1; }
        }
        /// <summary>
        /// 扩展2
        /// </summary>
        public string Extend2
        {
            set { _extend2 = value; }
            get { return _extend2; }
        }
        /// <summary>
        /// 扩展3
        /// </summary>
        public string Extend3
        {
            set { _extend3 = value; }
            get { return _extend3; }
        }
        #endregion Model

    }
}
