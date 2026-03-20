using Hnbc.Access.IServer.EX;
using Hnbc.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Access.DbServer.EX
{
    public class ExDrawerServer : IExDrawer
    {

        /// <summary>
        /// 根据机器Id获取药盒信息
        /// 此函数返回集合List 和字典Dictionary
        /// 因为为引用类型所以里面存储了共同的对象，
        /// 更改一个值，另一个也会改变
        /// </summary>
        /// <param name="machineid">机器Id</param>
        /// <param name="dicDgDrawer">由于是引用类型，所以需要此属性为Out</param>
        /// <returns></returns>
        public List<ExDrawer> GetDrawerByMachineId(string machineid, Dictionary<string, ExDrawer> dicDgDrawer)
        {
            List<ExDrawer> listMsDrawer = new List<ExDrawer>();
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" select ");
                strSql.Append(" coalesce(drawer.BatchID,'')      as BatchID , ");
                strSql.Append(" coalesce(drawer.DrawerID,0)      as DrawerID , ");
                strSql.Append(" coalesce(drawer.MachineID ,'')   as MachineID, ");
                strSql.Append(" coalesce(drawer.FrameID ,'')     as FrameID, ");
                strSql.Append(" coalesce(drawer.DrawerPos ,'')   as DrawerPos, ");
                strSql.Append(" coalesce(drawer.DrawerType ,0)   as DrawerType, ");
                strSql.Append(" COALESCE (drawer.ChestId, '') AS ChestId, ");
                strSql.Append(" COALESCE (drawer.SQuality, 0) AS SQuality, ");
                strSql.Append(" COALESCE (drawer.BQuality, 0) AS BQuality, ");
                strSql.Append(" coalesce(drawer.AlarmNum ,5)     as AlarmNum, ");
                strSql.Append(" coalesce(drawer.DrugID,'')       as DrugID, ");
                strSql.Append(" coalesce(drug.HISDrugID, '')     as HISDrugID, ");
                strSql.Append(" coalesce(drug.BarCode, '')       as BarCode, ");
                strSql.Append(" coalesce(drug.DrugSPEC, '')      as DrugSPEC, ");
                strSql.Append(" coalesce(drug.DrugName, '')      as DrugName, ");
                strSql.Append(" coalesce(drug.ProducerID, '')    as ProducerID, ");
                strSql.Append(" coalesce(drug.DrugUnit, '')      as DrugUnit, ");
                strSql.Append(" coalesce(drug.DrugType, 1)       as DrugType, ");
                strSql.Append(" coalesce(drug.DrugPrice,0)       as DrugPrice, ");
                strSql.Append(" coalesce(drug.DrugLevel,1)       as DrugLevel, ");
                strSql.Append(" coalesce(drug.FirstPY, '')       as FirstPY, ");
                strSql.Append(" coalesce(drug.DrugGYZZ, '')      as DrugGYZZ, ");
                strSql.Append(" coalesce(batch.BatchNo, '')      as BatchNo, ");
                strSql.Append(" coalesce(batch.ProductionDate, NOW()) as  ProductionDate, ");
                strSql.Append(" coalesce(batch.AvailableDate, NOW())  as  AvailableDate, ");
                strSql.Append(" coalesce(batch.PackageQty, 0)  as  PackageQty, ");
                strSql.Append(" coalesce(sp.ProducerName,'')          as  ProducerName ");
                strSql.Append(" from dg_drawer  as drawer  ");
                strSql.Append(" LEFT JOIN  ");
                strSql.Append(" sys_drug        as drug   On drug.DrugID =drawer.DrugID  ");
                strSql.Append("  LEFT JOIN  ");
                strSql.Append(" sys_drug_batch  as batch  On  batch.BatchID = drawer.BatchID  ");
                strSql.Append(" LEFT JOIN  ");
                strSql.Append(" sys_producer    as sp     On sp.ProducerID  = drug.ProducerID ");
                strSql.Append(" where  ");
                strSql.AppendFormat(" drawer.MachineID ='{0}'", machineid);


                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());

                while (reader.Read())
                {
                    ExDrawer item = new ExDrawer();



                    item.BatchID = reader["BatchID"].ToString();
                    item.DrawerID = reader["DrawerID"].ToString();
                    item.MachineID = reader["MachineID"].ToString();
                    item.FrameID = reader["FrameID"].ToString();
                    item.DrawerPos = reader["DrawerPos"].ToString();
                    item.ChestId = reader["ChestId"].ToString();
                    item.DrawerType = Convert.ToInt32(reader["DrawerType"]);

                    item.SQuality = Convert.ToInt32(reader["SQuality"]);
                    item.BQuality = Convert.ToInt32(reader["BQuality"]);

                    item.AlarmNum = Convert.ToInt32(reader["AlarmNum"]);
                    item.DrugID = reader["DrugID"].ToString();
                    item.HISDrugID = reader["HISDrugID"].ToString();
                    item.BarCode = reader["BarCode"].ToString();
                    item.DrugSPEC = reader["DrugSPEC"].ToString();
                    item.DrugName = reader["DrugName"].ToString();
                    item.ProducerID = reader["ProducerID"].ToString();
                    item.DrugUnit = reader["DrugUnit"].ToString();
                    item.DrugType = Convert.ToInt32(reader["DrugType"]);
                    item.DrugPrice = Convert.ToDecimal(reader["DrugPrice"]);
                    item.DrugLevel = Convert.ToInt32(reader["DrugLevel"]);
                    item.FirstPY = reader["FirstPY"].ToString();
                    item.DrugGYZZ = reader["DrugGYZZ"].ToString();
                    item.BatchNo = reader["BatchNo"].ToString();
                    item.ProductionDate = Convert.ToDateTime(reader["ProductionDate"]);
                    item.AvailableDate = Convert.ToDateTime(reader["AvailableDate"]);
                    item.PackageQty = Convert.ToInt32(reader["PackageQty"]);
                    item.ProducerName = reader["ProducerName"].ToString();
                    item.TotalQuality = (item.BQuality * item.PackageQty) + item.SQuality;
                    item.Position = item.ChestId + "-" + item.FrameID + "-" + item.DrawerPos;

                    listMsDrawer.Add(item);
                    dicDgDrawer.Add(item.Position, item);
                }
                reader.Close();

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listMsDrawer;
        }


        /// <summary>
        /// 修改药盒信息;
        /// 特指上架或者下架
        /// </summary>
        /// <param name="drawer"></param>
        /// <returns></returns>
        public Boolean UpdateExDrawer(ExDrawer drawer)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("  Update  dg_drawer set DrugID ='{0}' , BatchID ='{1}' ,AlarmNum ='{2}'  where  DrawerID ='{3}'"
               , drawer.DrugID, drawer.BatchID, drawer.AlarmNum, drawer.DrawerID);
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
        /// 更新库存
        /// Qty
        /// </summary>
        /// <param name="drawer"></param>
        /// <returns></returns>
        public Boolean UpdateDrawerQuantity(ExDrawer drawer)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("  Update  dg_drawer set Quantity ={0}   where  DrawerID ='{1}'"
               , drawer.SQuality, drawer.DrawerID);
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
        /// 统计库存
        /// </summary>
        /// <param name="machineId"></param>
        /// <returns></returns>
        public List<ExDrawer> GetExDrawerGrupByDrugId(string machineId)
        {
            List<ExDrawer> listMsDrawer = new List<ExDrawer>();
            try
            {
                StringBuilder strSql = new StringBuilder();
                strSql.Append(" select ");
                strSql.Append(" coalesce(drawer.MachineID ,'')   as MachineID, ");
                strSql.Append(" SUM(coalesce(drawer.BQuality ,0)) as BQuality, ");
                strSql.Append(" SUM(coalesce(drawer.SQuality ,0)) as SQuality, ");
                strSql.Append(" coalesce(drawer.DrugID,'')       as DrugID, ");
                strSql.Append(" coalesce(drug.HISDrugID, '')     as HISDrugID, ");
                strSql.Append(" coalesce(drug.BarCode, '')       as BarCode, ");
                strSql.Append(" coalesce(drug.DrugSPEC, '')      as DrugSPEC, ");
                strSql.Append(" coalesce(drug.DrugName, '')      as DrugName, ");
                strSql.Append(" coalesce(drug.ProducerID, '')    as ProducerID, ");
                strSql.Append(" coalesce(cay.DictionaryValue, '')      as DrugUnit, ");
                strSql.Append(" coalesce(drug.DrugType, 1)       as DrugType, ");
                strSql.Append(" coalesce(drug.DrugPrice,0)       as DrugPrice, ");
                strSql.Append(" coalesce(drug.DrugLevel,1)       as DrugLevel, ");
                strSql.Append(" coalesce(drug.FirstPY, '')       as FirstPY, ");
                strSql.Append(" coalesce(drug.DrugGYZZ, '')      as DrugGYZZ, ");
                strSql.Append(" COALESCE (batch.BatchNo,'') as BatchNo ,");
                strSql.Append(" COALESCE (batch.PackageQty,'') as PackageQty,");
                strSql.Append(" coalesce(sp.ProducerName,'')          as  ProducerName ");
                strSql.Append(" from dg_drawer  as drawer  ");
                strSql.Append(" LEFT JOIN  ");
                strSql.Append(" sys_drug        as drug   On drug.DrugID =drawer.DrugID  ");
                strSql.Append("  LEFT JOIN sys_drug_batch as batch On batch.BatchID =drawer.BatchId ");
                strSql.Append(" LEFT JOIN  ");
                strSql.Append(" sys_producer    as sp     On sp.ProducerID  = drug.ProducerID ");
                //增加规格信息
                strSql.Append("  LEFT JOIN  ");
                strSql.Append("(  ");
                strSql.Append("SELECT sdc.DictionaryValue,sdc.DictionaryKey,sd.`Code` FROM sys_dictionary sdc  LEFT JOIN  sys_dictionary_category sd ON sd.CategoryID = sdc.CategoryID where  sd.Code = 'DW' ");
                strSql.Append(")  ");
                strSql.Append(" as cay On drug.DrugUnit = cay.DictionaryKey  ");

                strSql.Append(" where  ");
                strSql.AppendFormat(" drawer.MachineID ='{0}'", machineId);
                strSql.Append(" and drawer.DrugID<>'0' And drawer.DrugID is not NULL  And drawer.DrugID<>'' ");
                strSql.Append(" GROUP BY drawer.DrugID ");

                MySqlDataReader reader = DbHelperMySQL.ExecuteReader(strSql.ToString());

                while (reader.Read())
                {
                    ExDrawer item = new ExDrawer();
                    item.MachineID = reader["MachineID"].ToString();
                    item.BQuality = Convert.ToInt32(reader["BQuality"]);
                    item.SQuality = Convert.ToInt32(reader["SQuality"]);
                 
                    item.DrugID = reader["DrugID"].ToString();
                    item.HISDrugID = reader["HISDrugID"].ToString();
                    item.BarCode = reader["BarCode"].ToString();
                    item.DrugSPEC = reader["DrugSPEC"].ToString();
                    item.DrugName = reader["DrugName"].ToString();
                    item.ProducerID = reader["ProducerID"].ToString();
                    item.DrugUnit = reader["DrugUnit"].ToString();
                    item.DrugType = Convert.ToInt32(reader["DrugType"]);
                    item.DrugPrice = Convert.ToDecimal(reader["DrugPrice"]);
                    item.DrugLevel = Convert.ToInt32(reader["DrugLevel"]);
                    item.FirstPY = reader["FirstPY"].ToString();
                    item.DrugGYZZ = reader["DrugGYZZ"].ToString();
                    item.ProducerName = reader["ProducerName"].ToString();
                     item.BatchNo =reader["BatchNo"].ToString();
                    item.PackageQty =Convert.ToInt32( reader["PackageQty"]);
                    item.TotalQuality = (item.BQuality * item.PackageQty) + item.SQuality;
                    listMsDrawer.Add(item);

                }
                reader.Close();

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listMsDrawer;
        }
    }
}
