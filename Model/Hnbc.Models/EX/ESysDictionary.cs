using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 数据字典类型
    /// </summary>
    [Serializable]
    public class ESysDictionary
    {
        public ESysDictionary()
        { }
        #region Model
        private string _dictionaryid;
        private string _categoryid;
        private string _dictionarykey;
        private string _dictionaryvalue;
        private string _remark;
        private bool _isenable = false;
        /// <summary>
        /// Id
        /// </summary>
        public string DictionaryID
        {
            set { _dictionaryid = value; }
            get { return _dictionaryid; }
        }
        /// <summary>
        /// 父Id
        /// </summary>
        public string CategoryID
        {
            set { _categoryid = value; }
            get { return _categoryid; }
        }
        /// <summary>
        /// 子ID
        /// </summary>
        public string DictionaryKey
        {
            set { _dictionarykey = value; }
            get { return _dictionarykey; }
        }
        /// <summary>
        /// 值
        /// </summary>
        public string DictionaryValue
        {
            set { _dictionaryvalue = value; }
            get { return _dictionaryvalue; }
        }
        #endregion Model

    }
}
