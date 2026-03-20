using Hnbc.Access.IServer.ZDG;
using Hnbc.Access.WCFClientServer.MS200Service;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.WCFClientServer.ZDG
{
    public class MSysOperationServer : IMSysOperation
    {
        public MS200ServiceClient server = new MS200ServiceClient();

        /// <summary>
        /// 获取手术信息
        /// </summary>
        /// <param name="machineId">机器Id</param>
        /// <param name="opStatus">取药状态</param>
        /// <param name="dtBeginTime">开始时间</param>
        /// <param name="dtEndTime">结束时间</param>
        /// <returns></returns>
        public List<MSysOperation> GetMSysOperationByTime(string machineId, int opStatus, DateTime dtBeginTime, DateTime dtEndTime, string opuserId = null)
        {
            try
            {
                return server.GetMSysOperationByTime( machineId,  opStatus,  dtBeginTime,  dtEndTime,  opuserId );
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// 已经取药的手术信息
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="dtBeginTime"></param>
        /// <param name="dtEndTime"></param>
        /// <param name="opuserId"></param>
        /// <returns></returns>
        public List<MSysOperation> GetMSysOperationAlready(string machineId, DateTime dtBeginTime, DateTime dtEndTime, string opuserId)
        {
            try
            {
                return server.GetMSysOperationAlready(machineId, dtBeginTime, dtEndTime, opuserId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 未取药的手术信息
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="dtBeginTime"></param>
        /// <param name="dtEndTime"></param>
        /// <returns></returns>
        public List<MSysOperation> GetMSysOperationNotTaking(string machineId, DateTime dtBeginTime, DateTime dtEndTime)
        {
            try
            {
                return server.GetMSysOperationNotTaking(machineId, dtBeginTime, dtEndTime);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 根据手术Id更新取药状态，及取药人
        /// </summary>
        /// <param name="opId"></param>
        /// <param name="opStatus"></param>
        public bool UpDataMSysOperationOpStatus(string opId, int opStatus, string userId)
        {
          
            try
            {

                return server.UpDataMSysOperationOpStatus(opId, opStatus, userId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public bool AddMSysOperation(MSysOperation model)
        {
            try
            {
                return server.AddMSysOperation(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 获取患者信息
        /// </summary>
        /// <param name="whereString"></param>
        /// <returns></returns>
        public List<MSysPatient> GetListMSysPatient(string whereString)
        {

            try
            {

                return server.GetListMSysPatient(whereString);
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        /// <summary>
        /// 获取所有手术间信息，仅限于产品为2类型的，即终端小柜
        /// </summary>
        /// <param name="machineId"></param>
        /// <returns></returns>
        public List<MSysDeviceZone> GetListMSysDeviceZoneByMaType(int machineType)
        {
          
            try
            {
                
                return server. GetListMSysDeviceZoneByMaType(machineType);
            }
            catch (Exception ex)
            {
                return new List<MSysDeviceZone>();
            }
        }


    }
}
