
namespace LineCat.Infrastructure
{
    /// <summary>
    /// 参照js命名的json操作类
    /// </summary>
    public static class JSON
    {
        /// <summary>
        /// 参照js命名的序列化方法
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string Stringify(object obj)
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(obj);
        }

        /// <summary>
        /// 参照js命名的反序列化方法
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsonStr"></param>
        /// <returns></returns>
        public static T Parse<T>(string jsonStr)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(jsonStr);
        }

        /// <summary>
        /// 将json字符串解析成匿名类
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsonStr"></param>
        /// <param name="anonymousTypeObject"></param>
        /// <returns></returns>
        public static T ParseAnonymousType<T>(string jsonStr, T anonymousTypeObject)
        {
            T t = Newtonsoft.Json.JsonConvert.DeserializeAnonymousType(jsonStr, anonymousTypeObject);
            return t;
        }


        //暂时还不知道怎么使用
        public static void GlobalSetting()
        {
            Newtonsoft.Json.JsonSerializerSettings setting = new Newtonsoft.Json.JsonSerializerSettings();
            Newtonsoft.Json.JsonConvert.DefaultSettings = new Func<Newtonsoft.Json.JsonSerializerSettings>(() =>
            {
                //日期类型默认格式化处理
                setting.DateFormatHandling = Newtonsoft.Json.DateFormatHandling.MicrosoftDateFormat;
                setting.DateFormatString = "yyyy-MM-dd HH:mm:ss";

                //空值处理
                setting.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;

                return setting;
            });
        }

        /// <summary>
        /// 将url参数转成json格式字符串
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static string FormatUrl(string url)
        {
            var result = "";
            if (string.IsNullOrEmpty(url))
            {
                return result;
            }

            if (!url.Contains("="))
            {
                return result;
            }

            var query = url;
            if (url.Contains("?"))
            {
                query = url.Split('?')[1];
            }
            if (string.IsNullOrEmpty(query))
            {
                return result;
            }

            var groups = query.Split('&');
            foreach (var g in groups)
            {
                var kv = g.Split('=');
                var key = kv[0];
                var value = kv[1];
                if (!string.IsNullOrEmpty(key))
                {
                    result += $"\"{key}\":\"{value}\",";
                }
            }
            if (result.Length > 0)
            {
                result = "{" + result.TrimEnd(',') + "}";
            }
            return result;
        }

    }
}
