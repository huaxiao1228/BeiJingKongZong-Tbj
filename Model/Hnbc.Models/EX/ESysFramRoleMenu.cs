using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{
    /// <summary>
    /// 菜单类
    /// </summary>
    [Serializable]
    public partial class ESysFramRoleMenu
    {
        public ESysFramRoleMenu()
        { }
        #region Model
        private string _userid;
        private string _roleid;
        private string _rolename;
        private int _rolelevel;
        private int _roletype;
        private string _roledescription;
        private string _menuid;
        private int _sortno;
        private string _linkurl;
        private string _menuname;
        private int _menutype;
        private string _parentid;
        private string _menudescription;

        private string imageName;

        public string IconName
        {
            get { return imageName; }
            set { imageName = value; }
        }

        private string weight;
        /// <summary>
        /// 权重
        /// </summary>
        public string Weight
        {
            get { return weight; }
            set { weight = value; }
        }
        /// <summary>
        /// 用户Id
        /// </summary>
        public string UserID
        {
            set { _userid = value; }
            get { return _userid; }
        }
        /// <summary>
        /// 角色Id
        /// </summary>
        public string RoleID
        {
            set { _roleid = value; }
            get { return _roleid; }
        }
        /// <summary>
        /// 角色名称
        /// </summary>
        public string RoleName
        {
            set { _rolename = value; }
            get { return _rolename; }
        }
        /// <summary>
        /// 角色等级
        /// </summary>
        public int RoleLevel
        {
            set { _rolelevel = value; }
            get { return _rolelevel; }
        }
        /// <summary>
        /// 角色类型(我没看懂数据设计此干啥的)
        /// </summary>
        public int RoleType
        {
            set { _roletype = value; }
            get { return _roletype; }
        }
        /// <summary>
        /// 角色描述
        /// </summary>
        public string RoleDescription
        {
            set { _roledescription = value; }
            get { return _roledescription; }
        }
        /// <summary>
        /// 菜单Id
        /// </summary>
        public string MenuID
        {
            set { _menuid = value; }
            get { return _menuid; }
        }
        /// <summary>
        /// 排序规则
        /// </summary>
        public int SortNO
        {
            set { _sortno = value; }
            get { return _sortno; }
        }
        /// <summary>
        /// 地址或者名称
        /// </summary>
        public string LinkURL
        {
            set { _linkurl = value; }
            get { return _linkurl; }
        }
        /// <summary>
        /// 菜单名称
        /// </summary>
        public string MenuName
        {
            set { _menuname = value; }
            get { return _menuname; }
        }
        /// <summary>
        /// 菜单类型(1 、按钮 , 2 、选项框  3、文本框 )
        /// </summary>
        public int MenuType
        {
            set { _menutype = value; }
            get { return _menutype; }
        }
        /// <summary>
        /// 父类Id，顶级菜单为 产品Id 1、耗材柜  2、 大柜 3、小柜 
        /// </summary>
        public string ParentID
        {
            set { _parentid = value; }
            get { return _parentid; }
        }
        /// <summary>
        /// 菜单描述
        /// </summary>
        public string MenuDescription
        {
            set { _menudescription = value; }
            get { return _menudescription; }
        }

        #endregion Model

    }
}
