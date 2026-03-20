using System;
namespace Hnbc.Models
{
    ///<summary>
    ///数据权限
    ///</summary>
     [Serializable]
    public class MSysDataPermission
    {
        ///<summary>
        ///Id
        ///</summary>
        public string Id { set; get; }
        ///<summary>
        ///权限类型
        ///</summary>
        public string PermissionType { set; get; }
        ///<summary>
        ///用户Id
        ///</summary>
        public string UserID { set; get; }
        ///<summary>
        ///权限值 如果权限PermissionType =1，则为科室Id，如果PermissionType =2 则为机器Id
        ///</summary>
        public string PermissionValue { set; get; }
    }
}
