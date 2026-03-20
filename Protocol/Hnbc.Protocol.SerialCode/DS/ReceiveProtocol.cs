namespace Hnbc.Protocol.SerialCode.DS
{
    /// <summary>
    /// 接收协议类型
    /// </summary>
    public class ReceiveProtocol
    {
        private string frameId;
        /// <summary>
        /// 主控地址
        /// </summary>
        public string FrameID
        {
            get { return frameId; }
            set { frameId = value; }
        }
        private string chestId;
        /// <summary>
        /// 机柜地址
        /// </summary>
        public string ChestId
        {
            get { return chestId; }
            set { chestId = value; }
        }
        private InstructionType instructionType;
        /// <summary>
        /// 指令类型
        /// </summary>
        public InstructionType InstructionType
        {
            get { return instructionType; }
            set { instructionType = value; }
        }
        private byte[] reviceBytes;
        /// <summary>
        /// 二进制协议已经解析（原始协议）
        /// </summary>
        public byte[] ReviceBytes
        {
            get { return reviceBytes; }
            set { reviceBytes = value; }
        }
        /// <summary>
        /// Hex 16进制 字符串(原始协议)
        /// </summary>
        public string ReviceHexString { set; get; }
        /// <summary>
        /// 流水号
        /// </summary>
        public int SerialNumber { get; set; }
        /// <summary>
        /// 校验码
        /// </summary>
        public string Calcation { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public byte Status { get; set; }
        public int DataLength { get; set; }
    }
}
