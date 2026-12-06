using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace LineCat.Utility
{
    /// <summary>
    /// 小工具类
    /// </summary>
    public class Utils
    {
        public static string GetAssemblyNameVersion()
        {
            var name = "LineCat.Version.";
            var ver = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString();
            return name + ver ?? "2";
        }


        /// <summary>
        /// 获取GUID字符串，去除了中间的短横，即长度是32
        /// </summary>
        /// <returns></returns>
        public static string GetGuidString()
        {
            //return Guid.NewGuid().ToString("N");
            return Guid.NewGuid().ToString().Replace("-", "");
        }

        public static string UrlDecode(string urlToDecode)
        {
            if (string.IsNullOrEmpty(urlToDecode))
            {
                return urlToDecode;
            }
            return HttpUtility.UrlDecode(urlToDecode, Encoding.UTF8);
        }

        public static string UrlEncode(string urlToEncode)
        {
            if (string.IsNullOrEmpty(urlToEncode))
            {
                return urlToEncode;
            }
            return HttpUtility.UrlEncode(urlToEncode, Encoding.UTF8);
        }



        /// <summary>
        /// 计算时间段的周数
        /// </summary>
        /// <param name="d1"></param>
        /// <param name="d2"></param>
        /// <returns></returns>
        public static int CountWeekInTimeSpan(DateTime d1, DateTime d2)
        {
            TimeSpan ts = d1 - d2;
            DateTime dt = ts.TotalDays > 0 ? d1 : d2;
            int days = (int)System.Math.Abs(ts.TotalDays) + (7 - (int)dt.DayOfWeek);
            return days / 7 + (days % 7 == 0 ? 0 : 1);
        }
        /// <summary>
        /// 获得当月的第一天
        /// </summary>
        /// <returns></returns>
        public static DateTime GetFristDayOfMonth()
        {
            return new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        }
        /// <summary>
        /// 获得当月的最后一天
        /// </summary>
        /// <returns></returns>
        public static DateTime GetLastDayOfMonth()
        {
            return GetFristDayOfMonth().AddMonths(1).AddDays(-1);
        }
        /// <summary>
        /// 将英文星期几转化为中文星期几
        /// </summary>
        /// <param name="DayOfWeek"></param>
        /// <returns></returns>
        public static string ConvertWeekDayToChinese(DateTime time)
        {
            string DayOfWeek = time.DayOfWeek.ToString();
            switch (DayOfWeek)
            {
                case "Monday":
                    DayOfWeek = "周一";
                    break;
                case "Tuesday":
                    DayOfWeek = "周二";
                    break;
                case "Wednesday":
                    DayOfWeek = "周三";
                    break;
                case "Thursday":
                    DayOfWeek = "周四";
                    break;
                case "Friday":
                    DayOfWeek = "周五";
                    break;
                case "Saturday":
                    DayOfWeek = "周六";
                    break;
                case "Sunday":
                    DayOfWeek = "周日";
                    break;
                default:
                    break;
            }
            return DayOfWeek;
        }




        /// <summary>
        /// 获取枚举的描述
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string GetEnumDescription(Enum obj)
        {
            string objName = obj.ToString();
            Type t = obj.GetType();
            FieldInfo? fi = t.GetField(objName);
            if (fi == null)
            {
                return "";
            }
            DescriptionAttribute[] arrDesc = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

            return arrDesc[0].Description;
        }


        #region base64
        /// <summary>
        /// Base64加密
        /// </summary>
        /// <param name="codeName">加密采用的编码方式</param>
        /// <param name="source">待加密的明文</param>
        /// <returns></returns>
        public static string EncodeBase64(Encoding encode, string source)
        {
            string enstring = "";
            byte[] bytes = encode.GetBytes(source);
            try
            {
                enstring = Convert.ToBase64String(bytes);
            }
            catch
            {
                enstring = source;
            }
            return enstring;
        }

        /// <summary>
        /// Base64加密，采用utf8编码方式加密
        /// </summary>
        /// <param name="source">待加密的明文</param>
        /// <returns>加密后的字符串</returns>
        public static string EncodeBase64(string source)
        {
            return EncodeBase64(Encoding.UTF8, source);
        }

        /// <summary>
        /// Base64解密
        /// </summary>
        /// <param name="codeName">解密采用的编码方式，注意和加密时采用的方式一致</param>
        /// <param name="result">待解密的密文</param>
        /// <returns>解密后的字符串</returns>
        public static string DecodeBase64(Encoding encode, string result)
        {
            if (!IsBase64String(result))
                return result;

            string decode = "";
            byte[] bytes = Convert.FromBase64String(result);
            try
            {
                decode = encode.GetString(bytes);
            }
            catch
            {
                decode = result;
            }
            return decode;
        }

        /// <summary>
        /// Base64解密，采用utf8编码方式解密
        /// </summary>
        /// <param name="result">待解密的密文</param>
        /// <returns>解密后的字符串</returns>
        public static string DecodeBase64(string result)
        {
            return DecodeBase64(Encoding.UTF8, result);
        }

        /// <summary>
        /// 是否为base64编码的字符串
        /// </summary>
        /// <param name="code"></param>
        public static bool IsBase64String(string code)
        {
            try
            {
                Convert.FromBase64String(code);
            }
            catch
            {
                return false;
            }
            return true;
        }
        #endregion


        
    }
}
