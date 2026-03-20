using Hnbc.Models;
using Hnbc.Tools.Logs;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
namespace Hnbc.Access.DbServer.DBUtility
{
    public static class PrescriptionInfo
    {
        public static List<DsPrescriptionDetail> GetPrescriptionInfo(string stratTime, string endTime, string prescriptionStatus, string batchName, string organizationId)
        {
            List<DsPrescriptionDetail> preList = new List<DsPrescriptionDetail>();
            try
            {
                switch (Config.Instance.HospitalType)
                {
                    case HospitalType.Default:
                    case HospitalType.XuChang:
                    case HospitalType.KunMinErtong:
                    case HospitalType.ShunDe:
                    case HospitalType.ZhangZhouSY:
                    case HospitalType.SheYang:
                    case HospitalType.ZheJiangZL:
                    case HospitalType.ZhuMaDian:
                        preList = GetDefaultPrescriptionInfo(stratTime, endTime, prescriptionStatus, batchName, organizationId);
                        break;
                    default:
                        break;
                }
                return preList;
            }
            catch (Exception ex)
            {
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Info(new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name + message);
                return new List<DsPrescriptionDetail>();
            }
        }
       
        public  static List<DsPrescriptionDetail> GetAllDetail(string stratTime, string endTime, string prescriptionStatus, string batchName, string organizationId)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(" SELECT AllNos from jp_prescription jpp ");
            strSql.AppendFormat(" WHERE jpp.FinishTime>='{0}' ", stratTime);
            strSql.AppendFormat(" AND jpp.FinishTime<='{0}' ", endTime);
            /*if (!string.IsNullOrEmpty(batchName) && batchName != "全部")
                strSql.AppendFormat(" AND jpp.DocumentNumber in ({0}) ", batchName);*/
            if (!string.IsNullOrEmpty(batchName) && batchName != "全部")
                strSql.AppendFormat(" AND jpp.DocumentNumber in ({0}) ", batchName);
            if (!string.IsNullOrEmpty(organizationId) && organizationId != "全部")
                strSql.AppendFormat(" AND jpp.WarkAreaID in ({0}) ", organizationId);
           // strSql.AppendFormat(" AND jpp.state='1'");//未作废的
            strSql.AppendFormat(" AND jpp.Extended6='1'");//贴
            strSql.AppendFormat(" AND jpp.IsEmptypacket='0'");//过滤掉空包数据
           // strSql.AppendFormat(" AND (jpp.PrintUserName = '' or jpp.PrintUserName is null) ORDER BY AllNos DESC ");//过滤掉Pivas 已经打印
            List<DsPrescriptionDetail> list = new List<DsPrescriptionDetail>();
            MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
            while (reader.Read())
            {
                try
                {
                    DsPrescriptionDetail detail = new DsPrescriptionDetail();
                    detail.AllNos = reader["AllNos"].ToString();
                    list.Add(detail);
                }
                catch { }
            }
            reader.Close();
            return list;
        }
        static List<DsPrescriptionDetail> GetDefaultPrescriptionInfo(string stratTime, string endTime, string prescriptionStatus, string batchName, string organizationId)
        {
            StringBuilder strSql = new StringBuilder();
            #region 最新查询sql语句
            strSql.Append(" SELECT");
            #region 处方表
            strSql.Append(" jpp.PrescriptionID,");//处方号码
            strSql.Append(" jpp.ReceiptID,");//收据单号
            strSql.Append(" jpp.DoctorID,");//医师ID
            strSql.Append(" jpp.Doctor,");//
            strSql.Append(" jpp.Pharmacist,");//
            strSql.Append(" jpp.Tqr,");//
            strSql.Append(" jpp.pyr,");//
            strSql.Append(" jpp.pyhdr,");//
            strSql.Append(" jpp.cpr,");//
            strSql.Append(" jpp.fhr,");//
            strSql.Append(" jpp.Nos,");//
            strSql.Append(" jpp.AllNos,");//
            strSql.Append(" jpp.is_new,");//
            strSql.Append(" jpp.CreateTime,");//处方PIVAS创建时间（医生开医嘱时间）
            strSql.Append(" jpp.FinishTime,");//用药时间
            strSql.Append(" jpp.Diagnostic,");//诊断症状
            strSql.Append(" jpp.Standingorder,");//1、长期医嘱、2、临时医嘱   默认2
            strSql.Append(" jpp.BedNo,");//床号
            strSql.Append(" jpp.WarkAreaID,");//病区Id
            strSql.Append(" jpp.WarkAreaName,");//病区名称
            strSql.Append(" jpp.OrganizationID,");//科室编号
            strSql.Append(" jpp.ExecuteOrganizationID,");//执行科室
            strSql.Append(" jpp.PrescriptionStatus,");// 0、贴标初始化；1、贴标失败；2、贴标成功；3、贴标备用；-分拣-；2、分拣机初始化（分拣机单独使用初始化）；5、分拣成功；6、分拣失败；
            strSql.Append(" jpp.Pharmacology,");//1普通药物,2抗生素,3化疗,4高营养输液（TPN）
            strSql.Append(" jpp.State,");//1、正常（已计费）  2、退药（作废）
            strSql.Append(" jpp.IsEmptypacket,");//判断处方是否空包（1.是空包，0不是空包）
            strSql.Append(" jpp.ScheduleID,");//静配输液批次ID
            strSql.Append(" jpp.ScheduleName,");//静配输液批次名称
            strSql.Append(" jpp.LabelBarCode,");//二维码或条码信息
            strSql.Append(" jpp.DrugSpecies,");//输液类型:静滴，静推 ,皮下注射
            strSql.Append(" jpp.Frequency,");//处方频次
            strSql.Append(" jpp.DocumentNumber,");//处方频次
            strSql.Append(" jpp.TrialPersonID,");//审方人ID
            strSql.Append(" jpp.DrugEjectorID as DrugEjectorName,");//排药人ID，对方给的是名字
            strSql.Append(" jpp.DisAdjustID as DisAdjustName,");//核对人ID,对方给的是名字
            //strSql.Append(" jpp.DisConfigID,");//配置人（冲配）ID
            //strSql.Append(" jpp.DisReviewID,");//复核人ID

            //strSql.Append(" jpp.TrialPersonName,");//审方人姓名
           // strSql.Append(" jpp.DisAdjustName,");//核对人姓名
            strSql.Append(" jpp.DisConfigName,");//配置人（冲配）姓名
            strSql.Append(" jpp.DisReviewName,");//复核人姓名

            strSql.Append(" emp1.EmployeeName as TrialPersonName,");//审方人名称
            //strSql.Append(" emp2.EmployeeName as DrugEjectorName,");//排药人名称
            //strSql.Append(" emp3.EmployeeName as DisAdjustName,");//核对人名称
            //strSql.Append(" emp4.EmployeeName as DisConfigName,");//配置人（冲配）名称
            //strSql.Append(" emp5.EmployeeName as DisReviewName,");//复核人名称

            strSql.Append(" jpp.RefreshTime,");//同步时间
            strSql.Append(" jpp.PatientID,");//病人ID(唯一主键)
            strSql.Append(" jpp.SumLiquidQuality,");//总输液量
            strSql.Append(" jpp.LiquidStandard,");//通过总输液量得来的输液等级（字母标识，打印使用）
            strSql.Append(" jpp.PivasPrintNum,");//Pivas打印排序号
            strSql.Append(" jpp.PrintDrugAttribute,");//打印药品属性(冷藏，遮光)
            strSql.Append(" jpp.PrintUserName,");//打印人
            strSql.Append(" jpp.PrintCount,");//药品ID
            strSql.Append(" jpp.Remark,");//说明
            strSql.Append(" jpp.Extended1,");//预留1
            strSql.Append(" jpp.Extended2,");//预留2
            strSql.Append(" jpp.Extended3,");//预留3
            strSql.Append(" jpp.Extended4,");//预留4
            strSql.Append(" jpp.Extended5,");//预留5 是否新床
            //strSql.Append(" jpp.Extend6,");//预留6
            #endregion
            #region 处方子表
            strSql.Append(" jpd.DetailID,");//处方明细表子ID(如果HIS没有，则用处方Id与药品Id组合写入)
            strSql.Append(" jpd.IsMenstruum,");//是否是溶媒 （0.溶媒 1.第一个主药；2.主药（但不是第一个主药）;3.辅助药品）
            strSql.Append(" jpd.DrugID,");//药品ID
            strSql.Append(" jpd.DrugName,");//药品名称
            strSql.Append(" jpd.DrugSpec,");//药品规格
            strSql.Append(" jpd.ProducerID,");//生产厂家ID
            strSql.Append(" jpd.Dosage,");//剂量
            strSql.Append(" jpd.Dosage_unit,");//剂量单位
            strSql.Append(" jpd.Quality,");//数量
            strSql.Append(" jpd.Quality_unit,");//数量单位
            strSql.Append(" jpd.MedicineTip,");//用药提示
            strSql.Append(" jpd.IsBranch,");//是否是整支发药（用于判断下划线）
            strSql.Append(" jpd.DrippingSpeed,");//溶媒滴速
            strSql.Append(" jpd.Pharmacology as DrugPharmacology ,");//药品药理分类 
            strSql.Append(" jpd.ExtendeDetail1,");//扩展1 储存方式，（避光，冷藏,避光冷藏）
            strSql.Append(" jpd.ExtendeDetail2,");//扩展2
            strSql.Append(" jpd.ExtendeDetail3,");//扩展3
            strSql.Append(" jpd.ExtendeDetail4,");//扩展4
            strSql.Append(" jpd.ExtendeDetail5,");//扩展5
                                                  // strSql.Append(" jpd.ExtendDetail6,");//扩展6
            #endregion
            #region 其他表
            //strSql.Append(" drug.DrugSpecQuality,");//散装规格数值(例如规格是10ml/瓶‘这个字段就是数值  10)
            //strSql.Append(" drug.BulkUnitEnglish,");//规格英文标识  (例如规格是10ml/瓶‘这个字段就是  ml)
            strSql.Append(" drug.PackageUnit,");//盒装规格
            strSql.Append(" drug.IsVision,");//盒装规格
            strSql.Append(" drug.DrugGYZZ,");//盒装规格
            strSql.Append(" drug.Remark drugRemark,");//注意事项
            strSql.Append(" drug.DrugAttribute,");//高危属性
            strSql.Append(" drug.ProducerID,");//
            strSql.Append(" patient.PatientAge,");//患者年龄
            strSql.Append(" patient.PatientName,");//患者姓名
            strSql.Append(" patient.PatientSex,");//患者性别（男，女，未知）
            strSql.Append(" patient.PatientNo,");//住院号
            //strSql.Append(" pro.ProducerName,");//厂家名称
            strSql.Append(" jpd.ProducerID as ProducerName,");//厂家名称
            //strSql.Append(" org.OrgNameAbbreviation OrganizationName,");//顺德科室名称
            strSql.Append(" jpp.OrganizationID OrganizationName,");//顺德科室名称-新
            strSql.Append(" tbs.BatchColor,");//批次颜色
            strSql.Append(" setting.BatchSortNum,");//用于溶媒位置排序
            strSql.Append(" setting.BrightnessValue,");//视觉亮度值
            strSql.Append(" setting.ZoomValue,");//缩放值
            strSql.Append(" setting.CutLeft,");//裁剪左侧值
            strSql.Append(" setting.CutRight,");//裁剪右侧值
            strSql.Append(" setting.CutUp,");//裁剪上侧值
            strSql.Append(" setting.CutDown,");//裁剪下侧值
            
            strSql.Append(" setting.RotateAngle");//旋转角度
            #endregion
            strSql.Append(" FROM");
            strSql.Append(" jp_prescription_detail jpd");
            strSql.Append(" LEFT JOIN jp_prescription jpp ON jpd.PrescriptionID = jpp.PrescriptionID ");
            //关联名称
            //TrialPersonID,"
            //DrugEjectorID,"
            //DisAdjustID,");
            //DisConfigID,");
            //DisReviewID,");
            strSql.Append(" LEFT JOIN sys_employee  emp1 ON emp1.EmployeeID = jpp.TrialPersonID ");
            //strSql.Append(" LEFT JOIN sys_employee  emp2 ON emp2.EmployeeID = jpp.DrugEjectorID ");
            //strSql.Append(" LEFT JOIN sys_employee  emp3 ON emp3.EmployeeID = jpp.DisAdjustID ");
            //strSql.Append(" LEFT JOIN sys_employee  emp4 ON emp4.EmployeeID = jpp.DisConfigID ");
            //strSql.Append(" LEFT JOIN sys_employee  emp5 ON emp5.EmployeeID = jpp.DisReviewID ");

            strSql.Append(" LEFT JOIN sys_drug drug ON drug.DrugID = jpd.DrugID");
            
            strSql.Append(" LEFT JOIN sys_patient patient ON patient.PatientID = jpp.PatientID");
            //strSql.Append(" LEFT JOIN sys_producer pro ON pro.ProducerID = drug.ProducerID");
            //strSql.Append(" LEFT JOIN sys_organization org ON org.OrganizationID = jpp.WarkAreaID");
            strSql.Append(" LEFT JOIN tbj_batchsetting tbs ON tbs.ScheduleID = jpp.ScheduleID");
            strSql.AppendFormat(" LEFT JOIN (SELECT * FROM  tbj_devmatchsetting WHERE MachineID = '{0}')  ", Config.Instance.MachineID);//连接参数设置表，拿到贴标顺序
            strSql.Append("  setting ON setting.MenstruumDrugID = jpd.DrugID ");
            strSql.AppendFormat(" WHERE jpp.FinishTime>='{0}' ", stratTime);
            strSql.AppendFormat(" AND jpp.FinishTime<='{0}' ", endTime);
            /*if (!string.IsNullOrEmpty(batchName) && batchName != "全部")
                strSql.AppendFormat(" AND jpp.DocumentNumber in ({0}) ", batchName);*/
            if (!string.IsNullOrEmpty(batchName) && batchName != "全部")
                strSql.AppendFormat(" AND jpp.DocumentNumber in ({0}) ", batchName);
            if (!string.IsNullOrEmpty(organizationId) && organizationId != "全部")
                strSql.AppendFormat(" AND jpp.WarkAreaID in ({0}) ", organizationId);
           // strSql.AppendFormat(" AND jpp.state='1'");//未作废的
            strSql.AppendFormat(" AND jpp.Extended6='1'");//贴
            strSql.AppendFormat(" AND jpp.IsEmptypacket='0'");//过滤掉空包数据
            strSql.AppendFormat(" AND jpp.PrescriptionStatus='{0}'", prescriptionStatus);//过滤掉已经贴标
           // strSql.AppendFormat(" AND (jpp.PrintUserName = '' or jpp.PrintUserName is null)");//过滤掉Pivas 已经打印
            //strSql.AppendFormat(" WHERE  jpp.LabelBarCode in({0})", "'900000182461'");
            #endregion
            List<DsPrescriptionDetail> list = new List<DsPrescriptionDetail>();
            MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
            while (reader.Read())
            {
                try
                {
                    DsPrescriptionDetail detail = new DsPrescriptionDetail();
                    detail.DocumentNumber = reader["DocumentNumber"].ToString();
                    detail.PrescriptionID = reader["PrescriptionID"].ToString();
                    detail.ReceiptID = reader["ReceiptID"].ToString();
                    detail.DoctorID = reader["DoctorID"].ToString();
                    detail.CreateTime = Convert.ToDateTime(reader["CreateTime"].ToString());
                    detail.FinishTime = Convert.ToDateTime(reader["FinishTime"].ToString());
                    detail.Diagnostic = reader["Diagnostic"].ToString();
                    detail.Standingorder = reader["Standingorder"].ToString();
                    detail.BedNo = reader["BedNo"].ToString();
                    detail.WarkAreaID = reader["WarkAreaID"].ToString();
                    detail.WarkAreaName = reader["WarkAreaName"].ToString();
                    detail.OrganizationID = reader["OrganizationID"].ToString();
                    detail.ExecuteOrganizationID = reader["ExecuteOrganizationID"].ToString();
                    detail.PrescriptionStatus = reader["PrescriptionStatus"].ToString();
                    detail.Pharmacology = reader["Pharmacology"].ToString();
                    detail.State = reader["State"].ToString();
                    detail.IsEmptypacket = reader["IsEmptypacket"].ToString();
                    detail.ScheduleID = reader["ScheduleID"].ToString();
                    detail.ScheduleName = reader["ScheduleName"].ToString();
                    detail.LabelBarCode = reader["LabelBarCode"].ToString();
                    detail.DrugSpecies = reader["DrugSpecies"].ToString();
                    detail.Frequency = reader["Frequency"].ToString();
                    detail.ProducerName = reader["ProducerID"].ToString();
                    detail.Doctor = reader["Doctor"].ToString();
                    detail.Pharmacist = reader["Pharmacist"].ToString();
                    detail.Tqr = reader["Tqr"].ToString();
                    detail.pyr = reader["pyr"].ToString();
                    detail.pyhdr = reader["pyhdr"].ToString();
                    detail.cpr = reader["cpr"].ToString();
                    detail.fhr = reader["fhr"].ToString();
                    detail.is_new = reader["is_new"].ToString();
                    detail.Nos = reader["Nos"].ToString();
                    detail.AllNos = reader["AllNos"].ToString();

                    //需打印人员ID
                    detail.TrialPersonID = reader["TrialPersonID"].ToString();
                    //detail.DrugEjectorID = reader["DrugEjectorID"].ToString();
                    //detail.DisAdjustID = reader["DisAdjustID"].ToString();
                    //detail.DisConfigID = reader["DisConfigID"].ToString();
                    //detail.DisReviewID = reader["DisReviewID"].ToString();
                    //需打印人员名称
                    detail.TrialPersonName = reader["TrialPersonName"].ToString();
                    detail.DrugEjectorName = reader["DrugEjectorName"].ToString();
                    detail.DisAdjustName = reader["DisAdjustName"].ToString();
                    detail.DisConfigName = reader["DisConfigName"].ToString();
                    detail.DisReviewName = reader["DisReviewName"].ToString();
                    detail.PatientNo = reader["PatientNo"].ToString();//住院号

                    detail.RefreshTime = reader["RefreshTime"].ToString();
                    detail.PatientID = reader["PatientID"].ToString();
                    detail.SumLiquidQuality = reader["SumLiquidQuality"].ToString();
                    detail.LiquidStandard = reader["LiquidStandard"].ToString();
                    detail.PivasPrintNum = reader["PivasPrintNum"].ToString();
                    detail.PrintDrugAttribute = reader["PrintDrugAttribute"].ToString();
                    detail.PrintUserName = reader["PrintUserName"].ToString();
                    detail.Remark = reader["Remark"].ToString();// +reader["drugRemark"].ToString();
                    //detail.MedicineTip = reader["drugRemark"].ToString();
                    detail.MedicineTip = reader["MedicineTip"].ToString();
                    detail.Extended1 = reader["Extended1"].ToString();
                    detail.Extended2 = reader["Extended2"].ToString();
                    detail.Extended3 = reader["Extended3"].ToString();
                    detail.Extended4 = reader["Extended4"].ToString();
                   
                    detail.Extended5 = reader["Extended5"].ToString();
                    //detail.Extended6 = reader["Extend6"].ToString();
                    detail.DetailID = reader["DetailID"].ToString();
                    detail.IsMenstruum = Util.TryInt(reader["IsMenstruum"].ToString());
                    detail.DrugID = reader["DrugID"].ToString();
                    detail.DrugName = reader["DrugName"].ToString();
                    detail.DrugSpec = reader["DrugSpec"].ToString();
                    detail.ProducerID = reader["ProducerID"].ToString();
                    detail.Dosage = reader["Dosage"].ToString() + reader["Dosage_unit"].ToString();
                    detail.Quality = reader["Quality"].ToString() + reader["Quality_unit"].ToString();
                    detail.IsBranch = reader["IsBranch"].ToString();
                    detail.DrippingSpeed = reader["DrippingSpeed"].ToString();
                    detail.DrugPharmacology = reader["DrugPharmacology"].ToString();
                    detail.ExtendDetail1 = reader["ExtendeDetail1"].ToString();
                    detail.ExtendDetail2 = reader["ExtendeDetail2"].ToString();
                    detail.ExtendDetail3 = reader["ExtendeDetail3"].ToString();
                    detail.ExtendDetail4 = reader["ExtendeDetail4"].ToString();
                    detail.ExtendDetail5 = reader["ExtendeDetail5"].ToString();
                  //  detail.ExtendDetail6 = reader["ExtendeDetail6"].ToString();
                    detail.DrugGYZZ = reader["DrugGYZZ"].ToString();
                    //detail.DrugSpecQuality = reader["DrugSpecQuality"].ToString();
                    //detail.BulkUnitEnglish = reader["BulkUnitEnglish"].ToString();
                    detail.PackageUnit = reader["PackageUnit"].ToString();
                    detail.PatientAge = reader["PatientAge"].ToString();
                    detail.PatientName = reader["PatientName"].ToString();
                    detail.PatientSex = reader["PatientSex"].ToString();
                    detail.ProducerName = reader["ProducerName"].ToString();
                    detail.OrganizationName = reader["OrganizationName"].ToString();
                    detail.BatchColor = reader["BatchColor"].ToString();
                    detail.BatchSortNum = reader["BatchSortNum"].ToString();
                    detail.RotateAngle = string.IsNullOrEmpty(reader["RotateAngle"].ToString()) ? 0 : Convert.ToInt32(reader["RotateAngle"].ToString());
                    detail.BrightnessValue = string.IsNullOrEmpty(reader["BrightnessValue"].ToString()) ? 0 : Convert.ToInt32(reader["BrightnessValue"].ToString());
                    detail.ZoomValue = string.IsNullOrEmpty(reader["ZoomValue"].ToString()) ? 1 : Convert.ToDouble(reader["ZoomValue"].ToString());
                    detail.CutLeft = string.IsNullOrEmpty(reader["CutLeft"].ToString()) ? 0 : Convert.ToInt32(reader["CutLeft"].ToString());
                    detail.CutRight = string.IsNullOrEmpty(reader["CutRight"].ToString()) ? 0 : Convert.ToInt32(reader["CutRight"].ToString());
                    detail.CutUp = string.IsNullOrEmpty(reader["CutUp"].ToString()) ? 0 : Convert.ToInt32(reader["CutUp"].ToString());
                    detail.CutDown = string.IsNullOrEmpty(reader["CutDown"].ToString()) ? 0 : Convert.ToInt32(reader["CutDown"].ToString());
                    detail.DrugAttribute = reader["DrugAttribute"].ToString();
                    detail.IsHistory = string.IsNullOrEmpty(reader["PrintCount"].ToString()) ? "" : ((reader["PrintCount"].ToString() == "0") ? "" : "[重打:" + reader["PrintCount"].ToString() + "]");
                    detail.IsVision = string.IsNullOrEmpty(reader["IsVision"].ToString()) ? 0 : Convert.ToInt32(reader["IsVision"].ToString());
                    detail.TsMsg = detail.PrintDrugAttribute + " " + detail.Remark;
                    list.Add(detail);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
            reader.Close();
            return list;
        }
        
        public static bool Update(string machineID, string Extended3)
        {
            List<string> sqls = new List<string>();
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("UPDATE  jp_prescription set UsedMachineID='{0}' where DocumentNumber='{1}' and (PrintCount <1 or PrintCount is null) ", machineID, Extended3);
            sqls.Add(strSql.ToString());
            StringBuilder strSql1 = new StringBuilder();
            strSql1.AppendFormat("UPDATE  jp_prescription set UsedMachineID='{0}' where DocumentNumber='{1}' and PrintCount >=1 and PrescriptionStatus=0  ", machineID, Extended3);
            sqls.Add(strSql1.ToString());
            int rows = DbHelperMySQL.ExecuteSqlTran(sqls);
            if (rows > 0)
                return true;
            else
                return false;
        }
        public static bool getIsUsed(string stratTime, string machineID, string Extended3)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(" SELECT count(1) from jp_prescription  ");
            strSql.AppendFormat(" WHERE FinishTime>='{0}' and  DocumentNumber='{1}'  ", stratTime, Extended3);
            strSql.AppendFormat(" and (UsedMachineID ='{0}' or UsedMachineID='' or UsedMachineID is null)  ", machineID);
            strSql.Append(" AND PrescriptionStatus='0' ");//过滤掉已经贴标
            return DbHelperMySQL.Exists(strSql.ToString());

        }
        public static List<DsPrescriptionDetail> getNums(string stratTime, string endTime, string machineID)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(" SELECT UsedMachineID,DocumentNumber,FinishTime,ScheduleID from jp_prescription  ");
            strSql.AppendFormat(" WHERE FinishTime>='{0}'  and FinishTime <='{1}' ", stratTime, endTime);
            strSql.AppendFormat(" and (UsedMachineID='{0}' or UsedMachineID='' or UsedMachineID is null)  ", machineID);
            strSql.Append(" AND PrescriptionStatus='0'  and Extended6 = '1' and IsEmptypacket = '0'   group by DocumentNumber order by DocumentNumber desc");//过滤掉已经贴标
            List<DsPrescriptionDetail> list = new List<DsPrescriptionDetail>();
            MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
            while (reader.Read())
            {
                DsPrescriptionDetail detail = new DsPrescriptionDetail();
                //string Pharmacology = string.Empty;
                //StringBuilder strSql2 = new StringBuilder();
                //strSql2.AppendFormat(" SELECT case Pharmacology WHEN '1' THEN '普药' WHEN '2' THEN '抗生素' WHEN '3' THEN '化疗' WHEN '4' THEN '高营养输液' ELSE '其它' END AS Pharmacology from jp_prescription_detail where PrescriptionID in(select PrescriptionID from jp_prescription where Extended3='{0}') group by Pharmacology order by Pharmacology desc ", reader["Extended3"].ToString());
                //DataSet ds1 = DbHelperMySQL.Query(strSql2.ToString());
                //bool isK = false;
                //foreach (DataRow r in ds1.Tables[0].Rows)
                //{
                //    if (r["Pharmacology"].ToString().Contains("抗"))
                //    {
                //        Pharmacology = "抗生素";
                //        isK = true;
                //        break;
                //    }


                //}
                //if (isK)
                //    Pharmacology = "抗生素";
                //else
                //{
                //    foreach (DataRow r in ds1.Tables[0].Rows)
                //    {
                //        Pharmacology = r["Pharmacology"].ToString();
                //        break;
                //    }
                //}
                //StringBuilder strSql1 = new StringBuilder();
                //strSql1.AppendFormat(" SELECT ScheduleID from jp_prescription where Extended3='{0}' group by ScheduleID ", reader["Extended3"].ToString());

                //DataSet ds = DbHelperMySQL.Query(strSql1.ToString());

                detail.DocumentNumber = reader["DocumentNumber"].ToString();
              //  detail.Pharmacology = reader["Pharmacology"].ToString();
                detail.ScheduleID = reader["ScheduleID"].ToString();
                detail.UsedMachineID = reader["UsedMachineID"].ToString();
                if (!string.IsNullOrEmpty(detail.UsedMachineID))
                    detail.useStatues = detail.UsedMachineID + "贴签中";
                else
                    detail.useStatues = "未使用";

                //if (ds.Tables[0].Rows.Count > 1)
                //    detail.DocumentNumber = Pharmacology + "-" + reader["DocumentNumber"].ToString() + "-多批次";
                //else
                //    detail.Extended3 = Pharmacology + "-" + reader["Extended3"].ToString() + "-" + reader["ScheduleID"].ToString();

                list.Add(detail);
            }
            reader.Close();
            return list;
        }
        public static List<DsPrescriptionDetail> getNums()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(" SELECT UsedMachineID,DocumentNumber,FinishTime,case Pharmacology WHEN '1' THEN '普药' WHEN '2' THEN '抗生素' WHEN '3' THEN '化疗' WHEN '4' THEN '高营养输液' ELSE '其它' END AS Pharmacology,ScheduleID from jp_prescription  ");
            strSql.Append(" WHERE PrescriptionStatus='0' group by DocumentNumber order by FinishTime desc");//过滤掉已经贴标
            List<DsPrescriptionDetail> list = new List<DsPrescriptionDetail>();
            MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
            while (reader.Read())
            {
                DsPrescriptionDetail detail = new DsPrescriptionDetail();
                detail.DocumentNumber = reader["DocumentNumber"].ToString();
                detail.Pharmacology = reader["Pharmacology"].ToString();
                detail.ScheduleID = reader["ScheduleID"].ToString();
                detail.UsedMachineID = reader["UsedMachineID"].ToString();
                if (!string.IsNullOrEmpty(detail.UsedMachineID))
                    detail.useStatues = detail.UsedMachineID + "贴签中";
                else
                    detail.useStatues = "未使用";
                //StringBuilder strSql1 = new StringBuilder();
                //strSql1.AppendFormat(" SELECT ScheduleID from jp_prescription where Extended3='{0}' group by ScheduleID ", reader["Extended3"].ToString());
                //DataSet ds = DbHelperMySQL.Query(strSql1.ToString());
                //if (ds.Tables[0].Rows.Count > 1)
                //    detail.Extended3 = reader["Pharmacology"].ToString() + "-" + reader["Extended3"].ToString() + "-多批次";
                //else
                //    detail.Extended3 = reader["Pharmacology"].ToString() + "-" + reader["Extended3"].ToString() + "-" + reader["ScheduleID"].ToString();
                list.Add(detail);
            }
            reader.Close();
            return list;
        }
    }
}
