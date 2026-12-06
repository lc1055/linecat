using System.Text.RegularExpressions;

namespace LineCat.Utility
{
    public class InputHelper
    {
        /// <summary>
        /// 确保用户的输入没有恶意代码
        /// </summary>
        /// <param name="text">要过滤的字符串</param>
        /// <param name="maxLength">最大长度</param>
        /// <returns>过滤后的字符串</returns>
        public static string SafeText(string? text, int maxLength)
        {
            if (text == null)
            {
                return string.Empty;
            }
            text = text.Trim();
            if (text == string.Empty)
            {
                return string.Empty;
            }
            if (text.Length > maxLength)
            {
                text = text.Substring(0, maxLength);
            }
            text = Regex.Replace(text, "[\\s]{2,}", " ");	//将连续的空格转换为一个空格
            text = Regex.Replace(text, "(<[b|B][r|R]/*>)+|(<[p|P](.|\\n)*?>)", "\n");	//<br>
            text = Regex.Replace(text, "(\\s*&[n|N][b|B][s|S][p|P];\\s*)+", " ");	//&nbsp;
            text = Regex.Replace(text, "<(.|\\n)*?>", string.Empty);	//any other tags
            return text;
        }

        public static string SafeText(string text)
        {
            return SafeText(text, Int32.MaxValue);
        }

        public static string HtmlFilter(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            string input = value;
            Regex regex = new Regex("<[^>]+>|</[^>]+>");
            return regex.Replace(input, "");
        }

        public static string SqlFilter(string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return source;
            }

            source = source.Replace("'", "''").Replace(";", "；").Replace("(", "（").Replace(")", "）");
            source = Regex.Replace(source, "select", "", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "insert", "", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "update", "", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "delete", "", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "drop", "", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "truncate", "", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "declare", "", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "xp_cmdshell", "", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "/add", "", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "net user", "", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "exec", "", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "execute", "", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "xp_", "x p_", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "sp_", "s p_", RegexOptions.IgnoreCase);
            source = Regex.Replace(source, "0x", "0 x", RegexOptions.IgnoreCase);
            return source;
        }



        #region 获取输入值的安全类型

        //public static string SafeString(string value, string defaultValue)
        //{
        //    if (string.IsNullOrEmpty(value))
        //    {
        //        return defaultValue;
        //    }
        //    else
        //    {
        //        return value;
        //    }
        //}

        //public static int SafeInt(object obj, int defaultValue = 0)
        //{
        //    if (obj == null) { return defaultValue; }

        //    var key = obj.ToString();
        //    if (string.IsNullOrEmpty(key) || !TextValidate.IsInteger(key))
        //    {
        //        return defaultValue;
        //    }

        //    int result;
        //    if (Int32.TryParse(key, out result))
        //    {
        //        return result;
        //    }
        //    return defaultValue;
        //}
        //public static int? SafeIntNullable(object obj, int? defaultValue = null)
        //{
        //    if (obj == null) { return defaultValue; }

        //    var key = obj.ToString();
        //    if (string.IsNullOrEmpty(key) || !TextValidate.IsInteger(key))
        //    {
        //        return defaultValue;
        //    }

        //    int result;
        //    if (Int32.TryParse(key, out result))
        //    {
        //        return result;
        //    }
        //    return defaultValue;
        //}

        //public static decimal SafeDecimal(object obj, decimal defaultValue = 0)
        //{
        //    if (obj == null) { return defaultValue; }

        //    var key = obj.ToString();
        //    if (string.IsNullOrEmpty(key) || !TextValidate.IsDecimal(key))
        //    {
        //        return defaultValue;
        //    }

        //    decimal result;
        //    if (decimal.TryParse(key, out result))
        //    {
        //        return result;
        //    }
        //    return defaultValue;
        //}
        //public static decimal? SafeDecimalNullable(object obj, decimal? defaultValue = null)
        //{
        //    if (obj == null) { return defaultValue; }

        //    var key = obj.ToString();
        //    if (string.IsNullOrEmpty(key) || !TextValidate.IsDecimal(key))
        //    {
        //        return defaultValue;
        //    }

        //    decimal result;
        //    if (decimal.TryParse(key, out result))
        //    {
        //        return result;
        //    }
        //    return defaultValue;
        //}

        //public static long SafeLong(object target, long defaultValue)
        //{
        //    if (target == null) { return defaultValue; }

        //    string tmp = target.ToString();
        //    if (string.IsNullOrWhiteSpace(tmp))
        //    {
        //        return defaultValue;
        //    }

        //    long result;
        //    if (long.TryParse(tmp, out result))
        //    {
        //        return result;
        //    }
        //    return defaultValue;
        //}
        //public static long? SafeLongNullable(object obj, long? defaultValue = null)
        //{
        //    if (obj == null) { return defaultValue; }

        //    string tmp = obj.ToString();
        //    if (string.IsNullOrWhiteSpace(tmp))
        //    {
        //        return defaultValue;
        //    }

        //    long result;
        //    if (long.TryParse(tmp, out result))
        //    {
        //        return result;
        //    }
        //    return defaultValue;
        //}

        //public static bool SafeBool(object obj, bool defaultValue)
        //{
        //    if (obj == null) { return defaultValue; }

        //    string text = obj.ToString();
        //    if (string.IsNullOrWhiteSpace(text))
        //    {
        //        return defaultValue;
        //    }

        //    bool result;
        //    if (bool.TryParse(text, out result))
        //    {
        //        return result;
        //    }
        //    return defaultValue;
        //}
        //public static bool? SafeBoolNullable(object obj, bool? defaultValue = null)
        //{
        //    if (obj == null) { return defaultValue; }

        //    string text = obj.ToString();
        //    if (string.IsNullOrWhiteSpace(text))
        //    {
        //        return defaultValue;
        //    }

        //    bool result;
        //    if (bool.TryParse(text, out result))
        //    {
        //        return result;
        //    }
        //    return defaultValue;
        //}

        //public static DateTime SafeDateTime(object obj, DateTime defaultValue)
        //{
        //    if (obj == null) { return defaultValue; }

        //    var key = obj.ToString();
        //    if (string.IsNullOrEmpty(key) || !TextValidate.IsDateTime(key))
        //    {
        //        return defaultValue;
        //    }

        //    DateTime result;
        //    if (DateTime.TryParse(key, out result))
        //    {
        //        return result;
        //    }
        //    return result;
        //}
        //public static DateTime SafeDateTime(object obj)
        //{
        //    return SafeDateTime(obj, DateTime.MinValue);
        //}
        //public static DateTime? SafeDateTimeNullable(object obj, DateTime? defaultValue = null)
        //{
        //    if (obj == null) { return defaultValue; }

        //    var key = obj.ToString();
        //    if (string.IsNullOrEmpty(key) || !TextValidate.IsDateTime(key))
        //    {
        //        return defaultValue;
        //    }

        //    DateTime result;
        //    if (DateTime.TryParse(key, out result))
        //    {
        //        return result;
        //    }
        //    return result;
        //}

        #endregion
    }
}
