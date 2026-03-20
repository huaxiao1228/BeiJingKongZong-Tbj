using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{

    /// <summary>
    /// 手术信息
    /// </summary>
    [Serializable]
    public partial class ESysOperation
    {
        public ESysOperation()
        { }
        #region Model
        private string _operationid;
        private string _patientid;
        private string _departmentid;
        private string _roomno;
        private string _bedno;
        private DateTime _operationtime;
        private string _bodyposition;
        private string _anesthesia;
        private string _operationroomno;
        private string _operationroom;
        private string _operationbed;
        private string _operationlevel;
        private string _operationname;
        private string _operativemethods;
        private string _woundlevel="1";
        private string _specialexamination;
        private string _infection;
        private string _specialequipment;
        private string _machineid;
        private string _opuser;
        private string _opstatus;
        private DateTime _operationendtime;
        private string _operationstatus;
        private DateTime _opstatusuptime;
        private string _patientname;
        private string _hispatientid;
        private string _patientno;
        private string _patientidcard;
        private string _patientsex;
        private string _patientage;
        private string _patientssn;
        private string _familyphone;
        private string _firstpy;
        private string _departmentname;
        private string _roomnoname;
        private string _doctorid1;
        private string _doctorid2;
        private string _doctorid3;
        private string _doctorid4;
        private string _doctorid5;
        private string _doctorid6;
        private string _opuseremployeename;
        /// <summary>
        /// 手术信息Id（如果是自己建立则为UID，如果对接数据为HISOpID）
        /// </summary>
        public string OperationID
        {
            set { _operationid = value; }
            get { return _operationid; }
        }
        /// <summary>
        /// 患者Id
        /// </summary>
        public string PatientID
        {
            set { _patientid = value; }
            get { return _patientid; }
        }
        /// <summary>
        /// 部门Id
        /// </summary>
        public string DepartmentID
        {
            set { _departmentid = value; }
            get { return _departmentid; }
        }
        /// <summary>
        /// 病区号码
        /// </summary>
        public string RoomNo
        {
            set { _roomno = value; }
            get { return _roomno; }
        }
        /// <summary>
        /// 病区-病床号
        /// </summary>
        public string BedNo
        {
            set { _bedno = value; }
            get { return _bedno; }
        }
        /// <summary>
        /// 手术时间(预计)
        /// </summary>
        public DateTime OperationTime
        {
            set { _operationtime = value; }
            get { return _operationtime; }
        }
        /// <summary>
        /// 体位置
        /// </summary>
        public string BodyPosition
        {
            set { _bodyposition = value; }
            get { return _bodyposition; }
        }
        /// <summary>
        /// 麻醉方式
        /// </summary>
        public string Anesthesia
        {
            set { _anesthesia = value; }
            get { return _anesthesia; }
        }
        /// <summary>
        /// 手术间号码
        /// </summary>
        public string OperationRoomNo
        {
            set { _operationroomno = value; }
            get { return _operationroomno; }
        }
        /// <summary>
        /// 手术间名称
        /// </summary>
        public string OperationRoom
        {
            set { _operationroom = value; }
            get { return _operationroom; }
        }
        /// <summary>
        /// 手术台号
        /// </summary>
        public string OperationBed
        {
            set { _operationbed = value; }
            get { return _operationbed; }
        }
        /// <summary>
        /// 手术等级
        /// </summary>
        public string OperationLevel
        {
            set { _operationlevel = value; }
            get { return _operationlevel; }
        }
        /// <summary>
        /// 手术名称
        /// </summary>
        public string OperationName
        {
            set { _operationname = value; }
            get { return _operationname; }
        }
        /// <summary>
        /// 手术方式
        /// </summary>
        public string OperativeMethods
        {
            set { _operativemethods = value; }
            get { return _operativemethods; }
        }
        /// <summary>
        /// 切口等级
        /// </summary>
        public string WoundLevel
        {
            set { _woundlevel = value; }
            get { return _woundlevel; }
        }
        /// <summary>
        /// 特殊检查
        /// </summary>
        public string SpecialExamination
        {
            set { _specialexamination = value; }
            get { return _specialexamination; }
        }
        /// <summary>
        /// 感染筛查
        /// </summary>
        public string Infection
        {
            set { _infection = value; }
            get { return _infection; }
        }
        /// <summary>
        /// 特殊器械
        /// </summary>
        public string SpecialEquipment
        {
            set { _specialequipment = value; }
            get { return _specialequipment; }
        }
        /// <summary>
        /// 机器编号
        /// </summary>
        public string MachineID
        {
            set { _machineid = value; }
            get { return _machineid; }
        }
        /// <summary>
        /// 取药操作人
        /// </summary>
        public string OpUser
        {
            set { _opuser = value; }
            get { return _opuser; }
        }
        /// <summary>
        /// 取药状态
        /// 0、刚创建
        /// 1、已经取药
        /// 2、已经生成医嘱
        /// </summary>
        public string OpStatus
        {
            set { _opstatus = value; }
            get { return _opstatus; }
        }
        /// <summary>
        /// 手术结束时间
        /// </summary>
        public DateTime OperationEndTime
        {
            set { _operationendtime = value; }
            get { return _operationendtime; }
        }
        /// <summary>
        /// 手术状态
        /// </summary>
        public string OperationStatus
        {
            set { _operationstatus = value; }
            get { return _operationstatus; }
        }

        /// <summary>
        ///取药时间、生成医嘱时间
        ///实时更新
        /// </summary>
        public DateTime OpStatusUpTime
        {
            set { _opstatusuptime = value; }
            get { return _opstatusuptime; }
        }
        /// <summary>
        /// 患者名称
        /// </summary>
        public string PatientName
        {
            set { _patientname = value; }
            get { return _patientname; }
        }
        /// <summary>
        /// 患者His编号
        /// </summary>
        public string HISPatientID
        {
            set { _hispatientid = value; }
            get { return _hispatientid; }
        }
        /// <summary>
        /// 患者病历（住院号）
        /// </summary>
        public string PatientNo
        {
            set { _patientno = value; }
            get { return _patientno; }
        }
        /// <summary>
        /// 患者省份证号
        /// </summary>
        public string PatientIDCard
        {
            set { _patientidcard = value; }
            get { return _patientidcard; }
        }
        /// <summary>
        /// 患者性别
        /// </summary>
        public string PatientSex
        {
            set { _patientsex = value; }
            get
            {
                if (_patientsex == "1")
                    return "男";
                else
                {
                    return "女";
                }
            }
        }
        /// <summary>
        /// 患者年龄
        /// </summary>
        public string PatientAge
        {
            set { _patientage = value; }
            get { return _patientage; }
        }
        /// <summary>
        /// 患者门诊号（患者社保号）
        /// </summary>
        public string PatientSSN
        {
            set { _patientssn = value; }
            get { return _patientssn; }
        }
        /// <summary>
        /// 患者电话
        /// </summary>
        public string FamilyPhone
        {
            set { _familyphone = value; }
            get { return _familyphone; }
        }
        /// <summary>
        /// 患者首字母拼音缩写
        /// </summary>
        public string FirstPY
        {
            set { _firstpy = value; }
            get { return _firstpy; }
        }
        /// <summary>
        /// 部门科室
        /// </summary>
        public string DepartmentName
        {
            set { _departmentname = value; }
            get { return _departmentname; }
        }
        /// <summary>
        /// 病区名称
        /// </summary>
        public string RoomNoName
        {
            set { _roomnoname = value; }
            get { return _roomnoname; }
        }
        /// <summary>
        /// 手术医生
        /// </summary>
        public string DoctorID1
        {
            set { _doctorid1 = value; }
            get { return _doctorid1; }
        }
        /// <summary>
        /// 助手1
        /// </summary>
        public string DoctorID2
        {
            set { _doctorid2 = value; }
            get { return _doctorid2; }
        }
        /// <summary>
        /// 助手2
        /// </summary>
        public string DoctorID3
        {
            set { _doctorid3 = value; }
            get { return _doctorid3; }
        }
        /// <summary>
        /// 麻醉医生
        /// </summary>
        public string DoctorID4
        {
            set { _doctorid4 = value; }
            get { return _doctorid4; }
        }
        /// <summary>
        /// 洗手护士
        /// </summary>
        public string DoctorID5
        {
            set { _doctorid5 = value; }
            get { return _doctorid5; }
        }
        /// <summary>
        /// 巡回护士
        /// </summary>
        public string DoctorID6
        {
            set { _doctorid6 = value; }
            get { return _doctorid6; }
        }
        /// <summary>
        /// 操作人
        /// </summary>
        public string OpUserEmployeeName
        {
            set { _opuseremployeename = value; }
            get { return _opuseremployeename; }
        }
        #endregion Model

    }


}
