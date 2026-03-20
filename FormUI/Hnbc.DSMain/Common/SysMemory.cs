using Hnbc.Access.BusinessServer;
using Hnbc.Models;
using Hnbc.Tools.Tcp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
namespace Hnbc.DSMain.Common
{
    public class SysMemory
    {
        private static SysMemory instance;
        /// <summary>
        /// 单例
        /// </summary>
        public static SysMemory Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new SysMemory();
                }
                return instance;
            }
        }
        /// <summary>
        /// 贴标机系统参数
        /// </summary>
        private DsDevmatchSettingBusiness dsDevmatchSettingBusiness = new DsDevmatchSettingBusiness();
        private DsBatchSettingBusiness dsBatchSettingBusiness = new DsBatchSettingBusiness();
        //内存存储主药信息
        public Dictionary<string, IDrawerControl> MenoryMainDrugs = new Dictionary<string, IDrawerControl>();
        //内存存储溶媒信息
        public Dictionary<string, IDrawerControl> MenoryMenstruum = new Dictionary<string, IDrawerControl>();
        /// <summary>
        /// 系统参数
        /// </summary>
        public Dictionary<string, string> SysConfigDictioary = new Dictionary<string, string>();
        /// <summary>
        /// 字典
        /// </summary>
        public Dictionary<string, Dictionary<string, MSysDictionary>> CategoryDictionary = new Dictionary<string, Dictionary<string, MSysDictionary>>();
        /// <summary>
        /// 打印机打印参数
        /// </summary>
        public List<DsDevmatchSetting> ListDsDevmatchSetting = new List<DsDevmatchSetting>();
        /// <summary>
        /// 批号设置参数
        /// </summary>
        public List<DsBatchSetting> ListDsBatchSetting = new List<DsBatchSetting>();
        //所有贴标数据
        public List<DsPrescriptionDetail> CurrentDsPrescriptionDetailDatas = new List<DsPrescriptionDetail>();

        public List<BeetleServer.ChannelEventArgsKeys> CurrentList = new List<BeetleServer.ChannelEventArgsKeys>();
        /// <summary>
        /// 消息队列
        /// </summary>
        public Queue curQueue = Queue.Synchronized(new Queue());

        public VisionHelper vh = new VisionHelper();

        ////X坐标放大倍数
        //public int CoordinateMultipleX = 1;
        ////Y坐标放大倍数
        //public int CoordinateMultipleY = 2;
        ////字体放大倍数
        //public int FontMultiple = 3;
        public SysMemory()
        {
            GetSysMemory();
        }
        public void GetSysMemory()
        {
            // 获取打印机打印参数
            ListDsDevmatchSetting = dsDevmatchSettingBusiness.GetDevmatchSettingList(OwnerUser.Instance.CurrentMachine.MachineID);
            //ConfigUtil.Instance.PrintTime = ListDsDevmatchSetting[0].PrintTime;
            // 获取批次信息
            ListDsBatchSetting = dsBatchSettingBusiness.GetDsBatchSettingDatas();
        }
        public int CallBackCount;
        //开始的时候，会初始哈，实例化这个方法；
        public void Start()
        {

        }
        #region 内存记录数据
        //定义记录点击前是哪个溶媒索引
        public string ClickIndex { get; set; }
        //接收信息的时间
        public DateTime ReceiveInfoTime { get; set; }
        //打印的流水号
        public int PrintNum { get; set; }
        public int FzPrintNum { get; set; }
        public int FzPrintNumAll { get; set; }
        public int allQty { get; set; }
        //定义一个全局变量
        //药理分类

        public bool Flag = false;
        public string strOldPharmacology = "";
        //内外科
        public string strOldOrgCateGory = "";
        //以前的药品
        public string strOldMainDrug = "";
        #endregion 
    }
}
