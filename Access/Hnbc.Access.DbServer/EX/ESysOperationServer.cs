using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.EX
{
    public class ESysOperationServer : IESysOperation
    {
        /// <summary>
        /// 获取手术信息
        /// </summary>
        /// <param name="machineId">机器Id</param>
        /// <param name="opStatus">取药状态</param>
        /// <param name="dtBeginTime">开始时间</param>
        /// <param name="dtEndTime">结束时间</param>
        /// <returns></returns>
        public List<ESysOperation> GetESysOperationByTime(string machineId, int opStatus, DateTime dtBeginTime, DateTime dtEndTime, string opuserId = null)
        {
            try
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.Append("       SELECT ");
                strSQL.Append("   COALESCE (op.OperationID, '') AS OperationID, ");
                strSQL.Append("   COALESCE (op.PatientID, '') AS PatientID, ");
                strSQL.Append("   COALESCE (op.DepartmentID, '') AS DepartmentID, ");
                strSQL.Append("   COALESCE (op.RoomNo, '') AS RoomNo, ");
                strSQL.Append("   COALESCE (op.BedNo, '') AS BedNo, ");
                strSQL.Append("   COALESCE (op.OperationTime, NOW()) OperationTime, ");
                strSQL.Append("   COALESCE (op.BodyPosition, '') AS BodyPosition, ");
                strSQL.Append("   COALESCE (op.Anesthesia, '') AS Anesthesia, ");
                strSQL.Append("   COALESCE (op.OperationRoomNo, '') AS OperationRoomNo, ");
                strSQL.Append("   COALESCE (op.OperationRoom, '') AS OperationRoom, ");
                strSQL.Append("   COALESCE (op.OperationBed, '') AS OperationBed, ");
                strSQL.Append("   COALESCE (op.OperationLevel, '') AS OperationLevel, ");
                strSQL.Append("   COALESCE (op.OperationName, '') AS OperationName, ");
                strSQL.Append("   COALESCE (op.OperativeMethods, '') AS OperativeMethods, ");
                strSQL.Append("   COALESCE (op.WoundLevel, '') AS WoundLevel, ");
                strSQL.Append("   COALESCE (op.SpecialExamination, '') AS SpecialExamination, ");
                strSQL.Append("   COALESCE (op.Infection, '') AS Infection, ");
                strSQL.Append("   COALESCE (op.SpecialEquipment, '') AS SpecialEquipment, ");
                strSQL.Append("   COALESCE (op.MachineID, '') AS MachineID, ");
                strSQL.Append("   COALESCE (op.OpUser, '') AS OpUser, ");
                strSQL.Append("   COALESCE (op.OpStatus, '') AS OpStatus, ");
                strSQL.Append("   COALESCE (op.OperationEndTime, NOW()) AS OperationEndTime, ");
                strSQL.Append("   COALESCE (op.OperationStatus, '') AS OperationStatus, ");
                strSQL.Append("   COALESCE (op.IsEnable, '') AS IsEnable, ");
                strSQL.Append("   COALESCE (op.OpStatusUpTime, NOW()) AS OpStatusUpTime, ");
                strSQL.Append("   COALESCE (p.PatientName, '') AS PatientName, ");
                strSQL.Append("   COALESCE (p.HISPatientID, '') AS HISPatientID, ");
                strSQL.Append("   COALESCE (p.PatientNo, '') AS PatientNo, ");
                strSQL.Append("   COALESCE (p.PatientIDCard, '') AS PatientIDCard, ");
                strSQL.Append("   COALESCE (p.PatientSex, '') AS PatientSex, ");
                strSQL.Append("   COALESCE (p.PatientAge, '') AS PatientAge, ");
                strSQL.Append("   COALESCE (p.PatientSSN, '') AS PatientSSN, ");
                strSQL.Append("   COALESCE (p.FamilyPhone, '') AS FamilyPhone, ");
                strSQL.Append("   COALESCE (p.FirstPY, '') AS FirstPY, ");
                strSQL.Append("   COALESCE (org1.OrganizationName, '') AS DepartmentName, ");
                strSQL.Append("   COALESCE (org2.OrganizationName, '') AS RoomNoName, ");
                strSQL.Append("   COALESCE (emp1.EmployeeName, '') AS DoctorID1, ");
                strSQL.Append("   COALESCE (emp2.EmployeeName, '') AS DoctorID2, ");
                strSQL.Append("   COALESCE (emp3.EmployeeName, '') AS DoctorID3, ");
                strSQL.Append("   COALESCE (emp4.EmployeeName, '') AS DoctorID4, ");
                strSQL.Append("   COALESCE (emp5.EmployeeName, '') AS DoctorID5, ");
                strSQL.Append("   COALESCE (emp6.EmployeeName, '') AS DoctorID6, ");
                strSQL.Append("   COALESCE (uemp.EmployeeName, '') AS OpUserEmployeeName ");
                strSQL.Append("   FROM ");
                strSQL.Append("   sys_operation AS op ");
                strSQL.Append("   LEFT JOIN sys_patient AS p ON p.PatientID = op.PatientID ");
                strSQL.Append("   LEFT JOIN sys_organization AS org1 ON org1.OrganizationID = op.DepartmentID ");
                strSQL.Append("   LEFT JOIN sys_organization AS org2 ON org2.OrganizationID = op.RoomNo ");
                strSQL.Append("   LEFT JOIN sys_employee AS emp1 ON emp1.EmployeeID = op.DoctorID1 ");
                strSQL.Append("   LEFT JOIN sys_employee AS emp2 ON emp2.EmployeeID = op.DoctorID2 ");
                strSQL.Append("   LEFT JOIN sys_employee AS emp3 ON emp3.EmployeeID = op.DoctorID3 ");
                strSQL.Append("   LEFT JOIN sys_employee AS emp4 ON emp4.EmployeeID = op.DoctorID4 ");
                strSQL.Append("   LEFT JOIN sys_employee AS emp5 ON emp5.EmployeeID = op.DoctorID5 ");
                strSQL.Append("   LEFT JOIN sys_employee AS emp6 ON emp6.EmployeeID = op.DoctorID6 ");
                strSQL.Append("   LEFT JOIN sys_user AS u ON u.UserId = op.OpUser ");
                strSQL.Append("   LEFT JOIN sys_employee AS uemp ON u.EmployeeId = uemp.EmployeeID ");
                strSQL.Append("   WHERE ");
                strSQL.AppendFormat("   MachineID = '{0}' ", machineId);
                strSQL.AppendFormat("   AND op.OperationTime > '{0}' ", dtBeginTime);
                strSQL.AppendFormat("   AND op.OperationTime < '{0}'  ", dtEndTime);
                strSQL.AppendFormat("   AND op.OpStatus = '{0}'  ", opStatus);
               
                //如果是已经取过药的，则需要根据取药人来判断是否看到数据
                if (opuserId != null)
                {
                    strSQL.AppendFormat("   AND op.OpUser = '{0}'  ", opuserId);
                }


                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSQL.ToString());
                List<ESysOperation> list = new List<ESysOperation>();
                while (reader.Read())
                {
                    ESysOperation item = new ESysOperation();
                    item.OperationID = reader["OperationID"].ToString();
                    item.PatientID = reader["PatientID"].ToString();
                    item.DepartmentID = reader["DepartmentID"].ToString();
                    item.RoomNo = reader["RoomNo"].ToString();
                    item.BedNo = reader["BedNo"].ToString();
                    item.OperationTime = Convert.ToDateTime(reader["OperationTime"]);
                    item.BodyPosition = reader["BodyPosition"].ToString();
                    item.Anesthesia = reader["Anesthesia"].ToString();
                    item.OperationRoomNo = reader["OperationRoomNo"].ToString();
                    item.OperationRoom = reader["OperationRoom"].ToString();
                    item.OperationBed = reader["OperationBed"].ToString();
                    item.OperationLevel = reader["OperationLevel"].ToString();
                    item.OperationName = reader["OperationName"].ToString();
                    item.OperativeMethods = reader["OperativeMethods"].ToString();
                    item.WoundLevel = reader["WoundLevel"].ToString();
                    item.SpecialExamination = reader["SpecialExamination"].ToString();
                    item.Infection = reader["Infection"].ToString();
                    item.SpecialEquipment = reader["SpecialEquipment"].ToString();
                    item.MachineID = reader["MachineID"].ToString();
                    item.OpUser = reader["OpUser"].ToString();
                    item.OpStatus = reader["OpStatus"].ToString();
                    item.OperationEndTime = Convert.ToDateTime(reader["OperationEndTime"]);
                    item.OperationStatus = reader["OperationStatus"].ToString();
                    item.OpStatusUpTime = Convert.ToDateTime(reader["OpStatusUpTime"]);
                    item.PatientName = reader["PatientName"].ToString();
                    item.HISPatientID = reader["HISPatientID"].ToString();
                    item.PatientNo = reader["PatientNo"].ToString();
                    item.PatientIDCard = reader["PatientIDCard"].ToString();
                    item.PatientSex = reader["PatientSex"].ToString();
                    item.PatientAge = reader["PatientAge"].ToString();
                    item.PatientSSN = reader["PatientSSN"].ToString();
                    item.FamilyPhone = reader["FamilyPhone"].ToString();
                    item.FirstPY = reader["FirstPY"].ToString();
                    item.DepartmentName = reader["DepartmentName"].ToString();
                    item.RoomNoName = reader["RoomNoName"].ToString();
                    item.DoctorID1 = reader["DoctorID1"].ToString();
                    item.DoctorID2 = reader["DoctorID2"].ToString();
                    item.DoctorID3 = reader["DoctorID3"].ToString();
                    item.DoctorID4 = reader["DoctorID4"].ToString();
                    item.DoctorID5 = reader["DoctorID5"].ToString();
                    item.DoctorID6 = reader["DoctorID6"].ToString();
                    item.OpUserEmployeeName = reader["OpUserEmployeeName"].ToString();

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
        /// 已经取药的手术信息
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
                int opStatus = 1; //表示已经取药
                return GetESysOperationByTime(machineId, opStatus, dtBeginTime, dtEndTime, opuserId);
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
        public List<ESysOperation> GetESysOperationNotTaking(string machineId, DateTime dtBeginTime, DateTime dtEndTime)
        {
            try
            {
                int opStatus = 0; //表示未取药
                return GetESysOperationByTime(machineId, opStatus, dtBeginTime, dtEndTime);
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
        public bool UpDataESysOperationOpStatus(string opId, int opStatus, string userId)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("  Update  sys_operation set OpStatus ='{0}' , OpUser ='{1}',OpStatusUpTime =  NOW()   where  OperationID ='{2}'", opStatus, userId, opId);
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




    }
}
