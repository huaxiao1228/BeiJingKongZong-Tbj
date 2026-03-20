using Hnbc.Access.BusinessServer;
using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using Hnbc.Tools.Analy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.EX
{
    /// <summary>
    /// 此类主要用于小柜，登录
    /// 视频 菜单 机器 用户 科室信息的读取或写入
    /// </summary>
    public class ESysUserFramBusiness : Business
    {

        public IESysUserFram server = null;
        public ESysUserFramBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("EX.ESysUserFramServer")) as IESysUserFram;
        }
        /// <summary>
        /// 获取菜单信息
        /// </summary>
        /// <param name="userId">用户登录Id</param>
        /// <param name="machineType">产品类型</param>
        /// <returns></returns>
        public List<ESysFramRoleMenu> GetMenuByUserId(string userId, string machineType)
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
        /// 获取机器信息
        /// </summary>
        /// <param name="machineNo">机器编号</param>
        /// <returns></returns>
        public ESysMachine GetSysMachine(string machineNo)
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
        /// 获取小柜所有的用户信息
        /// </summary>
        /// <param name="machineId">机器Id</param>
        /// <returns></returns>
        public BindingListView<ESysFramUser> GetSysFramUserList(string machineId)
        {
            try
            {
                List<ESysFramUser> listSysUser = server.GetSysFramUserList(machineId);
                BindingListView<ESysFramUser> listBindUser = new BindingListView<ESysFramUser>();
                foreach (var item in listSysUser)
                {
                    listBindUser.Add(item);
                }
                return listBindUser;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取医院信息根节点
        /// </summary>
        /// <returns></returns>
        public ESysOrganization GetSysOrganization()
        {
            try
            {
                return server.GetSysOrganization();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 写入视频记录
        /// </summary>
        /// <param name="sysVideo">视频记录对象</param>
        public void AddSysVideo(ESysVideo sysVideo)
        {
            try
            {
                server.AddSysVideo(sysVideo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取字典
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, Dictionary<string, ESysDictionary>> GetMSysDictionary()
        {
            return server.GetMSysDictionary();
        }

        public ESysEmployeeDetail GetSysEmployeeDetail(string employeeId)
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

        public bool AddExSysEmployeeDetail(ESysEmployeeDetail model)
        {
            try
            {
                return server.AddExSysEmployeeDetail(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

         
        public bool UpdateMsSysEmployeeDetail(ESysEmployeeDetail model)
        {
              try
            {
                return server.UpdateExSysEmployeeDetail(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
