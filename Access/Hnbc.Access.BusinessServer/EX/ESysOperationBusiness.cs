using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.BusinessServer.EX
{
    public class ESysOperationBusiness : Business
    {
        IESysOperation server = null;
        public ESysOperationBusiness()
        {
            server = MyAssembly.CreateInstance(GetClassName("EX.ESysOperationServer")) as IESysOperation;
        }

    

        /// <summary>
        /// 
        /// </summary>
        /// <param name="opId"></param>
        /// <param name="opStatus"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool UpDataESysOperationOpStatus(string opId, int opStatus, string userId)
        {
            try
            {
                return server.UpDataESysOperationOpStatus(opId, opStatus, userId);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 根据时间 状态，用户获取手术信息
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="opStatus"></param>
        /// <param name="dtBeginTime"></param>
        /// <param name="dtEndTime"></param>
        /// <param name="opuserId"></param>
        /// <returns></returns>
        public List<ESysOperation> GetESysOperationByTime(string machineId, int opStatus, DateTime dtBeginTime, DateTime dtEndTime, string opuserId = null)
        {
            try
            {
                return server.GetESysOperationByTime(machineId, opStatus, dtBeginTime, dtEndTime);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取已经取药的手术信息
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="dtBeginTime"></param>
        /// <param name="dtEndTime"></param>
        /// <param name="opuserId"></param>
        /// <returns></returns>
        public List<ESysOperation> GetESysOperationAlready(string machineId, DateTime dtBeginTime, DateTime dtEndTime, string opuserId)
        {
            try
            {
                return server.GetESysOperationAlready(machineId, dtBeginTime, dtEndTime, opuserId);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取未取药的手术信息
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="dtBeginTime"></param>
        /// <param name="dtEndTime"></param>
        /// <returns></returns>
        public List<ESysOperation> GetESysOperationNotTaking(string machineId, DateTime dtBeginTime, DateTime dtEndTime)
        {
            try
            {
                return server.GetESysOperationNotTaking(machineId, dtBeginTime, dtEndTime);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
