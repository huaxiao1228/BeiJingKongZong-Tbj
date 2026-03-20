using Hnbc.Access.IServer.ZDG;
using Hnbc.Access.WCFClientServer.MS200Service;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.WCFClientServer.ZDG
{
    public class MsPackageServer : IMsPackage
    {
        public MS200ServiceClient server = new MS200ServiceClient();
        /// <summary>
        /// 获取套餐信息
        /// </summary>
        /// <returns></returns>
        public List<MsPackage> GetMsPackageList()
        {
            List<MsPackage> list = new List<MsPackage>();
            try
            {
                return server.GetMsPackageList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 新增套餐
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddUpDateMsPackage(MsPackage model)
        {
            try
            {
                return server.AddUpDateMsPackage(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 删除套餐
        /// </summary>
        /// <param name="packId"></param>
        /// <returns></returns>
        public bool DeleteMsPackage(string packId)
        {
            try
            {
                return server. DeleteMsPackage(packId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 删除详细套餐
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public bool DeleteMsPackageDetaile(string Id)
        {
            try
            {
                return server.DeleteMsPackageDetaile(Id) ;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
