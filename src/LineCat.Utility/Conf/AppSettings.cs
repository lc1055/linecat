using Microsoft.Extensions.Configuration;

namespace LineCat.Utility.Conf
{
    /// <summary>
    /// 对IConfiguration的包装，使用方法：见<see cref="LineCat.Infrastructure.Data.Singleton{T}.Instance"/>
    /// </summary>
    public class AppSettings
    {
        private readonly IConfiguration _configuration;

        /// <summary>
        /// 构造函数 初始化AppSettings
        /// </summary>
        /// <param name="configuration"></param>
        public AppSettings(IConfiguration? configuration = null)
        {
            _configuration = Infrastructure.Data.Singleton<IConfiguration>.Instance!;
            if (configuration != null)
            {
                _configuration = configuration;
            }
        }



        public IConfigurationSection GetSection(string key)
        {
            var sec = _configuration.GetSection(key);
            return sec;
        }

        public T GetSection<T>(string key)
        {
            var t = _configuration.GetSection(key).Get<T>();
            return t;
        }

        /// <summary>
        /// 获取appsettings.json中的配置项
        /// eg. 
        /// GetString("key1:key1_1", "false")
        /// </summary>
        /// <param name="sections"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public string GetString(string sections, string? defaultValue = null)
        {
            try
            {
                var conf = _configuration[sections];
                if (conf == null)
                {
                    if (defaultValue != null)
                    {
                        return defaultValue;
                    }
                    return "";
                }
                return conf;
            }
            catch (Exception)
            {
                return "";
            }
        }

        public string GetString(params string[] sections)
        {
            try
            {
                var val = string.Empty;
                for (int i = 0; i < sections.Length; i++)
                {
                    val += sections[i] + ":";
                }
                return _configuration[val.TrimEnd(':')] ?? "";
            }
            catch (Exception)
            {
                return "";
            }
        }
    }
}
