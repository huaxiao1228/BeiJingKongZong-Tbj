using Hnbc.Models;
using Hnbc.Models.DS;
using System;
using System.Collections.Generic;
namespace Hnbc.Access.IServer
{
    public interface IDsPrescriptionDetail
    {

        List<DsPrescriptionDetail> GetAllDetail(string stratTime, string endTime, string prescriptionStatus, string batchName, string organizationId);

        ///<summary>
        ///获取当天处方信息
        ///</summary>
        ///<param name="stratTime"></param>
        ///<param name="endTime"></param>
        ///<param name="prescriptionStatus"></param>
        ///<returns></returns>
        List<DsPrescriptionDetail> GetPrescriptionDetailDatas(string stratTime, string endTime, string prescriptionStatus, string batchName, string organizationId);
        ///<summary>
        ///更新处方贴标状态
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        bool UpdatePrescriptionDetailInfo(DsPrescriptionDetail model);
        ///<summary>
        ///补充打印处方
        ///</summary>
        ///<param name="prescriptionId"></param>
        ///<returns></returns>
        bool FillUpdatePrescriptionDetailInfo(string prescriptionId);
        List<Sschedule> GetListSSchedule(DateTime dtTime, string machineID);
        bool getIsUsed(string stratTime, string machineID, string Extended3);
        bool Updates(string machineID, string Extended3);
        List<DsPrescriptionDetail> getNums();
        List<DsPrescriptionDetail> getNums(string stratTime, string endTime, string machineID);

    }
}
