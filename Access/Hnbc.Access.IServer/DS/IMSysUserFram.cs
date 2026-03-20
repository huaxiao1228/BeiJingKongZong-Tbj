using Hnbc.Models;
using System;
using System.Collections.Generic;
namespace Hnbc.Access.IServer
{
    /// <summary>
    /// New 小柜软件
    /// 登录，用户、菜单 、视频信息基本的接口
    /// </summary>
    public interface IMSysUserFram
    {
        /// <summary>
        /// 获取所有登录用户信息。
        /// </summary>
        /// <returns></returns>
        List<MSysFramUser> GetSysFramUserList(string machineId);
        /// <summary>
        /// 获取菜单信息
        /// </summary>
        /// <param name="roleId">角色Id，在登录之后获取</param>
        /// <param name="machineType"></param>
        /// <returns></returns>
        List<MSysFramRoleMenu> GetMenuByUserId(string userId, string machineType);
        /// <summary>
        /// 通过本地配置文件的机器Id，获取产品表，得知产品类型
        /// 在登录之前获取。
        /// </summary>
        /// <param name="machineId">本地读取的机器Id</param>
        /// <returns></returns>
        MSysMachine GetSysMachine(string machineId);
        /// <summary>
        /// 获取当前时间段内所有医嘱包含的科室
        /// </summary>
        /// <param name="startDate"></param>
        /// <returns></returns>
        List<MSysOrganization> GetPresOrganization(DateTime startDate);
        /// <summary>
        /// <summary>
        /// 获取医院信息
        /// </summary>
        /// <returns></returns>
        MSysOrganization GetSysOrganization();
        /// <summary>
        /// 获取所有的信息科室
        /// </summary>
        /// <returns></returns>
         List<MSysOrganization> GetALLSysOrganization();
        /// <summary>
        /// 获取数据字典，登录的时候全部获取，当内层用
        /// </summary>
        /// <returns></returns>
        Dictionary<string, Dictionary<string, MSysDictionary>> GetMSysDictionary();
        /// <summary>
        /// 获取用指纹详细信息
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        MSysEmployeeDetail GetSysEmployeeDetail(string employeeId);
        /// <summary>
        /// 是否存在记录
        /// </summary>
        /// <param name="EmployeeID"></param>
        /// <returns></returns>
        bool ExistsEmployeeDetail(string EmployeeID);
        /// <summary>
        /// 新增指纹
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        bool AddMsSysEmployeeDetail(MSysEmployeeDetail model);
        /// <summary>
        /// 更新指纹信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        bool UpdateMsSysEmployeeDetail(MSysEmployeeDetail model);
        /// <summary>
        /// 获取系统配置参数
        /// </summary>
        /// <returns></returns>
        Dictionary<string, string> GetSysConfingDictionary();
        /// <summary>
        /// 通过用户获取数据权限
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        List<MSysDataPermission> GetListMSysDataPermissionByUserId(string userId);
        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>
        bool UpdateUserPwd(string userId, string pwd);
        /// <summary>
        /// 获取系统时间
        /// </summary>
        /// <returns></returns>
        DateTime GetSysMySqlTime();

        bool AddSysUser(MSysFramUser model);
        bool UpdateSysUser(MSysFramUser model);
        /// <summary>
        /// 删除账号，不删除用户
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        bool DeleteSysUser(MSysFramUser model);
        //添加
        bool AddSysUserAndEmployee(MSysFramUser model);
        //刷新摄像头
        bool InsertCaptureDevice(MSysCaptureDevice model);
    
    }
}
