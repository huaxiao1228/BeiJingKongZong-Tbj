using System;
namespace Hnbc.Models
{
    ///<summary>
    ///数据字典类型
    ///</summary>
    [Serializable]
    public class MSysDictionary
    {
        ///<summary>
        ///Id
        ///</summary>
        public string DictionaryID { get; set; }
        ///<summary>
        ///父Id
        ///</summary>
        public string CategoryID { get; set; }
        ///<summary>
        ///子ID
        ///</summary>
        public string DictionaryKey { get; set; }
        ///<summary>
        ///值
        ///</summary>
        public string DictionaryValue { get; set; }
    }
}
