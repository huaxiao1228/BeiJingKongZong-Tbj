using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 科室信息
    /// </summary>
    [Serializable]
    public partial class ESysOrganization
    {
        public ESysOrganization()
        { }
        #region Model
        private string _organizationid;
        private string _hisorganizationid;
        private string _organizationname;
        private int _organizationtype;
        private string _paraentid;
        private string _flooraddress;
        private int _sortno;
        private string _orgdesc;
        private bool _isenable = true;
        /// <summary>
        /// 
        /// </summary>
        public string OrganizationID
        {
            set { _organizationid = value; }
            get { return _organizationid; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string HISOrganizationID
        {
            set { _hisorganizationid = value; }
            get { return _hisorganizationid; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string OrganizationName
        {
            set { _organizationname = value; }
            get { return _organizationname; }
        }
        /// <summary>
        /// 
        /// </summary>
        public int OrganizationType
        {
            set { _organizationtype = value; }
            get { return _organizationtype; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string ParaentID
        {
            set { _paraentid = value; }
            get { return _paraentid; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string FloorAddress
        {
            set { _flooraddress = value; }
            get { return _flooraddress; }
        }
        /// <summary>
        /// 
        /// </summary>
        public int SortNO
        {
            set { _sortno = value; }
            get { return _sortno; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string OrgDesc
        {
            set { _orgdesc = value; }
            get { return _orgdesc; }
        }
        /// <summary>
        /// 
        /// </summary>
        public bool IsEnable
        {
            set { _isenable = value; }
            get { return _isenable; }
        }
        #endregion Model

    }
}
