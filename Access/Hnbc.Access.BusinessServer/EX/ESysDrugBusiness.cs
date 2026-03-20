using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.EX
{
    public class ESysDrugBusiness : Business
    {

        IESysDrug server = null;
        public ESysDrugBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("EX.ESysDrugServer")) as IESysDrug;
        }


        /// <summary>
        /// 获取所有的药品
        /// </summary>
        /// <returns></returns>
        public List<ESysDrug> GetESysDrugALL()
        {
            try
            {
                return server.GetESysDrugALL();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 根据药品获取批号
        /// </summary>
        /// <returns></returns>
        public List<ESysDrugBatch> GetESysDrugBatchByDrugId(string drugId)
        {
            try
            {
                return server.GetESysDrugBatchByDrugId(drugId);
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
        public bool AddESysDrugBatch(ESysDrugBatch drugBatch)
        {
            try
            {
                return server.AddESysDrugBatch(drugBatch);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
