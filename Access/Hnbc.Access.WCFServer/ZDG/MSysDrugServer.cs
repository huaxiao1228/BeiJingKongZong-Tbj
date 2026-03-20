using Hnbc.Access.IServer.ZDG;
using Hnbc.Access.WCFClientServer.MS200Service;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.WCFClientServer.ZDG
{
    public class MSysDrugServer : IMSysDrug
    {

        public MS200ServiceClient server = new MS200ServiceClient();
        /// <summary>
        /// 获取所有的药品
        /// </summary>
        /// <returns></returns>
        public List<MSysDrug> GetMSysDrugALL()
        {
            try
            {


                return server.GetMSysDrugALL();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return new List<MSysDrug>();
        }

        /// <summary>
        /// 根据药品获取批号
        /// </summary>
        /// <returns></returns>
        public List<MSysDrugBatch> GetMSysDrugBatchByDrugId(string drugId)
        {
            try
            { 
                return server.  GetMSysDrugBatchByDrugId( drugId);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        /// <summary>
        /// 新增批号
        /// </summary>
        /// <param name="drugBatch">批号对象</param>
        /// <returns></returns>
        public bool AddMSysDrugBatch(MSysDrugBatch drugBatch)
        {
            try
            {
                return server.AddMSysDrugBatch(drugBatch);
            }
            catch (Exception )
            {
                
                return true;
            }
        }


    }
}
