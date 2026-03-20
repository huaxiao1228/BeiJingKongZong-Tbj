using System;
using System.Drawing;
using System.Runtime.InteropServices;
namespace Hnbc.DSMain.PrintTemplate.Helpers
{
  public static  class MillimetersToPixelsHepler
    {
        public static double MillimetersToPixelsWidth(double length) //length是毫米，1厘米=10毫米
        {
            System.Windows.Forms.Panel p = new System.Windows.Forms.Panel();
            Graphics g = Graphics.FromHwnd(p.Handle);
            IntPtr hdc = g.GetHdc();
            int width = GetDeviceCaps(hdc, 4);     // HORZRES 
            int pixels = GetDeviceCaps(hdc, 8);     // BITSPIXEL
            g.ReleaseHdc(hdc);
            return (((double)pixels / (double)width) * (double)length);
        }
        [DllImport("gdi32.dll")]
        private static extern int GetDeviceCaps(IntPtr hdc, int Index);
   public static     PointF PixelsToMillmeters(Graphics g, PointF p)
        {
            p.X *= 25.4f / g.DpiX;
            p.Y *= 25.4f / g.DpiY;
            return p;
        }
    }
}
