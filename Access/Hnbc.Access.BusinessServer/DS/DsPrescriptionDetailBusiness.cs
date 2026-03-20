using Hnbc.Access.DbServer;
using Hnbc.Access.IServer;
using Hnbc.Models;
using Hnbc.Models.DS;
using System;
using System.Collections.Generic;
namespace Hnbc.Access.BusinessServer
{
    public class DsPrescriptionDetailBusiness : Business
    {
        IDsPrescriptionDetail server = null;
        public DsPrescriptionDetailBusiness()
        {
           server = MyAssembly.CreateInstance(GetClassName("DsPrescriptionDetailServer")) as IDsPrescriptionDetail;
        }
        //<summary>
        //只获取当天的批号数据
        //登陆之前获取
        //</summary>
        //<param name="dtTime"></param>
        //<returns></returns>
        public List<Sschedule> GetListSSchedule(DateTime dtTime, string machineID)
        {
            try
            {
                return server.GetListSSchedule(dtTime, machineID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<DsPrescriptionDetail> GetPrescriptionDetailDatas(string stratTime, string endTime, string prescriptionStatus, string batchName,string organizationId)
        {
            return server.GetPrescriptionDetailDatas(stratTime, endTime, prescriptionStatus, batchName, organizationId);
        }
        public  List<DsPrescriptionDetail> GetAllDetail(string stratTime, string endTime, string prescriptionStatus, string batchName, string organizationId)
        {
            return server.GetAllDetail(stratTime, endTime, prescriptionStatus, batchName, organizationId);
        }
        public bool UpdateDsPrescription(DsPrescriptionDetail detail)
        {
            return server.UpdatePrescriptionDetailInfo(detail);
        }
        ///<summary>
        ///补充贴标
        ///</summary>
        ///<param name="prescriptionId"></param>
        ///<returns></returns>
        public bool FillUpdateDsPrescripion(string prescriptionId)
        {
            return server.FillUpdatePrescriptionDetailInfo(prescriptionId);
        }
        public bool Update(string machineID, string Extended3)
        {
            return server.Updates(machineID, Extended3);
        }
        public bool getIsUsed(string stratTime, string machineID, string Extended3)
        {
            return server.getIsUsed(stratTime, machineID, Extended3);
        }
        public List<DsPrescriptionDetail> getNums()
        {
            return server.getNums();
        }
        public List<DsPrescriptionDetail> getNums(string stratTime,string endTime, string machineID)
        {
            return server.getNums(stratTime, endTime, machineID);
        }
    }
}
