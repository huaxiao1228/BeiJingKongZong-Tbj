using Hnbc.DSMain.PrintTemplate.Helpers;
using Hnbc.Models;
using Hnbc.Protocol.SerialCode.DS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Hnbc.DSMain.Common.Print
{
    public class PrintCommon
    {
        DsPrescriptionDetail _currentDsPrescriptionDetaile = new DsPrescriptionDetail();
        public PrintCommon(DsPrescriptionDetail _preInfo)
        {
            _currentDsPrescriptionDetaile = _preInfo;
        }
        public void SetDsPrescriptionDetail(DsPrescriptionDetail _preInfo)
        {
            this._currentDsPrescriptionDetaile = _preInfo;
        }

        int multipleX = ConfigUtil.Instance.PrintTemplateX;
        int multipleY = ConfigUtil.Instance.PrintTemplateY;
        int fontMultiple = ConfigUtil.Instance.PrintTemplateSize;

        public void UpdateMultiples(int newMultipleX, int newMultipleY, int newFontMultiple)
        {
            multipleX = newMultipleX;
            multipleY = newMultipleY;
            fontMultiple = newFontMultiple;
        }

        //打印二维码
        //打印二维码
        public void PrintQRCode(DrawItem item)
        {
           
            DrawBarCode di = item as DrawBarCode;
            PropertyInfo info = _currentDsPrescriptionDetaile.GetType().GetProperties().FirstOrDefault(s => s.Name == di.Id);
            StringBuilder sb = new StringBuilder("QRCODE");
            sb.Append(" ");
            sb.Append(di.Location.X * multipleX + ",");//X QRCODE條碼左上角X座標
            sb.Append(di.Location.Y * multipleY + ",");//Y QRCODE條碼左上角Y座標
            sb.Append("L,");//ECC level 錯誤糾正能力等級 L 7% M 15% Q 25% H 30%
            sb.Append("4,");//cell width    1~10
            sb.Append("A,");//mode  自動生成編碼/手動生成編碼 A Auto M Manual
            sb.Append("0,");//rotation  順時針旋轉角度 0 不旋轉 90    順時針旋轉90度 180   順時針旋轉180度 270   順時針旋轉270度
            sb.Append("M2,");//model 條碼生成樣式 1 (預設), 原始版本 2 擴大版本
            sb.Append("S7,");//mask  範圍：0~8，預設7
            sb.Append("\"");
            sb.Append(info.GetValue(_currentDsPrescriptionDetaile, null).ToString());//Data string   二维码內容
            sb.Append("\"");
            TSCLib.sendcommand(sb.ToString());
        }

        //打印直线
        public void PrintStraightLine(DrawItem item)
        {
            DrawLine di = item as DrawLine;
            string msg = string.Empty;
            if (di.Point2.X == di.Point1.X)
            {
                msg = " BAR  " + di.Point1.X * multipleX + "," + di.Point1.Y * multipleY + "," + 3 + "," + (di.Point2.Y - di.Point1.Y) * multipleY;
            }
            else
            {
                msg = " BAR  " + di.Point1.X * multipleX + "," + di.Point1.Y * multipleY + "," + (di.Point2.X - di.Point1.X) * multipleX + "," + 3;
            }
            TSCLib.sendcommand(msg);
        }

        //打印文本
        public void PrintText(DrawItem item)
        {
            DrawText di = item as DrawText;
            PropertyInfo info = _currentDsPrescriptionDetaile.GetType().GetProperties().FirstOrDefault(s => s.Name == di.Id);
            TSCLib.Instance.Windowsfont(di.Location.X * multipleX, di.Location.Y * multipleY, Convert.ToInt32(di.Font.Size) * fontMultiple, 0, 0, 0, di.Font.Name, info.GetValue(_currentDsPrescriptionDetaile, null).ToString());
        }
    }
}
