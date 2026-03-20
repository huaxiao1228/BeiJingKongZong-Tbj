using Hnbc.Access.DbServer.ZDG;
using Hnbc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Hnbc.Service.WCFServer
{
    // 注意: 使用“重构”菜单上的“重命名”命令，可以同时更改代码、svc 和配置文件中的类名“Service1”。
    // 注意: 为了启动 WCF 测试客户端以测试此服务，请在解决方案资源管理器中选择 Service1.svc 或 Service1.svc.cs，然后开始调试。
    

    public class MS200Service : IMS200Service
    {
        //加药服务
        MsAddDrugServer msAddDrugServer = new MsAddDrugServer();
        //报损服务
        MsBreakageDrugServer msBreakageDrugServer = new MsBreakageDrugServer();
        //余液销毁服务
        MsDestroyedDrugServer msDestroyedDrugServer = new MsDestroyedDrugServer();
        //药盒服务
        MsDrawerServer msDrawerServer = new MsDrawerServer();
        /// <summary>
        /// 套餐
        /// </summary>
        MsPackageServer msPackageServer = new MsPackageServer();
        //回收层服务
        MsRecycleDrugServer msRecycleDrugServer = new MsRecycleDrugServer();
        //退药记录服务
        MsReturnDrugServer msReturnDrugServer = new MsReturnDrugServer();
        //取药服务
        MsTakingdrugServer msTakingdrugServer = new MsTakingdrugServer();
        //药品信息服务
        MSysDrugServer mSysDrugServer = new MSysDrugServer();
        //手术信息服务
        MSysOperationServer mSysOperationServer = new MSysOperationServer();
        //用户登录信息服务
        MSysUserFramServer mysUserFramServer = new MSysUserFramServer();
        //处方信息服务
        MSysPrescriptionServer mSysPrescriptionServer = new MSysPrescriptionServer();




        public bool AddMsAddDrug(MsAddDrug model)
        {
            return msAddDrugServer.AddMsAddDrug(model);
        }

        public bool AddMsBreakageDrug(MsBreakageDrug model, int breakageQty)
        {
            return msBreakageDrugServer.AddMsBreakageDrug(model, breakageQty);
        }

        public bool AddMsDestroyedDrug(MsDestroyedDrug model, decimal destroyeQty)
        {

            return msDestroyedDrugServer.AddMsDestroyedDrug(model, destroyeQty);
        }

        public List<MsDrawer> GetDrawerByMachineId(string machineid, Dictionary<string, MsDrawer> dicDgDrawer)
        {
            return msDrawerServer.GetDrawerByMachineId(machineid, dicDgDrawer);
        }

        public bool UpdateMsDrawer(MsDrawer drawer)
        {
            return msDrawerServer.UpdateMsDrawer(drawer);
        }

        public bool UpdateDrawerQuantity(MsDrawer drawer)
        {
            return msDrawerServer.UpdateDrawerQuantity(drawer); 
        }

        public bool UpdateDrawerElectricID(MsDrawer drawer)
        {
            return msDrawerServer.UpdateDrawerElectricID(drawer); 
        }

        public List<MsDrawer> GetMsDrawerGrupByDrugId(string machineId)
        {
            return msDrawerServer.GetMsDrawerGrupByDrugId(machineId); 
        }

        public List<MsPackage> GetMsPackageList()
        {
            return msPackageServer.GetMsPackageList(); 
        }

        public bool AddUpDateMsPackage(MsPackage model)
        {
            return msPackageServer.AddUpDateMsPackage(model); 
        }

        public bool DeleteMsPackage(string packId)
        {
            return msPackageServer.DeleteMsPackage(packId); 
        }

        public bool DeleteMsPackageDetaile(string Id)
        {
            return msPackageServer.DeleteMsPackageDetaile(Id); 
        }

        public bool AddMsRecycleDrug(MsRecycleDrug model, int emptyQty)
        {
            return msRecycleDrugServer.AddMsRecycleDrug(model, emptyQty); 
        }

        public bool AddMsReturnDrug(MsReturnDrug model, int returnQty)
        {

            return msReturnDrugServer.AddMsReturnDrug(model, returnQty); 
        }

        public bool AddPreMsTakingdrug(MsTakingdrug model)
        {
            return msTakingdrugServer.AddPreMsTakingdrug(model); 
        }

        public bool AddMsTakingdrug(MsTakingdrug model)
        {
            return msTakingdrugServer.AddMsTakingdrug(model); 
        }

        public List<MsTakingMyPatient> GetListOpretMsTakingDrug(string opretId, string machineId)
        {
            return msTakingdrugServer.GetListOpretMsTakingDrug(opretId, machineId); 
        }

        public List<MsTakingMyPatient> GetListOrdinaryMsTakingDrugByTime(DateTime beginTime, DateTime endTime, string machineId, string opuserId)
        {
            return msTakingdrugServer.GetListOrdinaryMsTakingDrugByTime(beginTime, endTime, machineId, opuserId); 
        }

        public bool UpdateDosageUsage(MsTakingMyPatient model)
        {
            return msTakingdrugServer.UpdateDosageUsage(model); 
        }

        public bool UpdateTakingCreatePrescription(List<MsTakingMyPatient> takes, string opid)
        {
            return msTakingdrugServer.UpdateTakingCreatePrescription(takes, opid); 
        }

        public List<MsTakingFourInone> GetListOpBackBreak(string machineId, DateTime beginTime, DateTime endTime, string opuserId)
        {
            return msTakingdrugServer.GetListOpBackBreak(machineId, beginTime, endTime, opuserId); 
        }

        public List<MsTakingFourInone> GetListRecycle(string machineId, DateTime beginTime, DateTime endTime, string opuserId)
        {
             return msTakingdrugServer.GetListRecycle(machineId, beginTime, endTime, opuserId); 
        }

        public List<MsTakingFourInone> GetListOpDrugDestroyed(string machineId, DateTime beginTime, DateTime endTime, string opuserId)
        {
            return msTakingdrugServer.GetListOpDrugDestroyed(machineId, beginTime, endTime, opuserId); 
        }

        public List<MsTakingFourInone> GetListDrugExtract(string machineId, DateTime beginTime, DateTime endTime, string opuserId)
        {
            return msTakingdrugServer.GetListDrugExtract(machineId, beginTime, endTime, opuserId); 
        }

        public bool UpDateTakingIsExtract(List<MsTakingFourInone> CurrentDatas)
        {
            return msTakingdrugServer.UpDateTakingIsExtract(CurrentDatas); 
        }

        public List<MSysDrug> GetMSysDrugALL()
        {
            return mSysDrugServer.GetMSysDrugALL(); 
        }

        public List<MSysDrugBatch> GetMSysDrugBatchByDrugId(string drugId)
        {
            return mSysDrugServer.GetMSysDrugBatchByDrugId(drugId); 
        }

        public bool AddMSysDrugBatch(MSysDrugBatch drugBatch)
        {
            return mSysDrugServer.AddMSysDrugBatch(drugBatch); 
        }

        public List<MSysOperation> GetMSysOperationByTime(string machineId, int opStatus, DateTime dtBeginTime, DateTime dtEndTime, string opuserId = null)
        {
            return mSysOperationServer.GetMSysOperationByTime(machineId, opStatus, dtBeginTime, dtEndTime, opuserId);
        }

        public List<MSysOperation> GetMSysOperationAlready(string machineId, DateTime dtBeginTime, DateTime dtEndTime, string opuserId)
        {
            return mSysOperationServer.GetMSysOperationAlready(machineId, dtBeginTime, dtEndTime, opuserId);
        }

        public List<MSysOperation> GetMSysOperationNotTaking(string machineId, DateTime dtBeginTime, DateTime dtEndTime)
        {
            return mSysOperationServer.GetMSysOperationNotTaking(machineId, dtBeginTime, dtEndTime);
        }

        public bool UpDataMSysOperationOpStatus(string opId, int opStatus, string userId)
        {
            return mSysOperationServer.UpDataMSysOperationOpStatus(opId, opStatus, userId);
        }

        public bool AddMSysOperation(MSysOperation model)
        {
            return mSysOperationServer.AddMSysOperation(model);
        }

        public List<MSysPatient> GetListMSysPatient(string whereString)
        {
            return mSysOperationServer.GetListMSysPatient(whereString);
        }

        public List<MSysDeviceZone> GetListMSysDeviceZoneByMaType(int machineType)
        {
            return mSysOperationServer.GetListMSysDeviceZoneByMaType(machineType); 
        }

        public List<MSysPrescription> GetMSysPrescription(DateTime beginTime, DateTime endTime)
        {

            return mSysPrescriptionServer.GetMSysPrescription(beginTime, endTime); 
        }

        public bool UpdateMSysPrescription(string proId, DateTime prescriptionFinishTime, int opStatus)
        {
            return mSysPrescriptionServer.UpdateMSysPrescription(proId, prescriptionFinishTime, opStatus); 
        }

        public List<MSysFramUser> GetSysFramUserList(string machineId)
        {
            return mysUserFramServer.GetSysFramUserList(machineId); 
        }

        public List<MSysFramRoleMenu> GetMenuByUserId(string userId, string machineType)
        {
            return mysUserFramServer.GetMenuByUserId(userId, machineType); 
        }

        public MSysMachine GetSysMachine(string machineId)
        {
            return mysUserFramServer.GetSysMachine(machineId);
        }

        public bool AddSysVideo(MSysVideo sysVideo)
        {
            return mysUserFramServer.AddSysVideo(sysVideo);
        }

        public bool UpdateSysVideo(MSysVideo sysVideo)
        {
            return mysUserFramServer.UpdateSysVideo(sysVideo);
        }

        public MSysOrganization GetSysOrganization()
        {
            return mysUserFramServer.GetSysOrganization();
        }

        public List<MSysOrganization> GetALLSysOrganization()
        {
            return mysUserFramServer.GetALLSysOrganization();
        }

        public Dictionary<string, Dictionary<string, MSysDictionary>> GetMSysDictionary()
        {
            return mysUserFramServer.GetMSysDictionary();
        }

        public MSysEmployeeDetail GetSysEmployeeDetail(string employeeId)
        {
            return mysUserFramServer.GetSysEmployeeDetail(employeeId);
        }

        public bool AddMsSysEmployeeDetail(MSysEmployeeDetail model)
        {
            return mysUserFramServer.AddMsSysEmployeeDetail(model);
        }

        public bool UpdateMsSysEmployeeDetail(MSysEmployeeDetail model)
        {
            return mysUserFramServer.UpdateMsSysEmployeeDetail(model);
        }

        public Dictionary<string, string> GetSysConfingDictionary()
        {
            return mysUserFramServer.GetSysConfingDictionary();
        }

        public List<MSysDataPermission> GetListMSysDataPermissionByUserId(string userId)
        {
            return mysUserFramServer.GetListMSysDataPermissionByUserId(userId);
        }
    }
}
