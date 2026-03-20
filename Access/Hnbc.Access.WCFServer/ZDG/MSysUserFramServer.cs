using Hnbc.Access.IServer.ZDG;
using Hnbc.Access.WCFClientServer.MS200Service;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.WCFClientServer.ZDG
{
    public class MSysUserFramServer : IMSysUserFram
    {
        public MS200ServiceClient server = new MS200ServiceClient();

        /// <summary>
        /// 可能需要需要指纹登录，所以上面的函数可能用不上了
        /// 将所有的登录用户信息全部读取出来。放入内存，用于匹配指纹
        /// </summary>
        /// <returns></returns>
        public List<MSysFramUser> GetSysFramUserList(string machineId)
        {
            try
            {
                return server.GetSysFramUserList(machineId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        /// <summary>
        /// 登录之后通过 角色Id和产品Id来获取 主菜单
        /// </summary>
        /// <param name="parentId"></param>
        /// <returns></returns>
        public List<MSysFramRoleMenu> GetMenuByUserId(string userId, string machineType)
        {
            try
            {
                return server.GetMenuByUserId(userId, machineType);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取产品类型
        /// </summary>
        /// <param name="machineId"></param>
        /// <returns></returns>
        public MSysMachine GetSysMachine(string machineNo)
        {
           
            try
            {
                return server.GetSysMachine(machineNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        /// <summary>
        /// 新增视屏数据
        /// </summary>
        /// <param name="sysVideo"></param>
        /// <returns></returns>
        public Boolean AddSysVideo(MSysVideo sysVideo)
        {
            try
            {
                return server.AddSysVideo(sysVideo);
            }
            catch (Exception ex)
            {
                
                throw ex ;
            }
        }

        public Boolean UpdateSysVideo(MSysVideo sysVideo)
        {
            try
            {
                return  server.UpdateSysVideo(sysVideo);
                
            }
            catch (Exception ex)
            {
                
                throw ex;
            }
 
        }

        /// <summary>
        /// 获取医院信息
        /// </summary>
        /// <returns></returns>
        public MSysOrganization GetSysOrganization()
        {
           
            try
            {
                return server.GetSysOrganization();
            }
            catch (Exception ex)
            {
                return new MSysOrganization();
            }
        }


        public List<MSysOrganization> GetALLSysOrganization()
        {
          
            try
            {
                return server.GetALLSysOrganization();
            }
            catch (Exception ex)
            {
                return new List<MSysOrganization>();
            }
        }

        /// <summary>
        /// 获取字典信息
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, Dictionary<string, MSysDictionary>> GetMSysDictionary()
        {
            try
            {
                return server.  GetMSysDictionary();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        public MSysEmployeeDetail GetSysEmployeeDetail(string employeeId)
        {
            try
            {
                return server.GetSysEmployeeDetail(employeeId);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        /// <summary>
        /// 新增指纹信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddMsSysEmployeeDetail(MSysEmployeeDetail model)
        {
            try
            {
                return server.AddMsSysEmployeeDetail(model);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public bool UpdateMsSysEmployeeDetail(MSysEmployeeDetail model)
        { 

            try
            {
                return server.UpdateMsSysEmployeeDetail(model);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// 获取系统参数字典，主要用
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetSysConfingDictionary()
        {
            try
            {
                return server.GetSysConfingDictionary();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        /// <summary>
        /// 通过用户获取数据权限列表
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<MSysDataPermission> GetListMSysDataPermissionByUserId(string userId)
        {
           
            try
            {
              return server .GetListMSysDataPermissionByUserId( userId);
            }
            catch (Exception ex)
            {
                //如果数据权限报错，则直接返回空list
                return null;
            }
        }

    }
}
