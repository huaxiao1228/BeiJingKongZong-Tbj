using Hnbc.Tools.Analy;
using System;
using System.Collections.Generic;
namespace Hnbc.Protocol.SerialCode.DS
{
    public class SendProtocol
    {
        private string content;
        /// <summary>
        /// 发送指令内容
        /// 用于打印
        /// </summary>
        public string Content
        {
            get { return content; }
            set { content = value; }
        }
        private byte[] contentByte;
        /// <summary>
        /// 协议类容数组
        /// </summary>
        public byte[] ContentByte
        {
            get
            {
                try
                {
                    switch (InstructionType)
                    {
                        default:
                            break;
                    }                   //预留窗口
                    //判断，用于打印用的字符串
                    if (Content == null || Content == "")
                    {
                        Content = ConvertUtil.ByteToHexStr(contentByte);
                    }
                    return contentByte;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            set
            {
                contentByte = value;
            }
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
        /// <summary>
        /// 送蓝标志
        /// 0x00 ，只发药 
        /// 0x55 ，发药且送篮子
        /// </summary>
        public byte RunBasket { set; get; }
        /// <summary>
        /// 预留窗口号，暂时写为00
        /// </summary>
        public byte WindowNo { get { return 0x00; } }
        /// <summary>
        /// 消息体个数
        /// </summary>
        private List<ContentData> contentDatas=new List<ContentData> ();
        public List<ContentData> ContentDatas
        {
            get { return contentDatas; }
            set { contentDatas = value; }
        }
        /// <summary>
        /// 机柜号
        /// </summary>
        public string MChestID { get; set; }
        /// <summary>
        /// 主控地址
        /// </summary>
        public string MFrameID { set; get; }
        /// <summary>
        /// 药盒位置
        /// </summary>
        public string MDrawerPos { set; get; }
    }
}
