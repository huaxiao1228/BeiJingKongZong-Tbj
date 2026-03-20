using System.ComponentModel;
namespace Hnbc.Protocol.SerialCode.DS
{
   
    /// <summary>
    /// PLC 返回无打印纸
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void ReceivePLCNoPrint(object sender, ReceiveProtocol args);
    /// <summary>
    /// PLC 返回事件委托
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void ReceivePLCProtocolArgs(object sender, ReceiveProtocol args);
    /// <summary>
    /// 此委托不受任何指令支配，他接受所有的协议上传，
    /// 到主界面用于记录日志，和显示状态栏。
    /// 表示所有的全局的委托。
    /// </summary>
    /// <param name="sender">this</param>
    /// <param name="args">协议返回参数</param>
    public delegate void EveryALLEventArgs(object sender, ReceiveProtocol args);
    /// <summary>
    /// 串口打开时候 事件 是否打开
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="status"></param>
    public delegate void OpenSerialEventArgs(object sender, bool status);
    /// <summary>
    /// 串口异常上报
    /// </summary>
    public delegate void ReceiveSerialError();
    /// <summary>
    /// 协议类型
    /// </summary>
    public enum InstructionType
    {
        /// <summary>
        /// 打印请求
        /// </summary>
        [Description("打印请求")]
        PrintRequest = 0x01,
        /// <summary>
        /// 机器初始化完成
        /// </summary>
        [Description("初始化完成")]
        MachineReady = 0x02,
        /// <summary>
        /// 规格设置完成
        /// </summary>
        [Description("规格设置完成")]
        SetSpecReady = 0x03,
        /// <summary>
        /// 返回消息
        /// </summary>
        [Description("指令返回")]
        BackMessge = 0x88,
        [Description("有打印纸")]
        HavePrint = 0x66,
        [Description("无打印纸")]
        NoPrint = 0x77
    }
    /// <summary>
    /// 错误信息
    /// </summary>
    public enum DrawerStatus
    {
        /*设备状态消息：编号从0x00到0x3F*/
        /// <summary>
        /// 正常状态，命令正常无误的被处理
        /// </summary>
        [Description("正常状态，命令正常无误的被处理")]
        MSG_STATUS_OK = 0x00,	                         //   *正常状态，命令正常无误的被处理*/
        /// <summary>
        /// 药盒插入
        /// </summary>
        [Description("药盒插入")]
        MSG_STATUS_PILLCASE_IN = 0x01,	                 //   *药盒插入*/
        /// <summary>
        /// 药盒取走
        /// </summary>
        [Description("药盒取走")]
        MSG_STATUS_PILLCASE_OUT = 0x02,                  //	/*药盒取走*/
        /// <summary>
        /// 不能执行当前操作
        /// </summary>
        [Description("不能执行当前操作")]
        MSG_STATUS_BUSY = 0x03,     	                 //	/*忙，不能执行当前操作*/
        /*错误消息：编号从0x40到0x7F*/
        /// <summary>
        /// 命令错误，接收到非法的命令
        /// </summary>
        [Description("命令错误，接收到非法的命令")]
        MSG_ERROR_CMD = 0x40,	                        //	/*命令错误，接收到非法的命令*/
        /// <summary>
        /// 参数错误，接收到非法的参数
        /// </summary>
        [Description("参数错误，接收到非法的参数")]
        MSG_ERROR_PARAMETER = 0x41,	                   //	/*参数错误，接收到非法的参数*/
        /// <summary>
        /// 地址错误，接收到非法的地址
        /// </summary>
        [Description("地址错误，接收到非法的地址")]
        MSG_ERROR_ADDR = 0x42,	                       //	/*地址错误，接收到非法的地址*//
        /// <summary>
        /// 药盒超时未取
        /// </summary>
        [Description("药盒超时未取")]
        MSG_ERROR_PILLCASE_OVERTIME = 0x43,         	//	/*药盒超时未取*/
        /// <summary>
        /// 药盒ID不能读取
        /// </summary>
        [Description("药盒ID不能读取")]
        MSG_ERROR_PILLCASE_ID_UNABLE = 0x44,        	//	/*药盒ID不能读取*/
        /*报警消息：编号从0x80到0xBF*/
        /// <summary>
        /// 卡药，存在于发药
        /// </summary>
        [Description("卡药，存在于发药")]
        MSG_ALARM_PILL_STUCK = 0x80,	                //	/*卡药，存在于发药*/
        /// <summary>
        /// 缺药，用于发药
        /// </summary>
        [Description("缺药，用于发药")]
        MSG_ALARM_PILLCASE_ID_LACKPILL = 0x81,	        //	/*缺药，用于发药*/
        /// <summary>
        /// 多发药，用于发药
        /// </summary>
        [Description("多发药，用于发药")]
        MSG_ALARM_PILLCASE_ID_MOREPILL = 0x82,      	//	/*多发药，用于发药*/
        /// <summary>
        /// 发药超时
        /// </summary>
        [Description("发药超时")]
        MSG_ALARM_DISPENPILLOVERT = 0x83,	            //	/*发药超时*/
        /// <summary>
        /// 发药异常中止
        /// </summary>
        [Description("发药异常中止")]
        MSG_ALARM_DISPENPILLABNSTOP = 0x84,         	//	/*发药异常中止*/
        /// <summary>
        /// 加药异常中止
        /// </summary>
        [Description("加药异常中止")]
        MSG_ALARM_ADDPILLABNSTOP = 0x85,	            //	/*加药异常中止*/
        /// <summary>
        /// 加药超时未取
        /// </summary>
        [Description("加药超时未取")]
        MSG_ALARM_ADDPILLTAKEOUTOT = 0x86,	            //	/*加药超时未取*/
        /// <summary>
        /// 药盒电机驱动芯片报警
        /// </summary>
        [Description("药盒电机驱动芯片报警")]
        MSG_ALARM_DISPENMOTORDRIVE = 0x87,          	//	/*药盒电机驱动芯片报警*/
        /// <summary>
        /// 分篮结构空蓝
        /// </summary>
        [Description("分篮结构空蓝")]
        MSG_ALARM_EMPTYBASKET = 0x88,	                //	/*分篮结构空蓝*/
        /// <summary>
        /// 分篮结构缺蓝
        /// </summary>
        [Description("分篮结构缺蓝")]
        MSG_ALARM_LACKBASKET = 0x89,	                //	/*分篮结构缺蓝*/
        /*设备异常消息：编号从0xC0到0xFF*/
        /// <summary>
        /// 主控板与机械手软件通信超时
        /// </summary>
        [Description("主控板与机械手软件通信超时")]
        MSG_TROUBLE_MAIN_MANI = 0xC0,	                //	/*主控板与机械手软件通信超时*/
        /// <summary>
        /// 主控板与单元柜控制板通信超时
        /// </summary>
        [Description("主控板与单元柜控制板通信超时")]
        MSG_TROUBLE_MAIN_UNIT = 0xC1,	                //	/*主控板与单元柜控制板通信超时*/
        /// <summary>
        /// 单元柜控制板与层控制板通信超时
        /// </summary>
        [Description("单元柜控制板与层控制板通信超时")]
        MSG_TROUBLE_UNIT_LAYER = 0xC2,	                //	/*单元柜控制板与层控制板通信超时*/
        /// <summary>
        /// 层控制板与抽屉控制器通信超时
        /// </summary>
        [Description("层控制板与抽屉控制器通信超时")]
        MSG_TROUBLE_LAYER_DRAWER = 0xC3,            	//	/*层控制板与抽屉控制器通信超时*/
        /// <summary>
        /// 抽屉控制板与药盒控制器通信超时
        /// </summary>
        [Description("抽屉控制板与药盒控制器通信超时")]
        MSG_TROUBLE_DRAWER_PILL = 0xC4,	                //	/*抽屉控制板与药盒控制器通信超时*/
        /// <summary>
        /// 计数传感器损坏
        /// </summary>
        [Description("计数传感器损坏")]
        MSG_TROUBLE_COUNT = 0xC5,	                    //	/*计数传感器损坏*/
        /// <summary>
        /// 盘点传感器损坏
        /// </summary>
        [Description("盘点传感器损坏")]
        MSG_TROUBLE_CHECK = 0xC6,                   	//	/*盘点传感器损坏*/
        /// <summary>
        /// 步长传感器损坏
        /// </summary>
        [Description("步长传感器损坏")]
        MSG_TROUBLE_STEP = 0xC7,	                    //	/*步长传感器损坏*/
        /// <summary>
        /// 绑卡超时,长时间无信息返回
        /// </summary>
        [Description("绑卡超时,长时间无信息返回")]
        MSG_TROUBLE_TIEONCARDOT = 0xC8,	                //	/*绑卡超时,长时间无信息返回*/
        /// <summary>
        /// 送蓝超时,长时间无信息返回
        /// </summary>
        [Description("送蓝超时,长时间无信息返回")]
        MSG_TROUBLE_SENDBASKETOT = 0xC9,	            //	/*送蓝超时,长时间无信息返回*/
        /// <summary>
        /// 机械手运动超时,长时间无信息返回
        /// </summary>
        [Description("机械手运动超时,长时间无信息返回")]
        MSG_TROUBLE_ARMRUNOT = 0xCA,	                //	/*机械手运动超时,长时间无信息返回*/
        /// <summary>
        /// 发药超时,长时间无信息返回
        /// </summary>
        [Description("发药超时,长时间无信息返回")]
        MSG_TROUBLE_DISPENOT = 0xCB,                	//	/*发药超时,长时间无信息返回*/
    }
    /// <summary>
    /// 消息体，主要用于信息发药，消息的命令体
    /// 机柜、层、位置、数量、规格
    /// </summary>
    public class ContentData
    {
        /// <summary>
        /// 保存唯一地址
        /// </summary>
        public string Key { set; get; }
        /// <summary>
        /// 机柜号
        /// </summary>
        public string ChestID { get; set; }
        private string frameID;
        /// <summary>
        /// 主控地址
        /// </summary>
        public string FrameID
        {
            get { return frameID; }
            set { frameID = value; }
        }
        private string drawerPos;
        /// <summary>
        /// 药盒位置
        /// </summary>
        public string DrawerPos
        {
            get { return drawerPos; }
            set { drawerPos = value; }
        }
        private int data;
        /// <summary>
        /// 数量
        /// </summary>
        public int Qty
        {
            get { return data; }
            set { data = value; }
        }
        /// <summary>
        /// 单位(发药用)
        /// </summary>
        public int Uint { set; get; }
        /// <summary>
        /// 状态(返回用)
        /// </summary>
        public DrawerStatus DrawerStatus { set; get; }
    }
    public enum StatusFlag //打印机状态  
    {
        POS_PS_PAPEROUT = 0x20,
        POS_PS_DOOROPEN = 0x04,
        POS_PS_Error = 0x40,
        POS_ES_INVALIDPARA = 0xBB,
        POSOpenErr = 0xBC,
        POSPrintErr = 0xBD,
    }
    public enum Alignment //打印机对齐
    {
        LEFT_ALIGN = 0,
        CENTER_ALIGN = 1,
        RIGHT_ALIGN = 2,
    }
}
