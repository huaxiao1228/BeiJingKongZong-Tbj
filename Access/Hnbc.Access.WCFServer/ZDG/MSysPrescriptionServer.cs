using Hnbc.Access.IServer.ZDG;
using Hnbc.Access.WCFClientServer.MS200Service;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.WCFClientServer.ZDG
{
    /// <summary>
    /// 处方信息
    /// </summary>
    public class MSysPrescriptionServer : IMSysPrescription
    {
        public MS200ServiceClient server = new MS200ServiceClient();
        /// <summary>
        /// 获取处方信息
        /// </summary>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public List<MSysPrescription> GetMSysPrescription(DateTime beginTime, DateTime endTime)
        {
            

            try
            {
                return server.GetMSysPrescription(beginTime, endTime);
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }



        /// <summary>
        /// 已经取过药，需要更新处方，表示已经取
        /// </summary>
        /// <param name="proId"></param>
        /// <param name="prescriptionFinishTime"></param>
        /// <param name="opStatus"></param>
        /// <returns></returns>
        public bool UpdateMSysPrescription(string proId, DateTime prescriptionFinishTime, int opStatus)
        {
            try
            {
                return server.UpdateMSysPrescription(proId, prescriptionFinishTime, opStatus);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
