using Hnbc.Tools.Logs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Hnbc.DSMain.Common
{
    public class PrescriptionCallBack
    {

        /// <summary>
        /// 昆明儿童医院回传
        ///GetHcBiaoqians   传入的参数：
        ///@UserGH		varchar(20),	--用户工号
        ///@RQ			varchar(10),	--日期
        ///@CurKeShiBH	varchar(20),	--当前选中的科室编号
        ///@CurPiCiS    varchar(20) ,   --当前选中的批次
        ///@HisBarCode	varchar(100)	--条码 
        ///返回参数：
        ///提示
        ///拦截
        ///语音
        /// </summary>
        public string CheckPre(string UserGH, string RQ, string CurKeShiBH, string CurPiCiS, string HisBarCode)
        {
            string Result = string.Empty;
            using (SqlConnection connection = new SqlConnection(ConfigUtil.Instance.OracleConnectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("GetHcBiaoqians", connection);

                    cmd.Parameters.Add("@UserGH", SqlDbType.VarChar, 100);
                    cmd.Parameters["@UserGH"].Value = UserGH;
                    cmd.Parameters["@UserGH"].Direction = ParameterDirection.Input;

                    cmd.Parameters.Add("@RQ", SqlDbType.VarChar, 100);
                    cmd.Parameters["@RQ"].Value = RQ;
                    cmd.Parameters["@RQ"].Direction = ParameterDirection.Input;

                    cmd.Parameters.Add("@CurKeShiBH", SqlDbType.VarChar, 100);
                    cmd.Parameters["@CurKeShiBH"].Value = CurKeShiBH;
                    cmd.Parameters["@CurKeShiBH"].Direction = ParameterDirection.Input;

                    cmd.Parameters.Add("@CurPiCiS", SqlDbType.VarChar, 100);
                    cmd.Parameters["@CurPiCiS"].Value = CurPiCiS;
                    cmd.Parameters["@CurPiCiS"].Direction = ParameterDirection.Input;

                    cmd.Parameters.Add("@HisBarCode", SqlDbType.VarChar, 100);
                    cmd.Parameters["@HisBarCode"].Value = HisBarCode;
                    cmd.Parameters["@HisBarCode"].Direction = ParameterDirection.Input;

                    cmd.Connection = connection;
                    cmd.CommandType = CommandType.StoredProcedure;//这里标识调用类型
                    SqlDataReader dr = cmd.ExecuteReader(); //执行SQL语句,返回结果集合
                    //int rerows = cmd.ExecuteNonQuery();//执行SQL语句,受影响的行数
                    while (dr.Read())
                    {
                        //返回结果处理
                        Result = dr["提示"].ToString();
                    }
                    dr.Close(); //关闭执行

                    return Result;

                }
                catch (Exception ex)
                {

                    Result = ex.Message;
                }
                finally
                {
                    connection.Close(); //关闭数据库
                }
                return Result;

            }


        }

        /// <summary>
        /// 驻马店中心医院回传
        /// </summary>
        /// <param name="opUser">员工工号</param>
        /// <param name="time">日期(10位)</param>
        /// <param name="ipAddress">ip地址</param>
        /// <param name="barcode">条码</param>
        /// <param name="result">回传信息：成功；失败:失败原因</param>
        public void zmdZXPreSD(string opUser, string time, string ipAddress, string barcode, out string result)
        {
            result = "";

            // 参数定义 - 注意存储过程的参数名
            SqlParameter paramUser = new SqlParameter("@UserGH", SqlDbType.VarChar, 20);
            paramUser.Value = opUser ?? "";

            SqlParameter paramDate = new SqlParameter("@RQ", SqlDbType.VarChar, 10);
            paramDate.Value = time ?? "";

            SqlParameter paramIp = new SqlParameter("@IP", SqlDbType.VarChar, 20);
            paramIp.Value = ipAddress ?? "";

            SqlParameter paramBarcode = new SqlParameter("@BiaoQian", SqlDbType.VarChar);
            paramBarcode.Size = -1; // 设置为-1表示varchar(max)
            paramBarcode.Value = barcode ?? "";


            SqlParameter[] parameters = new SqlParameter[4];
            parameters[0] = paramUser;
            parameters[1] = paramDate;
            parameters[2] = paramIp;
            parameters[3] = paramBarcode;

            using (SqlConnection connection = new SqlConnection(ConfigUtil.Instance.OracleConnectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("dbo.HC_TeiQianJi_SM_BQ", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();

                    result = "1"; // 成功
                }
                catch (Exception ex)
                {
                    result = "0";
                    // 可以在这里记录日志
                    OwnerLog.Instance.MainLog.Error($"zmdZXPreSD异常: {ex.Message}");
                }
                // finally块不需要，因为using语句会自动关闭连接
            }
        }

        /// <summary>
        /// 顺德回传
        /// optype Varchar(100)设备类型：1：签贴2：分拣
        /// Barcode Varchar(100) 条码
        /// R_Tqr_code Varchar(100) 贴签机打印标签时，所选择的贴签人工号
        /// R_Tq_date_time Varchar(100) 贴签机打印标签时，回传贴签时间
        /// </summary>
        /// <param name="Barcode"></param>
        /// <param name="OpUser"></param>
        /// <param name="Result"></param>
        /// <param name="Msg"></param>
        public void CheckPre(string Barcode, string OpUser, out string Result, out string Msg)
        {

            Result = "3";
            Msg = "存储过程执行失败";

            //1贴标，2分拣
            SqlParameter optype = new SqlParameter("@optype ", SqlDbType.VarChar, 10);
            optype.Value = "1";

            SqlParameter barcode = new SqlParameter("@barcode ", SqlDbType.VarChar, 50);
            barcode.Value = Barcode;

            SqlParameter opuser = new SqlParameter("@R_Tqr_code", SqlDbType.VarChar, 50);
            opuser.Value = OpUser;

            SqlParameter optime = new SqlParameter("@R_Tq_date_time", SqlDbType.DateTime, 50);
            optime.Value = DateTime.Now;

            ////返回参数 
            //SqlParameter result = new SqlParameter("@code", SqlDbType.Int, 8);
            //result.Direction = ParameterDirection.Output;
            //result.Value = 0;
            ////返回参数
            //SqlParameter msg = new SqlParameter("@message ", SqlDbType.VarChar, 100);
            //msg.Direction = ParameterDirection.Output;
            //msg.Value = "";

            SqlParameter[] Parameters = new SqlParameter[4];
            Parameters[0] = optype;
            Parameters[1] = barcode;
            Parameters[2] = opuser;
            Parameters[3] = optime;
            using (SqlConnection connection = new SqlConnection(ConfigUtil.Instance.OracleConnectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("interface_for_status", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(Parameters);
                    cmd.ExecuteNonQuery();

                    //返回参数
                    Result = "1";
                    Msg = "回传成功";
                }
                catch (Exception ex)
                {
                    Result = "3";
                    Msg = Msg + " ex:" + ex.Message;
                }
                finally
                {
                    connection.Close(); //关闭数据库
                }
            }
        }
        /// <summary>
        /// SqlServer数据库回传
        /// </summary>
        /// <param name="aPreId"></param>
        /// <param name="bUserId"></param>
        /// <param name="cPreStatus"></param>
        /// <param name="errno"></param>
        /// <param name="errmsg"></param>
        public void CheckPreCALLMsSql(string aPreId, string bUserId, int cPreStatus, out int errno, out string errmsg)
        {
            using (SqlConnection conn = new System.Data.SqlClient.SqlConnection(ConfigUtil.Instance.OracleConnectionString))
            {
                try
                {
                    //定义存储过程的参数数组
                    SqlParameter[] paras = { 
                                         new SqlParameter("@aPreId",SqlDbType.VarChar),
                                         new SqlParameter("@bUserId",SqlDbType.VarChar),
                                         new SqlParameter("@cPreStatus",SqlDbType.VarChar)
                                         };
                    // 给存储过程参数数组赋值
                    paras[0].Value = aPreId;
                    paras[1].Value = bUserId;
                    paras[2].Value = "5";

                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "hc_prescription";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = conn;
                    cmd.Parameters.AddRange(paras);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    errno = 1;
                    errmsg = "OK";
                }
                catch (Exception ex)
                {
                    errno = 3;
                    errmsg = ex.Message;
                    ServerLog.Instance.MainLog.Info(ex.Message + ex.StackTrace);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        /// <summary>
        /// Oracle数据库回传
        /// </summary>
        /// <param name="aPreId"></param>
        /// <param name="bUserId"></param>
        /// <param name="cPreStatus"></param>
        /// <param name="errno"></param>
        /// <param name="errmsg"></param>
        public void CheckPreCALLOrSql(string aPreId, string bUserId, int cPreStatus, out int errno, out string errmsg)
        {
            var sqlstatem = "CALL interface.p_hc_prescription('" + aPreId + "','" + bUserId + "',5)";
            using (var conn = new Oracle.ManagedDataAccess.Client.OracleConnection(ConfigUtil.Instance.OracleConnectionString))
            {
                try
                {
                    conn.Open();
                    var cmd = new Oracle.ManagedDataAccess.Client.OracleCommand(sqlstatem, conn);
                    var rows = cmd.ExecuteNonQuery();
                    errno = 1;
                    errmsg = "OK";
                }
                catch (Exception ex)
                {
                    errno = 3;
                    errmsg = ex.Message;
                    ServerLog.Instance.MainLog.Info(ex.Message + ex.StackTrace);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

    }
}
