
namespace LineCat.Infrastructure.Data
{
    public static class ValueConvertExtensions
    {
        /// <summary>
        /// 将数据转换为整型   转换失败返回默认值
        /// </summary>
        /// <param name="thisValue">数据</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>返回值</returns>
        public static int ToInt32(this object? thisValue, int defaultValue = 0)
        {
            if (thisValue != null && thisValue != DBNull.Value && int.TryParse(thisValue.ToString(), out int reval))
            {
                return reval;
            }
            return defaultValue;
        }

        /// <summary>
        /// 将数据转换为长整型   转换失败返回默认值
        /// </summary>
        /// <param name="thisValue"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static long ToLong(this object? thisValue, long defaultValue = 0)
        {
            if (thisValue != null && thisValue != DBNull.Value && long.TryParse(thisValue.ToString(), out long reval))
            {
                return reval;
            }
            return defaultValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="thisValue"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static decimal ToDecimal(this object? thisValue, decimal defaultValue = 0)
        {
            if (thisValue != null && thisValue != DBNull.Value && decimal.TryParse(thisValue.ToString(), out decimal reval))
            {
                return reval;
            }
            return defaultValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="thisValue"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static float ToFloat(this object? thisValue, float defaultValue = 0)
        {
            if (thisValue != null && thisValue != DBNull.Value && float.TryParse(thisValue.ToString(), out float reval))
            {
                return reval;
            }
            return defaultValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="thisValue"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static double ToDouble(this object? thisValue, double defaultValue = 0)
        {
            if (thisValue != null && thisValue != DBNull.Value && double.TryParse(thisValue.ToString(), out double reval))
            {
                return reval;
            }
            return defaultValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="thisValue"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static DateTime? ToDateTime(this object? thisValue, DateTime? defaultValue = null)
        {
            if (thisValue != null && thisValue != DBNull.Value && DateTime.TryParse(thisValue.ToString(), out DateTime reval))
            {
                return reval;
            }
            return defaultValue;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="thisValue"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static bool ToBool(this object? thisValue, bool? defaultValue = null)
        {
            if (thisValue != null && thisValue != DBNull.Value && bool.TryParse(thisValue.ToString(), out bool reval))
            {
                return reval;
            }
            return defaultValue ?? false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="thisValue"></param>
        /// <param name="DefaultGuid"></param>
        /// <returns></returns>
        public static Guid ToGuid(this object? thisValue, Guid DefaultGuid = new Guid())
        {
            if (thisValue != null && thisValue != DBNull.Value && Guid.TryParse(thisValue.ToString(), out DefaultGuid))
            {
                return DefaultGuid;
            }
            return DefaultGuid;
        }

    }
}
