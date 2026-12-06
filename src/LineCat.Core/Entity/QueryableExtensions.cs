using LineCat.Infrastructure.Data;
using LineCat.Infrastructure.Dtos;
using LineCat.Infrastructure.Reflection;
using LineCat.Utility.Collections;
using System.ComponentModel;
using System.Linq.Expressions;

namespace LineCat.Core.Entity
{
    public static class QueryableExtensions
    {

        /// <summary>
        /// 把<see cref="IQueryable{T}"/>集合按指定字段与排序方式进行排序
        /// </summary>
        /// <param name="source">要排序的数据集</param>
        /// <param name="propertyName">排序属性名</param>
        /// <param name="sortDirection">排序方向</param>
        /// <typeparam name="T">动态类型</typeparam>
        /// <returns>排序后的数据集</returns>
        public static IOrderedQueryable<T> OrderBy<T>(this IQueryable<T> source, string propertyName, ListSortDirection sortDirection = ListSortDirection.Ascending)
        {
            Check.NotNull(source);
            Check.NotNullOrEmpty(propertyName);

            return CollectionPropertySorter<T>.OrderBy(source, propertyName, sortDirection);
        }

        /// <summary>
        /// 从指定<see cref="IQueryable{T}"/>集合中执行分页查询
        /// </summary>
        /// <typeparam name="TEntity">动态实体类型</typeparam>
        /// <param name="source">要查询的数据集</param>
        /// <param name="total">输出符合条件的总记录数</param>
        /// <param name="predicate">查询条件谓语表达式</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static IQueryable<TEntity> PageQuery<TEntity>(this IQueryable<TEntity> source,    
            PageCondition pageCondition,
            out int total,
            Expression<Func<TEntity, bool>>? predicate = null)
        {
            Check.NotNull(source);
            //Check.NotNull(predicate);

            if (predicate == null)
            {
                total = source.Count();
            }
            else
            {
                total = source.Count(predicate);
                source = source.Where(predicate);
            }

            var sortConditions = pageCondition.SortConditions;
            if (sortConditions == null)
            {
                sortConditions = new List<SortCondition>();
            }
            if (sortConditions.Count == 0)
            {
                if (!string.IsNullOrWhiteSpace(pageCondition.Sort))
                {
                    var cond = new SortCondition(pageCondition.Sort);

                    if (!string.IsNullOrWhiteSpace(pageCondition.Order))
                    {
                        cond.ListSortDirection = pageCondition.Order.ToLower() == "asc" ? ListSortDirection.Ascending : ListSortDirection.Descending;
                    }
                    sortConditions.Add(cond);
                }
            }

            if (sortConditions.Count == 0)
            {
                if (typeof(TEntity).IsBaseOn(typeof(ISortNum)))
                {
                    source = source.OrderBy("SortNum", ListSortDirection.Ascending);
                }
                else if (typeof(TEntity).IsBaseOn(typeof(ICreatedDate)))
                {
                    source = source.OrderBy("CreatedDate", ListSortDirection.Descending);
                }
                else if (typeof(TEntity).IsEntityType())
                {
                    source = source.OrderBy("Id", ListSortDirection.Descending);
                }
                else
                {
                    throw new Exception($"类型“{typeof(TEntity)}”未添加默认排序方式");
                }
            }
            else
            {
                int count = 0;
                IOrderedQueryable<TEntity>? orderSource = null;
                foreach (SortCondition sortCondition in sortConditions)
                {
                    if (count == 0)
                    {
                        orderSource = CollectionPropertySorter<TEntity>.OrderBy(source, sortCondition.SortField, sortCondition.ListSortDirection);
                    }
                    else
                    {
                        if (orderSource != null)
                            orderSource = CollectionPropertySorter<TEntity>.ThenBy(orderSource, sortCondition.SortField, sortCondition.ListSortDirection);
                    }

                    count++;
                }
                if (orderSource != null)
                    source = orderSource;

            }

            var pageSize = pageCondition.PageSize <= 0 ? 10 : pageCondition.PageSize;
            int skip = (pageCondition.PageIndex - 1 < 0 ? 0 : pageCondition.PageIndex - 1) * pageSize;
            return source != null ? source.Skip(skip).Take(pageSize) : Enumerable.Empty<TEntity>().AsQueryable();
        }


    }
}
