using Hnbc.Access.IServer;
using Hnbc.Models;
using Hnbc.Tools.Analy;
using System;
using System.Collections.Generic;
namespace Hnbc.Access.BusinessServer
{
    /// <summary>
    /// 此类主要用于小柜，登录
    /// 视频 菜单 机器 用户 科室信息的读取或写入
    /// </summary>
    public class MSysDrugBusiness : Business
    {
        public IMSysDrug server = null;
        public MSysDrugBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("MSysDrugServer")) as IMSysDrug;
        }
        
        /// <summary>
        /// 修密码
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>
        public bool UpdDrugGyzz(string drugID,int IsVision, string gyzz)
        {
            try
            {
                return server.UpdDrugGyzz(drugID,IsVision, gyzz);
            }
            catch (Exception ex)
            {
                return false;
                throw ex;
            }
        }

        public object GetDrugGyzz(string DrugID)
        {
            try
            {
                return server.GetDrugGyzz(DrugID);
            }
            catch (Exception ex)
            {
                return null;
                //throw ex;
            }
        }
       
    }
}
