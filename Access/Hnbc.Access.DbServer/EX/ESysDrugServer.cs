using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.EX
{
    public class ESysDrugServer : IESysDrug
    {
        /// <summary>
        /// 获取所有的药品
        /// </summary>
        /// <returns></returns>
        public List<ESysDrug> GetESysDrugALL()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(" select ");
                sb.Append(" coalesce(sd.HISDrugID ,'') as HISDrugID, ");
                sb.Append(" coalesce(sd.DrugID ,'') as DrugID, ");
                sb.Append(" coalesce(sd.BarCode ,'') as BarCode, ");
                sb.Append(" coalesce(sd.DrugName ,'') as DrugName, ");
                sb.Append(" coalesce(sd.DrugSPEC ,'') as DrugSPEC, ");
                sb.Append(" coalesce(sd.ProducerID ,'') as ProducerID, ");
                sb.Append(" coalesce(sd.DrugUnit ,'') as DrugUnit, ");
                sb.Append(" coalesce(sd.DrugForm ,1)  as  DrugForm, ");
                sb.Append(" coalesce(sd.DrugType ,1) as  DrugType, ");
                sb.Append(" coalesce(sd.DrugPrice ,0) as  DrugPrice, ");
                sb.Append(" coalesce(sd.DrugLevel , 1) as  DrugLevel, ");
                sb.Append(" coalesce(sd.FirstPY ,'') as FirstPY, ");
                sb.Append(" coalesce(sd.Length ,0) as Length, ");
                sb.Append(" coalesce(sd.Width,0) as Width, ");
                sb.Append(" coalesce(sd.Height,0) as Height, ");
                sb.Append(" coalesce(sd.DrugGYZZ ,'') as DrugGYZZ, ");
                sb.Append(" coalesce(sd.DrugWeight ,0) as DrugWeight, ");
                sb.Append(" coalesce(sd.LotNo ,0)  as LotNo, ");
                sb.Append(" coalesce(p.HISProducerID,'') as HISProducerID, ");
                sb.Append(" coalesce(p.ProducerName ,'') as ProducerName ");
                sb.Append(" from  sys_drug  as sd ");
                sb.Append(" LEFT JOIN  ");
                sb.Append(" sys_producer  as p On p.ProducerID = sd.ProducerID ");
                sb.Append(" where  sd.IsEnable =1 ");

                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sb.ToString());
                List<ESysDrug> list = new List<ESysDrug>();
                while (reader.Read())
                {
                    ESysDrug item = new ESysDrug();
                    item.HISDrugID = reader["HISDrugID"].ToString();
                    item.DrugID = reader["DrugID"].ToString();
                    item.BarCode = reader["BarCode"].ToString();
                    item.DrugName = reader["DrugName"].ToString();
                    item.DrugSPEC = reader["DrugSPEC"].ToString();
                    item.ProducerID = reader["ProducerID"].ToString();
                    item.DrugUnit = reader["DrugUnit"].ToString();
                    item.DrugForm = reader["DrugForm"].ToString();
                    item.DrugType = Convert.ToInt32(reader["DrugType"]);
                    item.DrugPrice = Convert.ToDecimal(reader["DrugPrice"]);
                    item.DrugLevel = Convert.ToInt32(reader["DrugLevel"]);
                    item.FirstPY = reader["FirstPY"].ToString();
                    item.Length = Convert.ToInt32(reader["Length"]);
                    item.Width = Convert.ToInt32(reader["Width"]);
                    item.Height = Convert.ToInt32(reader["Height"]);
                    item.DrugGYZZ = reader["DrugGYZZ"].ToString();
                    item.DrugWeight = Convert.ToInt32(reader["DrugWeight"]);
                    item.LotNo = reader["LotNo"].ToString();
                    item.HISProducerId = reader["HISProducerId"].ToString();
                    item.ProducerName = reader["ProducerName"].ToString();
                    list.Add(item);
                }
                reader.Close();

                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return new List<ESysDrug>();
        }

        /// <summary>
        /// 根据药品获取批号
        /// </summary>
        /// <returns></returns>
        public List<ESysDrugBatch> GetESysDrugBatchByDrugId(string drugId)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("  select ");
                sb.Append(" b.BatchID as BatchID, ");
                sb.Append(" b.DrugID as DrugID, ");
                sb.Append(" coalesce(b.AvailableDate , NOW()) as AvailableDate, ");
                sb.Append(" coalesce(b.ProductionDate ,NOW()) as ProductionDate, ");
                sb.Append(" coalesce(b.BatchNo,'') as BatchNo, ");
                sb.Append(" coalesce(b.SafetyRange ,0) as SafetyRange, ");
                sb.Append(" coalesce(PackageQty,0) as PackageQty ");
                sb.Append(" from  sys_drug_batch  as b ");
                sb.AppendFormat(" where b.DrugID ='{0}' ", drugId);

                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(sb.ToString());
                List<ESysDrugBatch> list = new List<ESysDrugBatch>();
                while (reader.Read())
                {
                    ESysDrugBatch item = new ESysDrugBatch();
                    item.AvailableDate = Convert.ToDateTime(reader["AvailableDate"]);
                    item.BatchID = reader["BatchID"].ToString();
                    item.BatchNo = reader["BatchNo"].ToString();
                    item.DrugID = reader["DrugID"].ToString();
                    item.PackageQty = Convert.ToInt32(reader["PackageQty"]);
                    item.ProductionDate = Convert.ToDateTime(reader["ProductionDate"]);
                    item.SafetyRange = Convert.ToInt32(reader["SafetyRange"]);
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
        /// 新增批号
        /// </summary>
        /// <param name="drugBatch">批号对象</param>
        /// <returns></returns>
        public bool AddESysDrugBatch(ESysDrugBatch drugBatch)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from sys_drug_batch");
            strSql.AppendFormat(" where DrugID='{0}'  and BatchNo ='{1}' ", drugBatch.DrugID, drugBatch.BatchNo);

            //不存在 则Insert
            if (!DbHelperMySQL.Exists(strSql.ToString()))
            {
                drugBatch.BatchID = Guid.NewGuid().ToString("N");
                StringBuilder sb = new StringBuilder();
                sb.Append(" INSERT INTO sys_drug_batch ( BatchID ,DrugID ,BatchNo ,ProductionDate ,AvailableDate ,SafetyRange ,PackageQty ) ");
                sb.AppendFormat(" VALUES ('{0}','{1}','{2}','{3}','{4}',{5},{6}) ",
                                drugBatch.BatchID,
                                drugBatch.DrugID,
                                drugBatch.BatchNo,
                                drugBatch.ProductionDate,
                                drugBatch.AvailableDate,
                                drugBatch.SafetyRange,
                                drugBatch.PackageQty);


                int rows = DbHelperMySQL.ExecuteSql(sb.ToString());

                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                //如果存 在成功
                return true;
            }
        }



 
    }
}
