using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hnbc.Models
{

    /// <summary>
    /// 小柜上架表信息
    /// </summary>
    [Serializable]
    public partial class ExDrawer
    {
        public ExDrawer()
        { }
        #region Model
        private string _drawerid;
        private string _machineid;
        private string _frameid;
        private string _drawerpos;
        private int _drawertype;
        private int _sQuantity;
        private int _bQuality;
        private int _alarmnum;
        private string _drugid;
        private string _hisdrugid;
        private string _barcode;
        private string _drugname;
        private string _producerid;
        private string _drugunit;
        private int _drugtype;
        private decimal _drugprice;
        private int _druglevel = 0;
        private string _firstpy;
        private string _druggyzz;
        private string _batchno;
        private DateTime _productiondate;
        private DateTime _availabledate;
        /// <summary>
        /// 药盒Id唯一
        /// </summary>
        public string DrawerID
        {
            set { _drawerid = value; }
            get { return _drawerid; }
        }
     
        /// <summary>
        /// 机器Id
        /// </summary>
        public string MachineID
        {
            set { _machineid = value; }
            get { return _machineid; }
        }

        /// <summary>
        /// 横坐标
        /// </summary>
        public string FrameID
        {
            set { _frameid = value; }
            get { return _frameid; }
        }
        /// <summary>
        /// 纵坐标
        /// </summary>
        public string DrawerPos
        {
            set { _drawerpos = value; }
            get { return _drawerpos; }
        }
        /// <summary>
        /// 药盒类型
        /// 1、小药盒
        /// 2、中药盒
        /// 3、大药盒
        /// 4、特大药盒
        /// 5、冰箱
        /// </summary>
        public int DrawerType
        {
            set { _drawertype = value; }
            get { return _drawertype; }
        }
        /// <summary>
        /// 前面的药盒数量 支装
        /// </summary>
        public int SQuality
        {
            set { _sQuantity = value; }
            get { return _sQuantity; }
        }
        /// <summary>
        /// 后面的药盒数量 盒装
        /// </summary>
        public int BQuality
        {
            get { return _bQuality; }
            set { _bQuality = value; }
        }
        /// <summary>
        /// 预警值
        /// </summary>
        public int AlarmNum
        {
            set { _alarmnum = value; }
            get { return _alarmnum; }
        }
        /// <summary>
        /// 药品Id
        /// </summary>
        public string DrugID
        {
            set { _drugid = value; }
            get { return _drugid; }
        }
        /// <summary>
        /// HIS药品Id
        /// </summary>
        public string HISDrugID
        {
            set { _hisdrugid = value; }
            get { return _hisdrugid; }
        }
        /// <summary>
        /// 药品条码
        /// </summary>
        public string BarCode
        {
            set { _barcode = value; }
            get { return _barcode; }
        }
        /// <summary>
        /// 药品名称
        /// </summary>
        public string DrugName
        {
            set { _drugname = value; }
            get { return _drugname; }
        }
        /// <summary>
        /// 药品厂址Id
        /// </summary>
        public string ProducerID
        {
            set { _producerid = value; }
            get { return _producerid; }
        }
        /// <summary>
        /// 单位
        /// </summary>
        public string DrugUnit
        {
            set { _drugunit = value; }
            get { return _drugunit; }
        }
        /// <summary>
        /// 药品类型
        ///药品类型（ 1、管控  2:普通 ）
        /// </summary>
        public int DrugType
        {
            set { _drugtype = value; }
            get { return _drugtype; }
        }
        /// <summary>
        /// 药品价格
        /// </summary>
        public decimal DrugPrice
        {
            set { _drugprice = value; }
            get { return _drugprice; }
        }
        /// <summary>
        /// 药品等级 药品等级
        ///0、未知（DrugType ==2 普通药品）
        ///1、麻
        ///2、精一
        ///3、精二
        /// </summary>
        public int DrugLevel
        {
            set { _druglevel = value; }
            get { return _druglevel; }
        }
        /// <summary>
        /// 药品拼音
        /// </summary>
        public string FirstPY
        {
            set { _firstpy = value; }
            get { return _firstpy; }
        }
        /// <summary>
        /// 国药准字
        /// </summary>
        public string DrugGYZZ
        {
            set { _druggyzz = value; }
            get { return _druggyzz; }
        }

        /// <summary>
        /// 批号ID
        /// </summary>
        public string BatchID { get; set; }
        /// <summary>
        /// 批号
        /// </summary>
        public string BatchNo
        {
            set { _batchno = value; }
            get { return _batchno; }
        }
        /// <summary>
        /// 生产时间
        /// </summary>
        public DateTime ProductionDate
        {
            set { _productiondate = value; }
            get { return _productiondate; }
        }
        /// <summary>
        /// 有效期时间
        /// </summary>
        public DateTime AvailableDate
        {
            set { _availabledate = value; }
            get { return _availabledate; }
        }
        /// <summary>
        /// 药品生产厂商
        /// </summary>
        public string ProducerName { set; get; }

        /// <summary>
        /// 规格
        /// </summary>
        public string DrugSPEC { get; set; }


        #endregion Model
        #region 扩展字段
        private int _addortakingdrugcount;
        /// <summary>
        /// (加药、应急取药)加药取药数量
        /// </summary>
        public int AddOrTakingCount
        {
            get { return _addortakingdrugcount; }
            set { _addortakingdrugcount = value; }
        }


        private string stockState = "--";
        /// <summary>
        ///状态(盘点)
        /// </summary>
        public string StockState
        {
            get { return stockState; }
            set { stockState = value; }
        }


        /// <summary>
        /// 唯一地址(Key)
        /// </summary>
        public string Position { set; get; }

        /// <summary>
        /// 用判断是否有药品
        /// </summary>
        public bool IsExistDrug
        {
            get
            {
                if (DrugID == string.Empty || DrugID == null || DrugID == "" || DrugID == "0")
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
        #endregion

      
        private string operationId ="1";
        /// <summary>
        /// 主要用于手术取药界面的，手术信息判断
        /// 存储手术信息手术OperationId
        /// 默认为 "1" 如果手术取药多取或者拿错药盒算应急取药
        /// 即为"1"
        /// </summary>
        public string OperationId
        {
            get { return operationId; }
            set { operationId = value; }
        }

        private Int32 takePlanQty = 1;

        /// <summary>
        /// 计划取药数量，主要用于普通取药界面
        /// 智能药盒取药数量 默认为1
        /// </summary>
        public Int32 TakePlanQty
        {
            get { return takePlanQty; }
            set { takePlanQty = value; }
        }


        /// 药盒类型
        /// 1、小药盒
        /// 2、中药盒
        /// 3、大药盒
        /// 4、特大药盒
        /// 5、冰箱
        /// </summary>
        public string DrawerTypeText
        {
            get
            {
                string drawerTypeText = "未知";
                switch (DrawerType)
                {
                    case 1:
                        drawerTypeText = "小药盒";
                        break;
                    case 2:
                        drawerTypeText = "中药盒";
                        break;
                    case 3:
                        drawerTypeText = "大药盒";
                        break;
                    case 4:
                        drawerTypeText = "特大药盒";
                        break;
                }
                return drawerTypeText;
            }
        }

        public string ChestId { get; set; }

        public int PackageQty { get; set; }

        public int TotalQuality { get; set; }
    }
}
