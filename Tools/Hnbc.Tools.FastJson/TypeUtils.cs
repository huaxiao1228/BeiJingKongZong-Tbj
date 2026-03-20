using System;
namespace Hnbc.Tools.FastJson
{
    public class TypeUtils
    {
        public static String CastToString(Object value)
        {
            if (value == null)
            {
                return null;
            }
            return value.ToString();
        }
        public static int CastToInt(Object value)
        {
            if (value == null)
            {
                throw new Exception("can not cast to int, value : " + value);
            }
            return Convert.ToInt32(value);
        }
    }
}