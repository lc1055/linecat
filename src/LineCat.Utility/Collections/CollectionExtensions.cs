using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LineCat.Utility.Collections;

public static class CollectionExtensions
{
    /// <summary>
    /// 如果不存在，添加项
    /// </summary>
    public static void AddIfNotExist<T>(this ICollection<T> collection, T value, Func<T, bool> existFunc = null)
    {
        //Check.NotNull(collection, nameof(collection));
        bool exists = existFunc == null ? collection.Contains(value) : collection.Any(existFunc);
        if (!exists)
        {
            collection.Add(value);
        }
    }
}