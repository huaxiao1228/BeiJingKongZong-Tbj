using Hnbc.Access.IServer.ZDG;
using Hnbc.Access.WCFClientServer.MS200Service;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.WCFClientServer.ZDG
{
    public class MsTakingdrugServer : IMsTakingdrug

    {

        public MS200ServiceClient server = new MS200ServiceClient();
        /// <summary>
        /// 处方取药记录，需要判断，如果存在则更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddPreMsTakingdrug(MsTakingdrug model)
        {

            try
            {
                return server.AddPreMsTakingdrug(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }



        }
        /// <summary>
        /// 新增取药记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddMsTakingdrug(MsTakingdrug model)
        {

            try
            {
                return server.AddMsTakingdrug(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 选择手术，查询手术取药信息
        /// </summary>
        /// <param name="opretId"></param>
        /// <param name="machineId"></param>
        /// <returns></returns>
        public List<MsTakingMyPatient> GetListOpretMsTakingDrug(string opretId, string machineId)
        {


            try
            {


                return server.GetListOpretMsTakingDrug(opretId, machineId);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// 我的患者界面，获取应急取药数据
        /// </summary>
        /// <param name="beginTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="machineId">取药机器Id</param>
        /// <returns></returns>
        public List<MsTakingMyPatient> GetListOrdinaryMsTakingDrugByTime(DateTime beginTime, DateTime endTime, string machineId, string opuserId)
        {


            try
            {

                return server.GetListOrdinaryMsTakingDrugByTime(beginTime, endTime, machineId, opuserId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        /// <summary>
        /// 用法用量
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool UpdateDosageUsage(MsTakingMyPatient model)
        {
            try
            {
                return server.UpdateDosageUsage(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        /// <summary>
        /// 更新记录
        /// 创建医嘱信息时，需要将其状态改为 2
        ///1、修改记录Taking表中的OpStatus状态为2，已经生成医嘱
        ///2、如果是应急取药数据，则需要将TakeType状态改为2，手术取药，且将OPID改为 该手术ID
        /// </summary>
        /// <param name="take">记录对象</param>
        /// <param name="opid">选择的手术Id</param>
        /// <returns></returns>
        public bool UpdateTakingCreatePrescription(List<MsTakingMyPatient> takes, string opid)
        {
            try
            {
                return server. UpdateTakingCreatePrescription(takes, opid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


     



        /// <summary>
        /// 退药数据
        /// 报损数据
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="opuserId"></param>
        /// <returns></returns>
        public List<MsTakingFourInone> GetListOpBackBreak(string machineId, DateTime beginTime, DateTime endTime, string opuserId)
        {
         
            return server .GetListOpBackBreak( machineId,  beginTime,  endTime,  opuserId);
        }

        /// <summary>
        /// 回收层数据
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="opuserId"></param>
        /// <returns></returns>
        public List<MsTakingFourInone> GetListRecycle(string machineId, DateTime beginTime, DateTime endTime, string opuserId)
        {
            try
            { 

                return server .GetListRecycle( machineId,  beginTime,  endTime,  opuserId);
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
        public List<MsTakingFourInone> GetListOpDrugDestroyed(string machineId, DateTime beginTime, DateTime endTime, string opuserId)
        {
           
            
            try
            { 
                return server .GetListOpDrugDestroyed( machineId,  beginTime,  endTime,  opuserId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public List<MsTakingFourInone> GetListDrugExtract(string machineId, DateTime beginTime, DateTime endTime, string opuserId)
        {
            try
            {
               
 
                return server . GetListDrugExtract( machineId,  beginTime,  endTime,  opuserId);
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        /// <summary>
        /// 更新已经提取空瓶
        /// </summary>
        /// <param name="CurrentDatas"></param>
        /// <returns></returns>
        public bool UpDateTakingIsExtract(List<MsTakingFourInone> CurrentDatas)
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
