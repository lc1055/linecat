using LineCat.Infrastructure.Data;
using Newtonsoft.Json;
using System.Reflection;

namespace LineCat.Infrastructure.Reflection
{
    public static class EntityExtensions
    {
        public static Dictionary<string, object> ToDict<T>(this T? m)
        {
            Dictionary<string, object> map = new Dictionary<string, object>();

            if(m == null)
            {
                return map;
            }

            Type t = m.GetType();
            var props = t.GetProperties(BindingFlags.Public | BindingFlags.IgnoreCase | BindingFlags.Instance);//忽略大小写
            foreach (PropertyInfo p in props)
            {
                MethodInfo? mi = p.GetGetMethod();
                if (mi != null && mi.IsPublic)
                {
                    var val = mi.Invoke(m, new Object[] { });
                    if (val != null)
                    {
                        map.Add(p.Name, val);
                    }
                }
            }

            return map;
        }

        /// <summary>
        /// 给泛型实体对象的属性赋值，通常用于给表单对象赋值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="m"></param>
        /// <param name="SourceTarget"></param>
        /// <param name="exclude">排除字段</param>
        public static void SetValue<T>(this T m, Dictionary<string, object> SourceTarget, params string[] exclude)
        {
            List<string> _propertyInfos = SourceTarget.Select(p => p.Key.ToLower()).ToList();
            Type t = m.GetType();
            foreach (var SourceItem in SourceTarget)
            {
                if (exclude.Any(p => p.ToLower() == SourceItem.Key.ToLower()))
                {
                    continue;
                }
                var p = t.GetProperty(SourceItem.Key, BindingFlags.Public | BindingFlags.IgnoreCase | BindingFlags.Instance);//忽略大小写
                if (p != null)
                {
                    var val = SourceItem.Value;
                    if (val == null)
                    {
                        continue;
                    }
                    if (p.PropertyType.Equals(typeof(String)))
                    {
                        p.SetValue(m, (val?.ToString() ?? "").Trim());
                    }
                    else if (p.PropertyType.Equals(typeof(int)))
                    {
                        p.SetValue(m, val.ToInt32(0));
                    }
                    else if (p.PropertyType.Equals(typeof(int?)))
                    {
                        p.SetValue(m, val.ToInt32(0));
                    }
                    else if (p.PropertyType.Equals(typeof(decimal)))
                    {
                        p.SetValue(m, val.ToDecimal(0));
                    }
                    else if (p.PropertyType.Equals(typeof(System.DateTime)))
                    {
                        p.SetValue(m, val.ToDateTime());
                    }
                    else if (p.PropertyType.Equals(typeof(Nullable<System.DateTime>)))
                    {
                        p.SetValue(m, val.ToDateTime());
                    }
                    else if (p.PropertyType.Equals(typeof(bool)))
                    {
                        p.SetValue(m, val.ToBool());
                    }
                    else if (p.PropertyType.Equals(typeof(double)))
                    {
                        p.SetValue(m, val.ToDouble(0));
                    }
                    else if (p.PropertyType.Equals(typeof(double?)))
                    {
                        if (val == null)
                            p.SetValue(m, null);
                        else
                            p.SetValue(m, val.ToDouble(0));
                    }
                    else if (p.PropertyType.Equals(typeof(Guid)))
                    {
                        p.SetValue(m, val.ToGuid(Guid.Empty));
                    }
                    else
                    {
                        try
                        {
                            var newObj = JsonConvert.DeserializeObject(val?.ToString() ?? "", p.PropertyType);
                            if (newObj == null)
                            {
                                p.SetValue(m, null);
                            }
                            else
                            {
                                var newVal = Convert.ChangeType(newObj, p.PropertyType);
                                p.SetValue(m, newVal);
                            }
                        }
                        catch (Exception)
                        {
                            var newVal = Convert.ChangeType(val, p.PropertyType);
                            p.SetValue(m, newVal);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 从目标实例中复制相同属性的值
        /// </summary>
        /// <typeparam name="TTarget"></typeparam>
        /// <typeparam name="TSource"></typeparam>
        /// <param name="target"></param>
        /// <param name="source"></param>
        /// <param name="unCoverNames">不复制的属性名</param>
        public static void CopyFromEntity<TTarget, TSource>(this TTarget target, TSource source, List<string>? unCoverNames = null)
        {
            Type sourceType = source.GetType();
            Type targetType = target.GetType();
            var sourceProps = sourceType.GetProperties();
            var targetProps = targetType.GetProperties();
            foreach (var item in sourceProps)
            {
                if (unCoverNames != null && unCoverNames.Contains(item.Name))
                {
                    continue;
                }

                var sourceItemValue = item.GetValue(source);
                var queryTargetProp = targetProps.FirstOrDefault(x => x.Name == item.Name && x.PropertyType.Name == item.PropertyType.Name);
                if (queryTargetProp != null)
                {
                    if (queryTargetProp.PropertyType.Equals(typeof(string)))
                    {
                        queryTargetProp.SetValue(target, sourceItemValue == null ? "" : sourceItemValue.ToString().Trim());
                    }
                    else if (queryTargetProp.PropertyType.Equals(typeof(int)))
                    {
                        queryTargetProp.SetValue(target, sourceItemValue.ToInt32());
                    }
                    else if (queryTargetProp.PropertyType.Equals(typeof(int?)))
                    {
                        queryTargetProp.SetValue(target, sourceItemValue.ToInt32());
                    }
                    else if (queryTargetProp.PropertyType.Equals(typeof(decimal)))
                    {
                        queryTargetProp.SetValue(target, sourceItemValue.ToDecimal());
                    }
                    else if (queryTargetProp.PropertyType.Equals(typeof(System.DateTime)))
                    {
                        queryTargetProp.SetValue(target, sourceItemValue.ToDateTime());
                    }
                    else if (queryTargetProp.PropertyType.Equals(typeof(Nullable<System.DateTime>)))
                    {
                        queryTargetProp.SetValue(target, sourceItemValue.ToDateTime());
                    }
                    else if (queryTargetProp.PropertyType.Equals(typeof(bool)))
                    {
                        queryTargetProp.SetValue(target, sourceItemValue.ToBool());
                    }
                    else if (queryTargetProp.PropertyType.Equals(typeof(float)))
                    {
                        queryTargetProp.SetValue(target, sourceItemValue.ToFloat());
                    }
                    else if (queryTargetProp.PropertyType.Equals(typeof(double)))
                    {
                        queryTargetProp.SetValue(target, sourceItemValue.ToDouble());
                    }
                    else if (queryTargetProp.PropertyType.Equals(typeof(Guid)))
                    {
                        queryTargetProp.SetValue(target, sourceItemValue.ToGuid(Guid.Empty));
                    }
                    else
                    {
                        try
                        {
                            var newObj = JsonConvert.DeserializeObject(sourceItemValue?.ToString() ?? "", queryTargetProp.PropertyType);
                            if (newObj == null)
                            {
                                queryTargetProp.SetValue(target, null);
                            }
                            else
                            {
                                var newVal = Convert.ChangeType(newObj, queryTargetProp.PropertyType);
                                queryTargetProp.SetValue(target, newVal);
                            }
                        }
                        catch (Exception)
                        {
                            var newVal = Convert.ChangeType(sourceItemValue, queryTargetProp.PropertyType);
                            queryTargetProp.SetValue(target, newVal);
                        }
                    }
                }
            }
        }
    }
}
