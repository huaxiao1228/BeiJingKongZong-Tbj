using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.EX
{
    public class ExTakingdrugServer : IExTakingdrug
    {

        /// <summary>
        /// 新增取药记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool AddExTakingdrug(ExTakingdrug model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("  INSERT INTO dg_takingdrug  ");
            strSql.Append(" ( TakingId ,OPID ,DrawerId ,TakingType ,DrugId ,BatchId ,BQty,SQty  ,ReturnQty ,BreakageQty ,EmptyQty ,DestroyedQty ,OpTime ,OpStatus ,OpUserI ,OpUserII ,MachineId )  ");
            strSql.Append(" VALUES  ");
            strSql.AppendFormat(" ('{0}','{1}','{2}',{3},'{4}','{5}',{6},{7},{8},{9},{10},{11},'{12}',{13},'{14}','{15}','{16}') ",
                model.TakingId, model.OPID, model.DrawerId, model.TakingType, model.DrugId, model.BatchId, model.BQty, model.SQty, model.ReturnQty,
                model.BreakageQty, model.EmptyQty, model.DestroyedQty, model.OpTime, model.OpStatus, model.OpUserI, model.OpUserII, model.MachineId
                );
            try
            {
                int rows = DbHelperMySQL.ExecuteSql(strSql.ToString());
                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        /// <summary>
        /// 退药界面--普通取药记录
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="opuserId"></param>
        /// <returns></returns>
        public List<ExTakingFourInone> GetListOpDrugOrdinary(string machineId, DateTime beginTime, DateTime endTime, string opuserId)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("  Select    ");
            strSql.Append("  t.TakingId,  ");
            strSql.Append("  t.OPID,  ");
            strSql.Append("  t.DrawerId,  ");
            strSql.Append("  t.TakingType,  ");
            strSql.Append("  t.DrugId,  ");
            strSql.Append("  t.BatchId,  ");
            strSql.Append("   bach.BatchNo, ");
            strSql.Append("  t.BQty,  ");
            strSql.Append("  t.SQty,  ");
            strSql.Append("  (((t.BQty *bach.PackageQty)+t.SQty)  - (t.ReturnQty + t.BreakageQty)) AS ActualQty ,");
            strSql.Append("  t.ReturnQty,  ");
            strSql.Append("  t.BreakageQty,  ");
            strSql.Append("  t.EmptyQty,  ");
            strSql.Append("  t.DestroyedQty,  ");
            strSql.Append("  t.OpTime,  ");
            strSql.Append("  t.OpStatus,  ");
            strSql.Append("  t.OpUserI,  ");
            strSql.Append("  t.OpUserII,  ");
            strSql.Append("  t.MachineId,  ");
            strSql.Append("   d.DrawerPos,  ");
            strSql.Append("   d.FrameID,  ");
            strSql.Append("   d.DrawerType,  ");
            strSql.Append("   d.BatchID as DrawerBatchID,  ");
            strSql.Append("   d.DrugId as DrawerDrugId,  ");
            strSql.Append("    drug.DrugName,  ");
            strSql.Append("    drug.DrugSPEC,  ");
            strSql.Append("    drug.DrugType,  ");
            strSql.Append("     bach.PackageQty ,");
            strSql.Append("    em.EmployeeName as  EmployeeNameI,  ");
            strSql.Append("    emII.EmployeeName as  EmployeeNameII  ");
            strSql.Append("    from  dg_takingdrug  as t  ");
            strSql.Append("    LEFT JOIN   ");
            strSql.Append("    zdg_drawer    as d  On d.DrawerID = t.DrawerId  ");
            strSql.Append("    LEFT JOIN   ");
            strSql.Append("    sys_drug      as drug On t.DrugId =  drug.DrugId  ");
            strSql.Append("     LEFT JOIN  ");
            strSql.Append("    sys_drug_batch as bach On t.BatchId =bach.BatchID ");
            strSql.Append("    LEFT JOIN   ");
            strSql.Append("    sys_user      as   us  On t.OpUserI =us.UserId   ");
            strSql.Append("    LEFT JOIN   ");
            strSql.Append("    sys_employee  em  On us.EmployeeId =em.EmployeeID   ");
            strSql.Append("    LEFT JOIN   ");
            strSql.Append("    sys_user      as   usII  On t.OpUserII =usII.UserId   ");
            strSql.Append("    LEFT JOIN   ");
            strSql.Append("    sys_employee  emII  On usII.EmployeeId =emII.EmployeeID   ");
            strSql.Append("    where      ");
            strSql.Append("    t.TakingType = 1  ");
            strSql.Append("    AND t.OpStatus = 1  ");
            strSql.AppendFormat("  AND t.MachineId = '{0}'  ", machineId);
            strSql.AppendFormat("  AND t.OpUserI  = '{0}'  ", opuserId);
            strSql.AppendFormat("  AND t.OpTime   > '{0}'  ", beginTime);
            strSql.AppendFormat("  AND t.OpTime   < '{0}'  ", endTime);

            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                List<ExTakingFourInone> list = new List<ExTakingFourInone>();
                while (reader.Read())
                {
                    ExTakingFourInone item = new ExTakingFourInone();
                    item.TakingId = reader["TakingId"].ToString();
                    item.OPID = reader["OPID"].ToString();
                    item.DrawerId = reader["DrawerId"].ToString();
                    item.TakingType = Convert.ToInt32(reader["TakingType"]);
                    item.DrugId = reader["DrugId"].ToString();
                    item.BatchId = reader["BatchId"].ToString();
                    item.BatchNo = reader["BatchNo"].ToString();
                    item.BQty = Convert.ToInt32(reader["BQty"]);
                    item.SQty = Convert.ToInt32(reader["SQty"]);
                    item.ActualQty = Convert.ToInt32(reader["ActualQty"]);
                    item.ReturnQty = Convert.ToInt32(reader["ReturnQty"]);
                    item.BreakageQty = Convert.ToInt32(reader["BreakageQty"]);
                    item.EmptyQty = Convert.ToInt32(reader["EmptyQty"]);
                    item.DestroyedQty = Convert.ToInt32(reader["DestroyedQty"]);
                    item.OpTime = Convert.ToDateTime(reader["OpTime"]);
                    item.OpStatus = Convert.ToInt32(reader["OpStatus"]);
                    item.OpUserI = reader["OpUserI"].ToString();
                    item.OpUserII = reader["OpUserII"].ToString();
                    item.MachineId = reader["MachineId"].ToString();
                    item.DrawerPos = reader["DrawerPos"].ToString();
                    item.FrameID = reader["FrameID"].ToString();
                    item.DrawerType = Convert.ToInt32(reader["DrawerType"]);
                    item.DrawerBatchID = reader["DrawerBatchID"].ToString();
                    item.DrawerDrugId = reader["DrawerDrugId"].ToString();
                    item.DrugName = reader["DrugName"].ToString();
                    item.DrugSPEC = reader["DrugSPEC"].ToString();
                    item.DrugType = Convert.ToInt32(reader["DrugType"]);
                    item.PackageQty = Convert.ToInt32(reader["PackageQty"]);
                    item.EmployeeNameI = reader["EmployeeNameI"].ToString();
                    item.EmployeeNameII = reader["EmployeeNameII"].ToString();

                    item.TotalQuality = item.PackageQty* item.BQty +item.SQty;

                    item.FrameID = item.FrameID.Substring(item.FrameID.Length - 2);
                    string ChestId = item.FrameID.Substring(0, 1);
                    string FrameID = item.FrameID.Substring(1);

                    item.Position = ChestId + "-" + FrameID + "-" + item.DrawerPos;
                    list.Add(item);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }









        /// <summary>
        /// 回收层数据
        /// 退药数据
        /// 报损数据
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="opuserId"></param>
        /// <returns></returns>
        public List<ExTakingFourInone> GetListOpBackRecycleBreak(string machineId, DateTime beginTime, DateTime endTime, string opuserId)
        {
            List<ExTakingFourInone> List = GetListOpDrugOrdinary(machineId, beginTime, endTime, opuserId);

            return List;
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
            StringBuilder strSql = new StringBuilder();
            strSql.Append("  Select    ");
            strSql.Append("  t.TakingId,  ");
            strSql.Append("  t.OPID,  ");
            strSql.Append("  t.DrawerId,  ");
            strSql.Append("  t.TakingType,  ");
            strSql.Append("  t.DrugId,  ");
            strSql.Append("  t.BatchId,  ");
            strSql.Append("   bach.BatchNo, ");
            strSql.Append("  t.Qty,  ");
            strSql.Append("  (t.Qty-(t.ReturnQty+ t.BreakageQty) ) as  ActualQty, ");
            strSql.Append("  t.ReturnQty,  ");
            strSql.Append("  t.BreakageQty,  ");
            strSql.Append("  t.EmptyQty,  ");
            strSql.Append("  t.DestroyedQty,  ");
            strSql.Append("  t.OpTime,  ");
            strSql.Append("  t.OpStatus,  ");
            strSql.Append("  t.OpUserI,  ");
            strSql.Append("  t.OpUserII,  ");
            strSql.Append("  t.MachineId,  ");
            strSql.Append("   d.DrawerPos,  ");
            strSql.Append("   d.FrameID,  ");
            strSql.Append("   d.DrawerType,  ");
            strSql.Append("   d.BatchID as DrawerBatchID,  ");
            strSql.Append("   d.DrugId as DrawerDrugId,  ");
            strSql.Append("    drug.DrugName,  ");
            strSql.Append("    drug.DrugSPEC,  ");
            strSql.Append("    drug.DrugType,  ");
            strSql.Append("    op.OperationName,  ");
            strSql.Append("    p.PatientID,  ");
            strSql.Append("    p.PatientName,  ");
            strSql.Append("    p.PatientAge,  ");
            strSql.Append("    p.PatientSex,  ");
            strSql.Append("    em.EmployeeName as  EmployeeNameI,  ");
            strSql.Append("    emII.EmployeeName as  EmployeeNameII  ");
            strSql.Append("    from  zdg_takingdrug  as t  ");
            strSql.Append("    LEFT JOIN   ");
            strSql.Append("    zdg_drawer    as d  On d.DrawerID = t.DrawerId  ");
            strSql.Append("    LEFT JOIN      ");
            strSql.Append("    sys_drug      as drug On t.DrugId =  drug.DrugId  ");
            strSql.Append("     LEFT JOIN  ");
            strSql.Append("    sys_drug_batch as bach On t.BatchId =bach.BatchID ");
            strSql.Append("    LEFT JOIN   ");
            strSql.Append("    sys_operation as op  On t.OPID = op.OperationID  ");
            strSql.Append("    LEFT JOIN  ");
            strSql.Append("    sys_patient   as p  On p.PatientID = op.PatientID  ");
            strSql.Append("    LEFT JOIN   ");
            strSql.Append("    sys_user      as   us  On t.OpUserI =us.UserId   ");
            strSql.Append("    LEFT JOIN   ");
            strSql.Append("    sys_employee  em  On us.EmployeeId =em.EmployeeID   ");
            strSql.Append("    LEFT JOIN   ");
            strSql.Append("    sys_user      as   usII  On t.OpUserII =usII.UserId   ");
            strSql.Append("    LEFT JOIN   ");
            strSql.Append("    sys_employee  emII  On usII.EmployeeId =emII.EmployeeID   ");
            strSql.Append("    where    ");
            strSql.Append("    t.TakingType = 2  ");
            strSql.Append("    AND t.OpStatus = 2  "); //已经生成医嘱的信息
            strSql.AppendFormat("  AND t.MachineId = '{0}'  ", machineId);
            strSql.AppendFormat("  AND t.OpUserI  = '{0}'  ", opuserId);
            strSql.AppendFormat("  AND op.OpStatusUpTime   > '{0}'  ", beginTime); //查询生成医嘱的时间
            strSql.AppendFormat("  AND op.OpStatusUpTime   < '{0}'  ", endTime);//查询生成医嘱的时间

            try
            {
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                List<ExTakingFourInone> list = new List<ExTakingFourInone>();
                while (reader.Read())
                {
                    ExTakingFourInone item = new ExTakingFourInone();
                    item.TakingId = reader["TakingId"].ToString();
                    item.OPID = reader["OPID"].ToString();
                    item.DrawerId = reader["DrawerId"].ToString();
                    item.TakingType = Convert.ToInt32(reader["TakingType"]);
                    item.DrugId = reader["DrugId"].ToString();
                    item.BatchId = reader["BatchId"].ToString();
                    item.BatchNo = reader["BatchNo"].ToString();
                    item.Qty = Convert.ToInt32(reader["Qty"]);
                    item.ActualQty = Convert.ToInt32(reader["ActualQty"]);
                    item.ReturnQty = Convert.ToInt32(reader["ReturnQty"]);
                    item.BreakageQty = Convert.ToInt32(reader["BreakageQty"]);
                    item.EmptyQty = Convert.ToInt32(reader["EmptyQty"]);
                    item.DestroyedQty = Convert.ToDecimal(reader["DestroyedQty"]);
                    item.OpTime = Convert.ToDateTime(reader["OpTime"]);
                    item.OpStatus = Convert.ToInt32(reader["OpStatus"]);
                    item.OpUserI = reader["OpUserI"].ToString();
                    item.OpUserII = reader["OpUserII"].ToString();
                    item.MachineId = reader["MachineId"].ToString();
                    item.DrawerPos = reader["DrawerPos"].ToString();
                    item.FrameID = reader["FrameID"].ToString();
                    item.DrawerType = Convert.ToInt32(reader["DrawerType"]);
                    item.DrawerDrugId = reader["DrawerDrugId"].ToString();
                    item.DrawerBatchID = reader["DrawerBatchID"].ToString();
                    item.DrugName = reader["DrugName"].ToString();
                    item.DrugSPEC = reader["DrugSPEC"].ToString();
                    item.DrugType = Convert.ToInt32(reader["DrugType"]);
                    item.OperationName = reader["OperationName"].ToString();
                    item.PatientID = reader["PatientID"].ToString();
                    item.PatientName = reader["PatientName"].ToString();
                    item.PatientAge = Convert.ToInt32(reader["PatientAge"]);
                    item.PatientSex = reader["PatientSex"].ToString();
                    item.EmployeeNameI = reader["EmployeeNameI"].ToString();
                    item.EmployeeNameII = reader["EmployeeNameII"].ToString();

                    item.FrameID = item.FrameID.Substring(item.FrameID.Length - 2);
                    string ChestId = item.FrameID.Substring(0, 1);
                    string FrameID = item.FrameID.Substring(1);

                    item.Position = ChestId + "-" + FrameID + "-" + item.DrawerPos;

                    list.Add(item);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }













        /// <summary>
        /// 获取药品提取数量
        /// </summary>
        /// <param name="machineId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public List<ExTakingFourInone> GetListDrugExtract(string machineId, DateTime beginTime, DateTime endTime)
        {

            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("  Select    ");
                strSql.Append("  t.TakingId,  ");
                strSql.Append("  t.OPID,  ");
                strSql.Append("  t.DrawerId,  ");
                strSql.Append("  t.TakingType,  ");
                strSql.Append("  t.DrugId,  ");
                strSql.Append("  t.BatchId,  ");
                strSql.Append("   bach.BatchNo, ");
                strSql.Append("  t.Qty,  ");
                strSql.Append("  (t.Qty-(t.ReturnQty+ t.BreakageQty) ) as  ActualQty, ");
                strSql.Append("  t.ReturnQty,  ");
                strSql.Append("  t.BreakageQty,  ");
                strSql.Append("  t.EmptyQty,  ");
                strSql.Append("  t.DestroyedQty,  ");
                strSql.Append("  t.OpTime,  ");
                strSql.Append("  t.OpStatus,  ");
                strSql.Append("  t.OpUserI,  ");
                strSql.Append("  t.OpUserII,  ");
                strSql.Append("  t.MachineId,  ");
                strSql.Append("   d.DrawerPos,  ");
                strSql.Append("   d.FrameID,  ");
                strSql.Append("   d.DrawerType,  ");
                strSql.Append("   d.BatchID as DrawerBatchID,  ");
                strSql.Append("   d.DrugId as DrawerDrugId,  ");
                strSql.Append("    drug.DrugName,  ");
                strSql.Append("    drug.DrugSPEC,  ");
                strSql.Append("    drug.DrugType,  ");
                strSql.Append("    op.OperationName,  ");
                strSql.Append("    p.PatientID,  ");
                strSql.Append("    p.PatientName,  ");
                strSql.Append("    p.PatientAge,  ");
                strSql.Append("    p.PatientSex,  ");
                strSql.Append("    em.EmployeeName as  EmployeeNameI,  ");
                strSql.Append("    emII.EmployeeName as  EmployeeNameII  ");
                strSql.Append("    from  zdg_takingdrug  as t  ");
                strSql.Append("    LEFT JOIN   ");
                strSql.Append("    zdg_drawer    as d  On d.DrawerID = t.DrawerId  ");
                strSql.Append("    LEFT JOIN      ");
                strSql.Append("    sys_drug      as drug On t.DrugId =  drug.DrugId  ");
                strSql.Append("     LEFT JOIN  ");
                strSql.Append("    sys_drug_batch as bach On t.BatchId =bach.BatchID ");
                strSql.Append("    LEFT JOIN   ");
                strSql.Append("    sys_operation as op  On t.OPID = op.OperationID  ");
                strSql.Append("    LEFT JOIN  ");
                strSql.Append("    sys_patient   as p  On p.PatientID = op.PatientID  ");
                strSql.Append("    LEFT JOIN   ");
                strSql.Append("    sys_user      as   us  On t.OpUserI =us.UserId   ");
                strSql.Append("    LEFT JOIN   ");
                strSql.Append("    sys_employee  em  On us.EmployeeId =em.EmployeeID   ");
                strSql.Append("    LEFT JOIN   ");
                strSql.Append("    sys_user      as   usII  On t.OpUserII =usII.UserId   ");
                strSql.Append("    LEFT JOIN   ");
                strSql.Append("    sys_employee  emII  On usII.EmployeeId =emII.EmployeeID   ");
                strSql.Append("    where    ");
                strSql.Append("    t.TakingType = 2  ");
                strSql.Append("    AND  t.EmptyQty > 0  ");//空瓶数量大于0
                strSql.Append("    AND t.IsExtract  = 0  "); //没有提取的数量
                strSql.AppendFormat("  AND t.MachineId = '{0}'  ", machineId);
                strSql.AppendFormat("  AND t.OpTime   > '{0}'  ", beginTime);
                strSql.AppendFormat("  AND t.OpTime   < '{0}'  ", endTime);

                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                List<ExTakingFourInone> list = new List<ExTakingFourInone>();
                while (reader.Read())
                {
                    ExTakingFourInone item = new ExTakingFourInone();
                    item.TakingId = reader["TakingId"].ToString();
                    item.OPID = reader["OPID"].ToString();
                    item.DrawerId = reader["DrawerId"].ToString();
                    item.TakingType = Convert.ToInt32(reader["TakingType"]);
                    item.DrugId = reader["DrugId"].ToString();
                    item.BatchId = reader["BatchId"].ToString();
                    item.BatchNo = reader["BatchNo"].ToString();
                    item.Qty = Convert.ToInt32(reader["Qty"]);
                    item.ActualQty = Convert.ToInt32(reader["ActualQty"]);
                    item.ReturnQty = Convert.ToInt32(reader["ReturnQty"]);
                    item.BreakageQty = Convert.ToInt32(reader["BreakageQty"]);
                    item.EmptyQty = Convert.ToInt32(reader["EmptyQty"]);
                    item.DestroyedQty = Convert.ToInt32(reader["DestroyedQty"]);
                    item.OpTime = Convert.ToDateTime(reader["OpTime"]);
                    item.OpStatus = Convert.ToInt32(reader["OpStatus"]);
                    item.OpUserI = reader["OpUserI"].ToString();
                    item.OpUserII = reader["OpUserII"].ToString();
                    item.MachineId = reader["MachineId"].ToString();
                    item.DrawerPos = reader["DrawerPos"].ToString();
                    item.FrameID = reader["FrameID"].ToString();
                    item.DrawerType = Convert.ToInt32(reader["DrawerType"]);
                    item.DrawerDrugId = reader["DrawerDrugId"].ToString();
                    item.DrawerBatchID = reader["DrawerBatchID"].ToString();
                    item.DrugName = reader["DrugName"].ToString();
                    item.DrugSPEC = reader["DrugSPEC"].ToString();
                    item.DrugType = Convert.ToInt32(reader["DrugType"]);
                    item.OperationName = reader["OperationName"].ToString();
                    item.PatientID = reader["PatientID"].ToString();
                    item.PatientName = reader["PatientName"].ToString();
                    item.PatientAge = Convert.ToInt32(reader["PatientAge"]);
                    item.PatientSex = reader["PatientSex"].ToString();
                    item.EmployeeNameI = reader["EmployeeNameI"].ToString();
                    item.EmployeeNameII = reader["EmployeeNameII"].ToString();

                    item.FrameID = item.FrameID.Substring(item.FrameID.Length - 2);
                    string ChestId = item.FrameID.Substring(0, 1);
                    string FrameID = item.FrameID.Substring(1);

                    item.Position = ChestId + "-" + FrameID + "-" + item.DrawerPos;

                    list.Add(item);
                }
                reader.Close();




                StringBuilder strSql1 = new StringBuilder();
                strSql1.Append("  Select    ");
                strSql1.Append("  t.TakingId,  ");
                strSql1.Append("  t.OPID,  ");
                strSql1.Append("  t.DrawerId,  ");
                strSql1.Append("  t.TakingType,  ");
                strSql1.Append("  t.DrugId,  ");
                strSql1.Append("  t.BatchId,  ");
                strSql1.Append("   bach.BatchNo, ");
                strSql1.Append("  t.Qty,  ");
                strSql1.Append("  (t.Qty-(t.ReturnQty+ t.BreakageQty) ) as  ActualQty, ");
                strSql1.Append("  t.ReturnQty,  ");
                strSql1.Append("  t.BreakageQty,  ");
                strSql1.Append("  t.EmptyQty,  ");
                strSql1.Append("  t.DestroyedQty,  ");
                strSql1.Append("  t.OpTime,  ");
                strSql1.Append("  t.OpStatus,  ");
                strSql1.Append("  t.OpUserI,  ");
                strSql1.Append("  t.OpUserII,  ");
                strSql1.Append("  t.MachineId,  ");
                strSql1.Append("   d.DrawerPos,  ");
                strSql1.Append("   d.FrameID,  ");
                strSql1.Append("   d.DrawerType,  ");
                strSql1.Append("   d.BatchID as DrawerBatchID,  ");
                strSql1.Append("   d.DrugId as DrawerDrugId,  ");
                strSql1.Append("    drug.DrugName,  ");
                strSql1.Append("    drug.DrugSPEC,  ");
                strSql1.Append("    drug.DrugType,  ");
                strSql1.Append("    em.EmployeeName as  EmployeeNameI,  ");
                strSql1.Append("    emII.EmployeeName as  EmployeeNameII  ");
                strSql1.Append("    from  zdg_takingdrug  as t  ");
                strSql1.Append("    LEFT JOIN   ");
                strSql1.Append("    zdg_drawer    as d  On d.DrawerID = t.DrawerId  ");
                strSql1.Append("    LEFT JOIN   ");
                strSql1.Append("    sys_drug      as drug On t.DrugId =  drug.DrugId  ");
                strSql1.Append("     LEFT JOIN  ");
                strSql1.Append("    sys_drug_batch as bach On t.BatchId =bach.BatchID ");
                strSql1.Append("    LEFT JOIN   ");
                strSql1.Append("    sys_user      as   us  On t.OpUserI =us.UserId   ");
                strSql1.Append("    LEFT JOIN   ");
                strSql1.Append("    sys_employee  em  On us.EmployeeId =em.EmployeeID   ");
                strSql1.Append("    LEFT JOIN   ");
                strSql1.Append("    sys_user      as   usII  On t.OpUserII =usII.UserId   ");
                strSql1.Append("    LEFT JOIN   ");
                strSql1.Append("    sys_employee  emII  On usII.EmployeeId =emII.EmployeeID   ");
                strSql1.Append("    where      ");
                strSql1.Append("    t.TakingType = 1  ");
                strSql.Append("    AND  t.EmptyQty > 0  ");//空瓶数量大于0
                strSql.Append("    AND t.IsExtract  = 0  "); //没有提取的数量
                strSql1.AppendFormat("  AND t.MachineId = '{0}'  ", machineId);
                strSql1.AppendFormat("  AND t.OpTime   > '{0}'  ", beginTime);
                strSql1.AppendFormat("  AND t.OpTime   < '{0}'  ", endTime);


                MySqlDataReader reader1 = DbHelperMySQL.ExecuteReader(strSql.ToString());

                while (reader1.Read())
                {
                    ExTakingFourInone item = new ExTakingFourInone();
                    item.TakingId = reader1["TakingId"].ToString();
                    item.OPID = reader1["OPID"].ToString();
                    item.DrawerId = reader1["DrawerId"].ToString();
                    item.TakingType = Convert.ToInt32(reader1["TakingType"]);
                    item.DrugId = reader1["DrugId"].ToString();
                    item.BatchId = reader1["BatchId"].ToString();
                    item.BatchNo = reader1["BatchNo"].ToString();
                    item.ActualQty = Convert.ToInt32(reader1["ActualQty"]);
                    item.Qty = Convert.ToInt32(reader1["Qty"]);
                    item.ReturnQty = Convert.ToInt32(reader1["ReturnQty"]);
                    item.BreakageQty = Convert.ToInt32(reader1["BreakageQty"]);
                    item.EmptyQty = Convert.ToInt32(reader1["EmptyQty"]);
                    item.DestroyedQty = Convert.ToInt32(reader1["DestroyedQty"]);
                    item.OpTime = Convert.ToDateTime(reader1["OpTime"]);
                    item.OpStatus = Convert.ToInt32(reader1["OpStatus"]);
                    item.OpUserI = reader1["OpUserI"].ToString();
                    item.OpUserII = reader1["OpUserII"].ToString();
                    item.MachineId = reader1["MachineId"].ToString();
                    item.DrawerPos = reader1["DrawerPos"].ToString();
                    item.FrameID = reader1["FrameID"].ToString();
                    item.DrawerType = Convert.ToInt32(reader1["DrawerType"]);
                    item.DrawerBatchID = reader1["DrawerBatchID"].ToString();
                    item.DrawerDrugId = reader1["DrawerDrugId"].ToString();
                    item.DrugName = reader1["DrugName"].ToString();
                    item.DrugSPEC = reader1["DrugSPEC"].ToString();
                    item.DrugType = Convert.ToInt32(reader1["DrugType"]);
                    item.EmployeeNameI = reader1["EmployeeNameI"].ToString();
                    item.EmployeeNameII = reader1["EmployeeNameII"].ToString();


                    item.FrameID = item.FrameID.Substring(item.FrameID.Length - 2);
                    string ChestId = item.FrameID.Substring(0, 1);
                    string FrameID = item.FrameID.Substring(1);

                    item.Position = ChestId + "-" + FrameID + "-" + item.DrawerPos;
                    list.Add(item);
                }
                reader1.Close();





                return list;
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
        public bool UpDateTakingIsExtract(List<ExTakingFourInone> CurrentDatas)
        {
            List<string> list = new List<string>();
            foreach (var item in CurrentDatas)
            {
                string sql = string.Format("  Update   zdg_takingdrug set IsExtract =1   where TakingId ='{0}'", item.TakingId);
                list.Add(sql);
            }
            try
            {
                int rows = DbHelperMySQL.ExecuteSqlTran(list);
                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
