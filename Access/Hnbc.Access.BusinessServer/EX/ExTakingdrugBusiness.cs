using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.EX
{
    public class ExTakingdrugBusiness : Business
    {
        public IExTakingdrug server = null;
        public ExTakingdrugBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("EX.ExTakingdrugServer")) as IExTakingdrug;
        }


        /// <summary>
        /// 新增取药记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddExTakingdrug(ExTakingdrug model)
        {

            try
            {
                return server.AddExTakingdrug(model);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        /// <summary>
        /// 回收层数据 退药 报损
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="opuserId"></param>
        /// <returns></returns>
        public List<ExTakingFourInone> GetListOpBackRecycleBreak(string machineId, DateTime beginTime, DateTime endTime, string opuserId)
        {
            try
            {
                return server.GetListOpBackRecycleBreak(machineId, beginTime, endTime, opuserId);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }



        /// <summary>
        /// 余液销毁数据显示(已经生成医嘱的信息)
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="opuserId"></param>
        /// <returns></returns>
        public List<ExTakingFourInone> GetListOpDrugDestroyed(string machineId, DateTime beginTime, DateTime endTime, string opuserId)
        {
            try
            {
                return server.GetListOpDrugDestroyed(machineId, beginTime, endTime, opuserId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 空瓶提取信息
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public List<ExTakingFourInone> GetListDrugExtract(string machineId, DateTime beginTime, DateTime endTime)
        {
            try
            {
                return server.GetListDrugExtract(machineId, beginTime, endTime);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


      
        /// <summary>
        /// 更新当前的数据为已经空瓶提取了
        /// </summary>
        /// <param name="CurrentDatas"></param>
        /// <returns></returns>
        public bool UpDateTakingIsExtract(List<ExTakingFourInone> CurrentDatas)
        {
            try
            {
                return server.UpDateTakingIsExtract(CurrentDatas);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
