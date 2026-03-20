using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
namespace Hnbc.DSMain.Common
{
    public class DbHelperWebServer
    {

        /// <summary>
        /// 字符串json数组转换为对象
        /// </summary>
        /// <param name="jsonString">json字符串</param>
        /// <param name="obj">转换出来的对象</param>
        /// <returns></returns>
        public static object JsonToObject(string jsonString, object obj)
        {
            return JsonConvert.DeserializeObject(jsonString, obj.GetType());
        }
        /// <summary>
        /// HttpClient实现Get请求同步方式
        /// </summary>
        public static string GetJsonResult(string url)
        {
            //创建HttpClient（注意传入HttpClientHandler）
            var handler = new HttpClientHandler() { };
            using (HttpClient http = new HttpClient(handler))
            {
                //await异步等待回应
                Task<HttpResponseMessage> response = http.GetAsync(url);
                //确保HTTP成功状态值
                response.Result.EnsureSuccessStatusCode();
                //获取json字符串数组
                Task<string> json = response.Result.Content.ReadAsStringAsync();
                return json.Result;
            }
        }

        public static string PostRequestCall(string httpUrl, string httpInVar, string PreID)
        {
            string rtnResult = "";
            try
            {
                byte[] buffer = null;
                if (!string.IsNullOrEmpty(httpInVar))
                {
                    buffer = Encoding.UTF8.GetBytes(httpInVar);
                }
                else
                {
                    buffer = Encoding.UTF8.GetBytes(httpUrl);
                }
                //创建发送请求
                HttpWebRequest hwReq = (HttpWebRequest)WebRequest.Create(httpUrl);
                hwReq.ProtocolVersion = HttpVersion.Version10;
                string token = "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJpc3MiOiJIQUxPIiwic3ViIjoi5rW35bed6Z2Z6YWNX+i0tOetvuacuuWSjOWIhuaLo+acuiIsImF1ZCI6Iua1t+W3nemdmemFjV/otLTnrb7mnLrlkozliIbmi6PmnLoiLCJleHAiOiI5OTk5LTEyLTMxIDIzOjU5OjU5IiwibmJmIjoiMjAyMi0xMC0xNyAxMDozNjoyNCIsImlhdCI6IjIwMjItMTAtMTcgMTA6MzY6MjQiLCJqdGkiOiJmYTM0ODJmYS03YjdjLTRjOGItYTIzOS04M2NhZTcwNDdjMjYiLCJBdXRoSW5mbyI6eyJVc2VySUQiOiLmtbflt53pnZnphY1f6LS0562+5py65ZKM5YiG5ouj5py6In19.vqJyauZBACyv6ErlBoFSPk8Hz05PbCMSA+6SMN8hhSk=";
                hwReq.Method = "POST";
                hwReq.Accept = "application/json;charset=utf-8";
                hwReq.ContentType = "text/xml";
                hwReq.Timeout = 100000;
                hwReq.Date = DateTime.Now;
                hwReq.Headers.Add("token", token);
                hwReq.ContentLength = buffer.Length;
                Stream s = hwReq.GetRequestStream();
                s.Write(buffer, 0, buffer.Length);
                s.Close();
                //接收相应结果
                HttpWebResponse hwRep = (HttpWebResponse)hwReq.GetResponse();
                StreamReader sr = new StreamReader(hwRep.GetResponseStream(), Encoding.UTF8);
                //读取数据
                rtnResult = sr.ReadToEnd();
                sr.Close();
                hwRep.Close();
            }
            catch (Exception ex)
            {
                OwnerLog.Instance.MainLog.Info(string.Format("回传发生异常:\r\n{0} \r\n{1}\r\n{2}", ex.Message, ex.StackTrace, PreID));
            }
            return rtnResult;
        }
        /// <summary>
        /// HttpClient实现Post请求同步方式
        /// </summary>
        public static string PostJsonResult(string url, string data)
        {
            try
            {
                //创建HttpClient（注意传入HttpClientHandler）
                var handler = new HttpClientHandler() { };
                using (HttpClient http = new HttpClient(handler))
                {
                    // 设置默认的头部信息
                    //http.DefaultRequestHeaders.Add("Domain", "SZHC_MZYG");
                    //http.DefaultRequestHeaders.Add("key", "aa66f4c5-feba-4e2a-8f2a-053334251cf3");
                    //http.DefaultRequestHeaders.Add("ContentType", "application/json");
                    var postData = new StringContent(data, Encoding.UTF8, "application/json");
                    //await异步等待回应
                    Task<HttpResponseMessage> response = http.PostAsync(url, postData);
                    //确保HTTP成功状态值
                    response.Result.EnsureSuccessStatusCode();
                    //获取json字符串数组
                    Task<string> json = response.Result.Content.ReadAsStringAsync();
                    return json.Result;
                }
                //  return "";
            }
            catch (Exception ex)
            {
                return "";
            }

        }
    }
}
