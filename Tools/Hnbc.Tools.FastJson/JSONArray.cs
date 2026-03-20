using System;
using System.Collections.Generic;
namespace Hnbc.Tools.FastJson
{
    public class JSONArray<T> : List<T>
    {
        public int GetInt(int index)
        {
            object value = this[index];
            if (value == null)
            {
                throw new Exception("can not cast to int, value : " + value);
            }
            return TypeUtils.CastToInt(value);
        }
        public string GetString(int index)
        {
            object value = this[index];
            if (value == null)
            {
                throw new Exception("can not cast to string, value : " + value);
            }
            return TypeUtils.CastToString(value);
        }
    }
}