using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;

namespace LineCat.Infrastructure.Dtos
{
    public class PageCondition
    {
        /// <summary>
        /// 当前页标
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { set; get; } = 20;

        #region 适配前端排序条件
        public string Sort { get; set; } = string.Empty;
        public string Order { get; set; } = string.Empty;
        #endregion

        /// <summary>
        /// 排序条件组
        /// </summary>
        public List<SortCondition> SortConditions { get; set; } = new List<SortCondition>();




        /// <summary>
        /// 查询条件
        /// </summary>
        public Dictionary<string, object> Conditions { get; set; } = new Dictionary<string, object>();

        public object? GetCondition(string key)
        {
            try
            {
                if (Conditions.ContainsKey(key))
                {
                    var obj = Conditions[key];
                    return obj;
                }
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

    }


    public class PageCondition<TModel> : PageCondition
    {
        public TModel QueryDto { get; set; }


        //https://github.com/dotnet/runtime/blob/release/6.0/src/libraries/System.Data.Common/src/System/Data/DataRowExtensions.cs
        private static class UnboxT<T>
        {
            internal static readonly Converter<object, T?> s_unbox = Create();

            private static Converter<object, T?> Create()
            {
                if (typeof(T).IsValueType)
                {
                    return typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(Nullable<>)
                        ? (Converter<object, T>)Delegate.CreateDelegate(
                            typeof(Converter<object, T>),
                                typeof(UnboxT<T>)
                                    .GetMethod("NullableField", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!
                                    .MakeGenericMethod(typeof(T).GetGenericArguments()[0]))
                        : ValueField;
                }

                return ReferenceField;
            }

            private static T? ReferenceField(object value)
                => value == DBNull.Value ? default : (T)value;

            private static T ValueField(object value)
                => value == DBNull.Value
                    ? throw new Exception("类型异常") //throw DataSetUtil.InvalidCast(SR.Format(SR.DataSetLinq_NonNullableCast, typeof(T)))
                    : (T)value;

            private static Nullable<TElem> NullableField<TElem>(object value) where TElem : struct
                => value == DBNull.Value ? default : new Nullable<TElem>((TElem)value);
        }
    }



    /// <summary>
    /// 列表字段排序条件
    /// </summary>
    public class SortCondition
    {
        /// <summary>
        /// 初始化一个<see cref="SortCondition"/>类型的新实例
        /// </summary>
        public SortCondition() : this("")
        { }

        /// <summary>
        /// 构造一个指定字段名称的升序排序的排序条件
        /// </summary>
        /// <param name="sortField">字段名称</param>
        public SortCondition(string sortField)
            : this(sortField, ListSortDirection.Ascending)
        { }

        /// <summary>
        /// 构造一个排序字段名称和排序方式的排序条件
        /// </summary>
        /// <param name="sortField">字段名称</param>
        /// <param name="listSortDirection">排序方式</param>
        public SortCondition(string sortField, ListSortDirection listSortDirection)
        {
            SortField = sortField;
            ListSortDirection = listSortDirection;
        }

        /// <summary>
        /// 获取或设置 排序字段名称
        /// </summary>
        public string SortField { get; set; }

        /// <summary>
        /// 获取或设置 排序方向
        /// </summary>
        public ListSortDirection ListSortDirection { get; set; }
    }


    /// <summary>
    /// 支持泛型的列表字段排序条件
    /// </summary>
    /// <typeparam name="T">列表元素类型</typeparam>
    public class SortCondition<T> : SortCondition
    {
        /// <summary>
        /// 使用排序字段 初始化一个<see cref="SortCondition"/>类型的新实例
        /// </summary>
        public SortCondition(Expression<Func<T, object>> keySelector)
            : this(keySelector, ListSortDirection.Ascending)
        { }

        /// <summary>
        /// 使用排序字段与排序方式 初始化一个<see cref="SortCondition"/>类型的新实例
        /// </summary>
        public SortCondition(Expression<Func<T, object>> keySelector, ListSortDirection listSortDirection)
            : base(GetPropertyName(keySelector), listSortDirection)
        { }

        /// <summary>
        /// 从泛型委托获取属性名
        /// </summary>
        private static string GetPropertyName(Expression<Func<T, object>> keySelector)
        {
            string param = keySelector.Parameters.First().Name;
            string operand = ((dynamic)keySelector.Body).Operand.ToString();
            operand = operand.Substring(param.Length + 1, operand.Length - param.Length - 1);
            return operand;
        }
    }
}
