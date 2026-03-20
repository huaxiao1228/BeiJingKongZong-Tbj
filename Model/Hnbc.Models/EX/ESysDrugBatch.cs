using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 批号
    /// </summary>
    [Serializable]
    public class ESysDrugBatch
    {
        public ESysDrugBatch()
        { }
        #region Model
        private string _batchid;
        private string _drugid;
        private string _batchno;
        private DateTime _productiondate;
        private DateTime _availabledate;
        private int _safetyrange;
        private int _packageqty;
        /// <summary>
        /// 批号ID
        /// </summary>
        public string BatchID
        {
            set { _batchid = value; }
            get { return _batchid; }
        }
        /// <summary>
        /// 药品Id
        /// </summary>
        public string DrugID
        {
            set { _drugid = value; }
            get { return _drugid; }
        }
        /// <summary>
        /// 批号
        /// </summary>
        public string BatchNo
        {
            set { _batchno = value; }
            get { return _batchno; }
        }
        /// <summary>
        /// 生产日期
        /// </summary>
        public DateTime ProductionDate
        {
            set { _productiondate = value; }
            get { return _productiondate; }
        }
        /// <summary>
        /// 有效期
        /// </summary>
        public DateTime AvailableDate
        {
            set { _availabledate = value; }
            get { return _availabledate; }
        }
        /// <summary>
        /// 安全期（月为单位有效期-生产日期=月份）
        /// </summary>
        public int SafetyRange
        {
            set { _safetyrange = value; }
            get { return _safetyrange; }
        }
        /// <summary>
        /// 规格（盒装）
        /// </summary>
        public int PackageQty
        {
            set { _packageqty = value; }
            get { return _packageqty; }
        }
        #endregion Model
    }
}
