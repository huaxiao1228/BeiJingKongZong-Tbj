using Hnbc.Access.DbServer.DBUtility;
using Hnbc.Access.IServer;
using Hnbc.Models;
using Hnbc.Tools.Logs;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;
namespace Hnbc.Access.DbServer
{
    public class DsDevmatchSettingServer : IDevmatchsetting
    {
        #region IDevmatchsetting 成员
        public bool AddDevmatchSetting(DsDevmatchSetting model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" INSERT INTO tbj_devmatchsetting (");
                strSql.Append(" MenstruumDrugID,");
                strSql.Append(" ResponseDelayed,");
                strSql.Append(" StickLabelDelayed,");
                strSql.Append(" StickLabelHeight,");
                strSql.Append(" PrintingLeft,");
                strSql.Append(" PrintingRight,");
                strSql.Append(" MachineID,");
                strSql.Append(" BatchSortNum,");
                strSql.Append(" MenstruumDrugSpecName,");
                strSql.Append(" GuoYaoJuLi,");
                strSql.Append(" PiDaiSuDu,");
                strSql.Append(" BaoZhuangCaiZhi,");
                strSql.Append(" ChuFaWeiJu,");
                strSql.Append(" FuZhuPanDuan1,");
                strSql.Append(" FuZhuPanDuan2,");
                strSql.Append(" PrintTime,");
                strSql.Append(" RotateAngle,"); 
                strSql.Append(" BrightnessValue,"); 
                strSql.Append(" ZoomValue,"); 
                strSql.Append(" CutLeft,"); 
                strSql.Append(" CutRight,"); 
                strSql.Append(" CutUp,"); 
                strSql.Append(" CutDown,"); 
                strSql.Append(" PanDuanWeiShu");
                strSql.Append(" )");
                strSql.Append(" VALUES");
                strSql.Append(" (");
                strSql.AppendFormat("'{0}',", model.MenstruumDrugID);//'药品ID',
                strSql.AppendFormat("'{0}',", model.ResponseDelayed);//'感应延时',
                strSql.AppendFormat("'{0}',", model.StickLabelDelayed);//'贴标延时',
                strSql.AppendFormat("'{0}',", model.StickLabelHeight);// '贴标高度',
                strSql.AppendFormat("'{0}',", model.PrintingLeft);//'左边距',
                strSql.AppendFormat("'{0}',", model.PrintingRight);//'右边距',
                strSql.AppendFormat("'{0}',", model.MachineID);//'设备类型ID',
                strSql.AppendFormat("'{0}',", model.BatchSortNum);//'溶媒的排序顺序',
                strSql.AppendFormat("'{0}',", model.MenstruumDrugSpecName);//'溶媒规格和名称（便于开发人员进行规格设置）',
                strSql.AppendFormat("'{0}',", model.GuoYaoJuLi);//'左边距',
                strSql.AppendFormat("'{0}',", model.PiDaiSuDu);//'右边距',                
                strSql.AppendFormat("'{0}',", model.BaoZhuangCaiZhi);//'左边距',
                strSql.AppendFormat("'{0}',", model.ChuFaWeiJu);//'右边距',
                strSql.AppendFormat("'{0}',", model.FuZhuPanDuan1);//'设备类型ID',
                strSql.AppendFormat("'{0}',", model.FuZhuPanDuan2);//'溶媒的排序顺序',
                strSql.AppendFormat("'{0}',", model.PrintTime);//'溶媒的排序顺序',
                strSql.AppendFormat("'{0}',", model.RotateAngle);  // 旋转角度，
                strSql.AppendFormat("'{0}',", model.BrightnessValue);  // 视觉亮度值，
                strSql.AppendFormat("'{0}',", model.ZoomValue);  // 缩放值，
                strSql.AppendFormat("'{0}',", model.CutLeft);  // 裁剪左侧值，
                strSql.AppendFormat("'{0}',", model.CutRight);  // 裁剪右侧值，
                strSql.AppendFormat("'{0}',", model.CutUp);  // 裁剪上侧值，
                strSql.AppendFormat("'{0}',", model.CutDown);  // 裁剪下侧值，
                strSql.AppendFormat("'{0}'", model.PanDuanWeiShu);//'溶媒规格和名称（便于开发人员进行规格设置）',
                strSql.Append(")");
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
                string message = Util.ReturnExceptInfo(ex);
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, message));
                return false;
            }
        }
        ///<summary>
        ///删除一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        public bool DeleteDevmatchSetting(DsDevmatchSetting model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" DELETE");
                strSql.Append(" FROM");
                strSql.Append("	tbj_devmatchsetting");
                strSql.Append(" WHERE");
                strSql.AppendFormat(" (MenstruumDrugID = '{0}')", model.MenstruumDrugID);
                strSql.AppendFormat(" AND (MachineID = '{0}')", model.MachineID);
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
                ServerLog.Instance.MainLog.Error(string.Format("{0}{1}", new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name, Util.ReturnExceptInfo(ex)));
                return false;
            }
        }
        ///<summary>
        ///更新一条记录
        ///</summary>
        ///<param name="model"></param>
        ///<returns></returns>
        public bool UpdateDevmatchSetting(DsDevmatchSetting model)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" UPDATE tbj_devmatchsetting SET ");
                strSql.AppendFormat(" StickLabelHeight='{0}', ", model.StickLabelHeight);
                strSql.AppendFormat(" ResponseDelayed='{0}', ", model.ResponseDelayed);
                strSql.AppendFormat(" StickLabelDelayed='{0}', ", model.StickLabelDelayed);
                strSql.AppendFormat(" BatchSortNum='{0}', ", model.BatchSortNum);
                strSql.AppendFormat(" PrintingLeft='{0}', ", model.PrintingLeft);
                strSql.AppendFormat(" PrintingRight='{0}', ", model.PrintingRight);
                strSql.AppendFormat(" GuoYaoJuLi='{0}',", model.GuoYaoJuLi);
                strSql.AppendFormat(" PiDaiSuDu='{0}',", model.PiDaiSuDu);
                strSql.AppendFormat(" BaoZhuangCaiZhi='{0}',", model.BaoZhuangCaiZhi);
                strSql.AppendFormat(" ChuFaWeiJu='{0}',", model.ChuFaWeiJu);
                strSql.AppendFormat(" FuZhuPanDuan1='{0}',", model.FuZhuPanDuan1);
                strSql.AppendFormat(" FuZhuPanDuan2='{0}',", model.FuZhuPanDuan2);
                strSql.AppendFormat(" PanDuanWeiShu='{0}', ", model.PanDuanWeiShu);
                strSql.AppendFormat(" PrintTime='{0}', ", model.PrintTime);
                strSql.AppendFormat(" BrightnessValue='{0}', ", model.BrightnessValue);
                strSql.AppendFormat(" ZoomValue='{0}', ", model.ZoomValue);
                strSql.AppendFormat(" CutLeft='{0}', ", model.CutLeft);
                strSql.AppendFormat(" CutRight='{0}', ", model.CutRight);
                strSql.AppendFormat(" CutUp='{0}', ", model.CutUp);
                strSql.AppendFormat(" CutDown='{0}', ", model.CutDown);
                strSql.AppendFormat(" RotateAngle='{0}' ", model.RotateAngle);
                strSql.AppendFormat(" WHERE  MenstruumDrugID='{0}' ", model.MenstruumDrugID);
                strSql.AppendFormat(" AND MachineID='{0}' ", model.MachineID);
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
                ServerLog.Instance.MainLog.Error(string.Format("{0};方法名称是：{1}", Util.ReturnExceptInfo(ex), new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name));
                return false;
            }
        }
        public List<DsDevmatchSetting> GetDsDevmatchSettingList(string machineNo)
        {
            try
            {
                List<DsDevmatchSetting> list = new List<DsDevmatchSetting>();
                StringBuilder strSql = new StringBuilder();
                strSql.Append("	SELECT");
                strSql.Append(" jpd.DrugName,");
                strSql.Append(" jpd.DrugGYZZ,");
                strSql.Append(" jpd.DrugSpec,");
                strSql.Append(" jpd.IsVision,");
                strSql.Append(" sp.ProducerName,");
                strSql.Append(" td.BatchSortNum,");
                strSql.Append(" td.MenstruumDrugID,");
                strSql.Append(" td.StickLabelHeight,");
                strSql.Append(" td.PrintingLeft,");
                strSql.Append(" td.PrintingRight,");
                strSql.Append(" td.ResponseDelayed,");
                strSql.Append(" td.StickLabelDelayed,");
                strSql.Append(" td.MachineID,");
                strSql.Append(" td.GuoYaoJuLi,");
                strSql.Append(" td.PiDaiSuDu,");
                strSql.Append(" td.BaoZhuangCaiZhi,");
                strSql.Append(" td.ChuFaWeiJu,");
                strSql.Append(" td.FuZhuPanDuan1,");
                strSql.Append(" td.FuZhuPanDuan2,");
                strSql.Append(" td.PrintTime,");
                strSql.Append(" td.RotateAngle,");
                strSql.Append(" td.BrightnessValue,");
                strSql.Append(" td.ZoomValue,");
                strSql.Append(" td.CutLeft,");
                strSql.Append(" td.CutRight,");
                strSql.Append(" td.CutUp,");
                strSql.Append(" td.CutDown,");
                strSql.Append(" td.PanDuanWeiShu");
                strSql.Append(" FROM");
                strSql.Append(" tbj_devmatchsetting td");
                strSql.Append(" LEFT JOIN (");
                strSql.Append(" SELECT DISTINCT");
                strSql.Append(" dg.DrugID,	");
                strSql.Append(" dg.DrugName,	");
                strSql.Append(" dg.DrugSpec,dg.IsVision, dg.DrugGYZZ, ");
                strSql.Append(" dg.ProducerID	");
                strSql.Append(" FROM");
                strSql.Append(" sys_drug dg 	");
                strSql.Append(" WHERE");
                strSql.Append(" dg.IsMenstruum = '0'	");
                strSql.Append(" ) jpd ON jpd.DrugID = td.MenstruumDrugID");
                strSql.Append(" LEFT JOIN sys_producer sp ON sp.ProducerID = jpd.ProducerID");
                strSql.Append(" WHERE");
                strSql.AppendFormat(" td.MachineID = '{0}'", machineNo);
                strSql.Append(" ORDER BY");
                strSql.Append(" td.BatchSortNum");//溶媒顺序排序
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                //避免重复，申明一个溶媒ID；
                List<string> listMenstruumDrugID = new List<string>();
                while (reader.Read())
                {
                    DsDevmatchSetting model = new DsDevmatchSetting();
                    model.MenstruumDrugID = reader["MenstruumDrugID"].ToString();
                    model.StickLabelHeight = reader["StickLabelHeight"].ToString();
                    model.PrintingLeft = reader["PrintingLeft"].ToString();
                    model.PrintingRight = reader["PrintingRight"].ToString();
                    model.ResponseDelayed = reader["ResponseDelayed"].ToString();
                    model.StickLabelDelayed = reader["StickLabelDelayed"].ToString();
                    model.GuoYaoJuLi = reader["GuoYaoJuLi"].ToString();
                    model.PiDaiSuDu = reader["PiDaiSuDu"].ToString();
                    model.BaoZhuangCaiZhi = reader["BaoZhuangCaiZhi"].ToString();
                    model.ChuFaWeiJu = reader["ChuFaWeiJu"].ToString();
                    model.FuZhuPanDuan1 = reader["FuZhuPanDuan1"].ToString();
                    model.FuZhuPanDuan2 = reader["FuZhuPanDuan2"].ToString();
                    model.PanDuanWeiShu = reader["PanDuanWeiShu"].ToString();
                    model.ProducerName = reader["ProducerName"].ToString();
                    model.DrugName = reader["DrugName"].ToString();
                    model.DrugSpec = reader["DrugSpec"].ToString();
                    model.MachineID = reader["MachineID"].ToString();
                    model.IsVision = reader["IsVision"].ToString();
                    model.DrugGYZZ = reader["DrugGYZZ"].ToString();
                    model.PrintTime =reader["PrintTime"].ToString();
                    model.RotateAngle = Util.TryInt(reader["RotateAngle"].ToString());
                    model.BrightnessValue = Util.TryInt(reader["BrightnessValue"].ToString());
                    model.ZoomValue = Util.TryDouble(reader["ZoomValue"].ToString());
                    model.CutLeft = Util.TryInt(reader["CutLeft"].ToString());
                    model.CutRight = Util.TryInt(reader["CutRight"].ToString());
                    model.CutUp = Util.TryInt(reader["CutUp"].ToString());
                    model.CutDown = Util.TryInt(reader["CutDown"].ToString());
                    model.BatchSortNum = Util.TryInt(reader["BatchSortNum"].ToString());
                    model.MenstruumDrugSpecName = string.Format("{0}  {1}", model.DrugName, model.DrugSpec);
                    //如果有重复溶媒的ID ，不加入进去(因为上面通过处方子表数据读的数据竟然获得的药品数据有重复的，药品ID一样，药品名称不一样)
                    if (listMenstruumDrugID.Contains(model.MenstruumDrugID))
                        continue;
                    list.Add(model);
                    listMenstruumDrugID.Add(model.MenstruumDrugID);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                ServerLog.Instance.MainLog.Error(string.Format("{0};方法名称是：{1}", Util.ReturnExceptInfo(ex), new System.Diagnostics.StackTrace().GetFrame(0).GetMethod().Name));
                return new List<DsDevmatchSetting>();
            }
        }
        #endregion
        #region IDevmatchsetting 成员
        ///<summary>
        ///获取新版配置参数
        ///</summary>
        ///<returns></returns>
        public List<DsDevmatchSetting> GetDetailDsDevmatchSetting()
        {
            try
            {
                List<DsDevmatchSetting> list = new List<DsDevmatchSetting>();
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" SELECT sd.DrugID,");
                strSql.Append("sd.DrugName,");
                strSql.Append("sd.DrugSpec,");
                strSql.Append("sp.ProducerName,");
                strSql.Append(" CASE");
                strSql.Append(" WHEN td.ResponseDelayed=''");
                strSql.Append("OR td.ResponseDelayed IS NULL THEN");
                strSql.Append(" 10"); //给定一个默认值10
                strSql.Append(" ELSE td.ResponseDelayed");
                strSql.Append(" END AS ResponseDelayed,");
                strSql.Append(" CASE");
                strSql.Append(" WHEN td.PrintTime=''");
                strSql.Append("OR td.PrintTime IS NULL THEN");
                strSql.Append(" 10"); //给定一个默认值10
                strSql.Append(" ELSE td.PrintTime");
                strSql.Append(" END AS PrintTime,");
                strSql.Append(" CASE");
                strSql.Append(" WHEN td.StickLabelDelayed=''");
                strSql.Append("OR td.StickLabelDelayed IS NULL THEN  ");
                strSql.Append(" 40    ");//给定一个默认值40
                strSql.Append(" ELSE td.StickLabelDelayed ");
                strSql.Append(" END AS StickLabelDelayed,CASE    ");
                strSql.Append(" WHEN td.StickLabelHeight='' ");
                strSql.Append("OR td.StickLabelHeight IS NULL THEN ");
                strSql.Append(" 15    ");//给定一个默认值15
                strSql.Append(" ELSE td.StickLabelHeight  ");
                strSql.Append(" END AS StickLabelHeight,  ");
                strSql.Append(" CASE  ");
                strSql.Append(" WHEN td.PrintingLeft='' ");
                strSql.Append("OR td.PrintingLeft IS NULL THEN   ");
                strSql.Append(" 15    ");//给定一个默认值15
                strSql.Append(" ELSE td.PrintingLeft    ");
                strSql.Append(" END AS PrintingLeft,CASE");
                strSql.Append(" WHEN td.PrintingRight=''");
                strSql.Append("OR td.PrintingRight IS NULL THEN  ");
                strSql.Append(" 15    ");//给定一个默认值15
                strSql.Append(" ELSE td.PrintingRight   ");
                strSql.Append(" END AS PrintingRight,CASE ");
                strSql.Append(" WHEN td.BatchSortNum='' ");
                strSql.Append("OR td.BatchSortNum IS NULL THEN   ");
                strSql.Append(" 15    ");//给定一个默认值15
                strSql.Append(" ELSE td.BatchSortNum    ");
                strSql.Append(" END AS BatchSortNum,   ");
                strSql.Append("  td.MachineID  ");
                //strSql.Append(" FROM jp_prescription_detail jpd   ");
                strSql.Append("  FROM sys_drug sd   ");
                //strSql.Append(" ON sd.DrugID = jpd.DrugID");
                strSql.Append(" LEFT JOIN sys_producer sp   ");
                strSql.Append(" ON sp.ProducerID = sd.ProducerID ");
                strSql.Append(" LEFT JOIN tbj_devmatchsetting td ");
                strSql.Append(" ON td.MenstruumDrugID = sd.DrugID");
                //strSql.Append(" LEFT JOIN jp_prescription jpp ");
                //strSql.Append(" ON jpp.PrescriptionID = jpd.PrescriptionID ");
                strSql.Append(" WHERE sd.IsMenstruum ='0'   ");
               // strSql.AppendFormat(" and td.MachineID ='{0}'   ", MachineID);
                strSql.Append(" GROUP BY  sd.DrugID");
                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());
                while (reader.Read())
                {
                    DsDevmatchSetting model = new DsDevmatchSetting();
                    model.MenstruumDrugID = reader["DrugID"].ToString();
                    model.StickLabelHeight = reader["StickLabelHeight"].ToString();
                    model.PrintingLeft = reader["PrintingLeft"].ToString();
                    model.PrintingRight = reader["PrintingRight"].ToString();
                    model.PrintTime =reader["PrintTime"].ToString();
                    model.ResponseDelayed = reader["ResponseDelayed"].ToString();
                    model.StickLabelDelayed = reader["StickLabelDelayed"].ToString();
                    model.ProducerName = reader["ProducerName"].ToString();
                    model.DrugName = reader["DrugName"].ToString();
                    model.DrugSpec = reader["DrugSpec"].ToString();
                    model.MachineID = reader["MachineID"].ToString();
                    model.BatchSortNum = Util.TryInt(reader["BatchSortNum"].ToString());
                    model.MenstruumDrugSpecName = string.Format("{0}  {1}", model.DrugName, model.DrugSpec);
                    list.Add(model);
                }
                reader.Close();
                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        ///<summary>
        ///是否存在
        ///</summary>
        ///<param name="ScheduleID"></param>
        ///<returns></returns>
        public bool ExistDsDevmatchSetting(string ScheduleID, string machineId)
        {
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append("select count(1) from tbj_devmatchsetting");
                strSql.Append(" where ");
                strSql.AppendFormat(" MenstruumDrugID = '{0}'  ", ScheduleID);
                strSql.AppendFormat(" AND MachineID = '{0}'  ", machineId);
                return DbHelperMySQL.Exists(strSql.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
