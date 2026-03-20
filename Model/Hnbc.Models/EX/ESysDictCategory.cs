using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 数据字典模型
    /// </summary>
    [Serializable]
    public class ESysDictCategory
    {
        public ESysDictCategory()
        { }
        #region Model
        private string _categoryid;
        private string _categoryname;
        private string _code;
        /// <summary>
        /// ID
        /// </summary>
        public string CategoryID
        {
            set { _categoryid = value; }
            get { return _categoryid; }
        }
        /// <summary>
        /// 名称描述
        /// </summary>
        public string CategoryName
        {
            set { _categoryname = value; }
            get { return _categoryname; }
        }
        /// <summary>
        /// 代码
        /// </summary>
        public string Code
        {
            set { _code = value; }
            get { return _code; }
        }
        #endregion Model


    }
}
