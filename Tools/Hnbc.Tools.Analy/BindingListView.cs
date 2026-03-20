using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Collections;
using System.Windows.Forms;
namespace Hnbc.Tools.Analy
{
    public delegate void FilterHandler(IList<Rule> rules, object Sender, ref bool Include);
    public class BindingListView<T> : BindingList<T>, IBindingListView, ITypedList
    {
        private List<PropertyComparer<T>> comparers;
        private FilterHandler mFilterHandler = DefaultFilterHandler;
        private string mFilterString = string.Empty;
        [NonSerialized]
        private PropertyDescriptorCollection properties;
        private List<T> source = new List<T>();
        public BindingListView()
        {
            PropertyDescriptorCollection pdc = TypeDescriptor.GetProperties(
                typeof(T),
                new Attribute[]
                    {
                        new BrowsableAttribute(true)
                    });
            properties = pdc.Sort();
        }
        public BindingListView(IList<T> list)
            : base(list)
        {
            PropertyDescriptorCollection pdc = TypeDescriptor.GetProperties(typeof(T),
                new Attribute[]
                    {
                        new BrowsableAttribute(true)
                    });
            properties = pdc.Sort();
            source.AddRange(list);
        }
        //#region 隐藏类本身的方法
        //#region NET 3.5 4.0才能使用的方法
        public void Where(Func<T, bool> predicate)
        {
            IEnumerable emu = Enumerable.Where<T>(source, predicate);
            base.Clear();
            foreach (T item in emu)
            {
                base.Add(item);
            }
        }
        /// <summary>
        /// 查询匹配的第一个元素的对象T
        /// </summary>
        /// <param name="predicate">条件</param>
        /// <returns></returns>
        public T Find(Func<T, bool> predicate)
        {
            IEnumerable emu = Enumerable.Where<T>(source, predicate);
            T item = default(T);
            foreach (T i in emu)
            {
                return i;
            }
            return item;
        }
        public BindingListView<T> FindAll(Func<T, bool> predicate)
        {
            IEnumerable emu = Enumerable.Where<T>(source, predicate);
            BindingListView<T> l = new BindingListView<T>();
            foreach (T i in emu)
            {
                l.Add(i);
            }
            return l;
        }
        /// <summary>
        /// 删除匹配条件的对象
        /// </summary>
        /// <param name="predicate"></param>
        public void RemoveAll(Func<T, bool> predicate)
        {
            IEnumerable emu = Enumerable.Where<T>(source, predicate);
            foreach (T item in emu)
            {
                this.Remove(item);
            }
        }
        /// <summary>
        /// 排序
        /// </summary>
        /// <typeparam name="T">对象</typeparam>
        /// <param name="columnName">列名</param>
        /// <param name="direction">升序降序</param>
        public void Sort(string columnName, ListSortDirection direction)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
            PropertyDescriptor myProperty = properties.Find(columnName, false);
            ListSortDescription sortDescription = new ListSortDescription(myProperty, direction);
            ListSortDescription[] sds = new ListSortDescription[] { sortDescription };
            this.ApplySort(new ListSortDescriptionCollection(sds));
        }
        public void AddRange(IEnumerable<T> collection)
        {
            foreach (T item in collection)
            {
                this.Add(item);
            }
        }
        int IList.Add(object value)
        {
            int index = 0;
            this.Add((T)value);
            index = this.Count - 1;
            return index;
        }
        public new void Add(T item)
        {
            base.Add(item);
            this.source.Add(item);
        }
        public new void Clear()
        {
            base.Clear();
            this.source.Clear();
        }
        public new bool Remove(T item)
        {
            this.source.Remove(item);
            return base.Remove(item);
        }
        public new void RemoveAt(int index)
        {
            this.source.Remove(Items[index]);
            base.RemoveAt(index);
        }
        #region Sorting
        private bool isSorted;
        private ListSortDirection sortDirection;
        private PropertyDescriptor sortProperty;
        protected override bool IsSortedCore
        {
            get { return isSorted; }
        }
        protected override bool SupportsSortingCore
        {
            get { return true; }
        }
        protected override ListSortDirection SortDirectionCore
        {
            get { return sortDirection; }
        }
        protected override PropertyDescriptor SortPropertyCore
        {
            get { return sortProperty; }
        }
        protected override void ApplySortCore(PropertyDescriptor property, ListSortDirection direction)
        {
            List<T> items = Items as List<T>;
            if (items != null)
            {
                PropertyComparer<T> pc = new PropertyComparer<T>(property, direction);
                items.Sort(pc);
                isSorted = true;
            }
            else
            {
                isSorted = false;
            }
            sortProperty = property;
            sortDirection = direction;
            OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
        }
        protected override void RemoveSortCore()
        {
            isSorted = false;
            OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
        }
        #endregion
        #region Searching
        protected override bool SupportsSearchingCore
        {
            get { return true; }
        }
        protected override int FindCore(PropertyDescriptor property, object key)
        {
            // Specify search columns
            if (property == null) return -1;
            // Get list to search
            List<T> items = Items as List<T>;
            // Traverse list for value
            if (items != null)
            {
                foreach (T item in items)
                {
                    // Test column search value
                    string value = property.GetValue(item).ToString();
                    // If value is the search value, return the 
                    // index of the data item
                    if (key.ToString() == value) return IndexOf(item);
                }
            }
            return -1;
        }
        #endregion
        #region IBindingListView 成员
        private ListSortDescriptionCollection _sorts;
        public void ApplySort(ListSortDescriptionCollection sorts)
        {
            // Get list to sort
            // Note: this.Items is a non-sortable ICollection<T>
            List<T> items = Items as List<T>;
            // Apply and set the sort, if items to sort
            if (items != null)
            {
                _sorts = sorts;
                comparers = new List<PropertyComparer<T>>();
                foreach (ListSortDescription sort in sorts)
                    comparers.Add(new PropertyComparer<T>(sort.PropertyDescriptor, sort.SortDirection));
                items.Sort(CompareValuesByProperties);
            }
            OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
        }
        public IList<Rule> Rules
        {
            set
            {
                if (value == null || value.Count == 0)
                {
                    if (this.Count == source.Count)
                    {
                        return;
                    }
                }
                base.Clear();
                if (source.Count == 0)
                {
                    return;
                }
                if (value == null || value.Count == 0)
                {
                    foreach (T item in source)
                    {
                        base.Add(item);
                    }
                    return;
                }
                IList<Rule> rules = value;
                foreach (T item in source)
                {
                    if (mFilterHandler != null)
                    {
                        bool Include = false;
                        mFilterHandler.Invoke(rules, item, ref Include);
                        if (Include)
                        {
                            base.Add(item);
                        }
                    }
                }
            }
        }
        public string Filter
        {
            get { return mFilterString; }
            set
            {
                if (String.IsNullOrEmpty(value) || value.ToUpper().Equals("ALL"))
                {
                    if (this.Count == source.Count)
                    {
                        return;
                    }
                }
                base.Clear();
                if (source.Count == 0)
                {
                    return;
                }
                if (String.IsNullOrEmpty(value) || value.ToUpper().Equals("ALL"))
                {
                    foreach (T item in source)
                    {
                        base.Add(item);
                    }
                }
                else
                {
                    IList<Rule> rules = ParseRules(value, source[0]);
                    foreach (T item in source)
                    {
                        if (mFilterHandler != null)
                        {
                            bool Include = false;
                            mFilterHandler.Invoke(rules, item, ref Include);
                            if (Include)
                            {
                                base.Add(item);
                            }
                        }
                    }
                }
                mFilterString = value;
            }
        }
        public void RemoveFilter()
        {
            base.Clear();
            foreach (T item in source)
            {
                base.Add(item);
            }
        }
        public ListSortDescriptionCollection SortDescriptions { get { return _sorts; } set { _sorts = value; } }
        public bool SupportsAdvancedSorting
        {
            get { return true; }
        }
        public bool SupportsFiltering
        {
            get
            {
                return true;
            }
        }
        #endregion
        public FilterHandler FilterHandler
        {
            set
            {
                mFilterHandler = value;
                if (mFilterHandler == null)
                {
                    Filter = "";
                }
                else
                {
                    Filter = "All";
                }
            }
        }
        private int CompareValuesByProperties(T x, T y)
        {
            if (x == null)
                return (y == null) ? 0 : -1;
            if (y == null)
                return 1;
            foreach (PropertyComparer<T> comparer in comparers)
            {
                int retval = comparer.Compare(x, y);
                if (retval != 0)
                    return retval;
            }
            return 0;
        }
        #region ITypedList 成员
        public PropertyDescriptorCollection GetItemProperties(PropertyDescriptor[] listAccessors)
        {
            PropertyDescriptorCollection pdc;
            if (null == listAccessors)
            {
                // Return properties in sort order.
                pdc = properties;
            }
            else
            {
                // Return child list shape.
                pdc = ListBindingHelper.GetListItemProperties(listAccessors[0].PropertyType);
            }
            return pdc;
        }
        public string GetListName(PropertyDescriptor[] listAccessors)
        {
            return typeof(T).Name;
        }
        #endregion
        #region 默认的filterhanler实现
        private static IList<Rule> ParseRules(string rules, object item)
        {
            IList<Rule> result = new List<Rule>();
            Regex r = new Regex(@"\[(.*?)\]<(.*?)>'(.*?)'#(.*?)#<(.*?)>");
            MatchCollection matchList = r.Matches(rules);
            if (matchList.Count == 0)
            {
                return result;
            }
            Type type = item.GetType();
            PropertyInfo[] pti = type.GetProperties();
            for (int i = 0; i < matchList.Count; i++)
            {
                Match match = matchList[i];
                foreach (PropertyInfo pi in pti)
                {
                    if (match.Groups[1].Value.ToUpper() == pi.Name.ToUpper())
                    {
                        Rule rule = new Rule(pi, match.Groups[2].Value, match.Groups[3].Value, match.Groups[4].Value, match.Groups[5].Value);
                        result.Add(rule);
                        break;
                    }
                }
            }
            return result;
        }
        public static void DefaultFilterHandler(IList<Rule> rules, object Sender, ref bool Include)
        {
            if (rules.Count == 0)
            {
                Include = true;
                return;
            }
            bool hasAnd = false;
            bool andResult = true;
            bool orResult = false;
            foreach (Rule rule in rules)
            {
                if (rule.Logic.Equals(Rule.AND))
                {
                    hasAnd = true;
                }
            }
            bool hasOR = false;
            foreach (Rule rule in rules)
            {
                object itemValue = rule.Field.GetValue(Sender, null);
                object value2 = rule.Value;
                switch (rule.DataType.ToUpper())
                {
                    case Rule.INT:
                        try
                        {
                            itemValue = Convert.ToInt32(itemValue);
                            value2 = Convert.ToInt32(rule.Value);
                        }
                        catch { }
                        break;
                    case Rule.LONG:
                        try
                        {
                            itemValue = (long)(itemValue);
                            value2 = (long)(rule.Value);
                        }
                        catch { }
                        break;
                    case Rule.DECIMAL:
                        try
                        {
                            itemValue = Convert.ToDecimal(itemValue);
                            value2 = Convert.ToDecimal(rule.Value);
                        }
                        catch { }
                        break;
                    case Rule.STRING:
                        itemValue = itemValue.ToString().ToUpper();
                        value2 = rule.Value.ToString().ToUpper();
                        break;
                }
                bool result = false;
                string operatorFlag = rule.Operators.ToUpper();
                if (operatorFlag == Rule.GT
                    || operatorFlag == Rule.GE
                    || operatorFlag == Rule.LT
                    || operatorFlag == Rule.LE)
                {
                    if (itemValue.GetType() != typeof(int)
                            && itemValue.GetType() != typeof(uint)
                            && itemValue.GetType() != typeof(long)
                            && itemValue.GetType() != typeof(ulong)
                            && itemValue.GetType() != typeof(decimal)
                            && itemValue.GetType() != typeof(double))
                    {
                        result = false;
                    }
                }
                else
                {
                    switch (operatorFlag)
                    {
                        case Rule.LIKE:
                            result = IsLIKE(itemValue, value2);
                            break;
                        case Rule.NOT_LIKE:
                            result = IsNotLIKE(itemValue, value2);
                            break;
                        case Rule.EQUAL:
                            result = IsEQ(itemValue, value2);
                            break;
                        case Rule.NOT_EQUAL:
                            result = IsNotEQ(itemValue, value2);
                            break;
                        case Rule.GT:
                            result = IsGT(itemValue, value2);
                            break;
                        case Rule.GE:
                            result = IsGE(itemValue, value2);
                            break;
                        case Rule.LT:
                            result = IsLT(itemValue, value2);
                            break;
                        case Rule.LE:
                            result = IsLE(itemValue, value2);
                            break;
                    }
                }
                switch (rule.Logic)
                {
                    case Rule.AND:
                        andResult &= result;
                        if (!andResult)
                        {
                            Include = andResult;
                            return;
                        }
                        break;
                    case Rule.OR:
                        hasOR = true;
                        orResult |= result;
                        break;
                }
                if (Include & !hasAnd)
                {
                    return;
                }
            }
            if (hasAnd)
            {
                if (hasOR)
                {
                    Include = orResult & andResult;
                }
                else
                {
                    Include = andResult;
                }
            }
            else
            {
                Include = orResult;
            }
        }
        private static bool IsLIKE(object value1, object value2)
        {
            if (value1.ToString().IndexOf(value2.ToString()) != -1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private static bool IsNotLIKE(object value1, object value2)
        {
            if (value1.ToString().IndexOf(value2.ToString()) == -1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private static bool IsEQ(object value1, object value2)
        {
            if (value1.Equals(value2))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private static bool IsNotEQ(object value1, object value2)
        {
            if (!value1.Equals(value2))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private static bool IsLT(object value1, object value2)
        {
            try
            {
                if (value1.GetType() == typeof(int))
                {
                    return Convert.ToInt32(value1) < Convert.ToInt32(value2);
                }
                else if (value1.GetType() == typeof(uint))
                {
                    return Convert.ToUInt32(value1) < Convert.ToUInt32(value2);
                }
                else if (value1.GetType() == typeof(long))
                {
                    return (long)(value1) < (long)(value2);
                }
                else if (value1.GetType() == typeof(ulong))
                {
                    return (ulong)(value1) < (ulong)(value2);
                }
                else if (value1.GetType() == typeof(decimal))
                {
                    return Convert.ToDecimal(value1) < Convert.ToDecimal(value2);
                }
                else if (value1.GetType() == typeof(double))
                {
                    return Convert.ToDouble(value1) < Convert.ToDouble(value2);
                }
            }
            catch { }
            return false;
        }
        private static bool IsLE(object value1, object value2)
        {
            try
            {
                if (value1.GetType() == typeof(int))
                {
                    return Convert.ToInt32(value1) <= Convert.ToInt32(value2);
                }
                else if (value1.GetType() == typeof(uint))
                {
                    return Convert.ToUInt32(value1) <= Convert.ToUInt32(value2);
                }
                else if (value1.GetType() == typeof(long))
                {
                    return (long)(value1) <= (long)(value2);
                }
                else if (value1.GetType() == typeof(ulong))
                {
                    return (ulong)(value1) <= (ulong)(value2);
                }
                else if (value1.GetType() == typeof(decimal))
                {
                    return Convert.ToDecimal(value1) <= Convert.ToDecimal(value2);
                }
                else if (value1.GetType() == typeof(double))
                {
                    return Convert.ToDouble(value1) <= Convert.ToDouble(value2);
                }
            }
            catch { }
            return false;
        }
        private static bool IsGT(object value1, object value2)
        {
            try
            {
                if (value1.GetType() == typeof(int))
                {
                    return Convert.ToInt32(value1) > Convert.ToInt32(value2);
                }
                else if (value1.GetType() == typeof(uint))
                {
                    return Convert.ToUInt32(value1) > Convert.ToUInt32(value2);
                }
                else if (value1.GetType() == typeof(long))
                {
                    return (long)(value1) > (long)(value2);
                }
                else if (value1.GetType() == typeof(ulong))
                {
                    return (ulong)(value1) > (ulong)(value2);
                }
                else if (value1.GetType() == typeof(decimal))
                {
                    return Convert.ToDecimal(value1) > Convert.ToDecimal(value2);
                }
                else if (value1.GetType() == typeof(double))
                {
                    return Convert.ToDouble(value1) > Convert.ToDouble(value2);
                }
            }
            catch { }
            return false;
        }
        private static bool IsGE(object value1, object value2)
        {
            try
            {
                if (value1.GetType() == typeof(int))
                {
                    return Convert.ToInt32(value1) >= Convert.ToInt32(value2);
                }
                else if (value1.GetType() == typeof(uint))
                {
                    return Convert.ToUInt32(value1) >= Convert.ToUInt32(value2);
                }
                else if (value1.GetType() == typeof(long))
                {
                    return (long)(value1) >= (long)(value2);
                }
                else if (value1.GetType() == typeof(ulong))
                {
                    return (ulong)(value1) >= (ulong)(value2);
                }
                else if (value1.GetType() == typeof(decimal))
                {
                    return Convert.ToDecimal(value1) >= Convert.ToDecimal(value2);
                }
                else if (value1.GetType() == typeof(double))
                {
                    return Convert.ToDouble(value1) >= Convert.ToDouble(value2);
                }
            }
            catch { }
            return false;
        }
        #endregion
    }
    public class PropertyComparer<T> : IComparer<T>
    {
        private ListSortDirection _direction;
        private PropertyDescriptor _property;
        public PropertyComparer(PropertyDescriptor property, ListSortDirection direction)
        {
            _property = property;
            _direction = direction;
        }
        #region IComparer<T>
        public int Compare(T xWord, T yWord)
        {
            object xValue = GetPropertyValue(xWord, _property.Name);
            object yValue = GetPropertyValue(yWord, _property.Name);
            if (_direction == ListSortDirection.Ascending)
            {
                return CompareAscending(xValue, yValue);
            }
            return CompareDescending(xValue, yValue);
        }
        public bool Equals(T xWord, T yWord)
        {
            return xWord.Equals(yWord);
        }
        public int GetHashCode(T obj)
        {
            return obj.GetHashCode();
        }
        #endregion
        private int CompareAscending(object xValue, object yValue)
        {
            int result;
            if (xValue is IComparable)
            {
                result = ((IComparable)xValue).CompareTo(yValue);
            }
            else if (xValue == null || xValue.Equals(yValue))
            {
                result = 0;
            }
            else result = xValue.ToString().CompareTo(yValue.ToString());
            return result;
        }
        private int CompareDescending(object xValue, object yValue)
        {
            return CompareAscending(xValue, yValue) * -1;
        }
        private object GetPropertyValue(T value, string property)
        {
            PropertyInfo propertyInfo = value.GetType().GetProperty(property);
            return propertyInfo.GetValue(value, null);
        }
    }
    public class Rule
    {
        public const string INT = "INT";
        public const string LONG = "LONG";
        public const string DECIMAL = "DECIMAL";
        public const string STRING = "STRING";
        public const string LIKE = "LIKE";
        public const string NOT_LIKE = "NOT_LIKE";
        public const string EQUAL = "=";
        public const string NOT_EQUAL = "NOT_EQUAL";
        public const string GT = "GT";
        public const string GE = "GE";
        public const string LT = "LT";
        public const string LE = "LE";
        public const string AND = "&";
        public const string OR = "|";
        private PropertyInfo field;
        public PropertyInfo Field
        {
            get { return field; }
        }
        private string operators;
        public string Operators
        {
            get { return operators; }
        }
        private object value;
        public object Value
        {
            get { return this.value; }
        }
        private string dataType;
        public string DataType
        {
            get { return dataType; }
        }
        private string logic;
        public string Logic
        {
            get { return logic; }
            set { logic = value; }
        }
        public Rule(PropertyInfo field, string operators, string value, string dataType, string logic)
        {
            this.field = field;
            this.operators = operators;
            this.value = value;
            this.dataType = dataType;
            this.logic = logic;
        }
    }
}
