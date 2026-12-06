using System;
using System.Collections.Concurrent;

namespace LineCat.Core.Options
{
    public class LineCatOptions
    {

        public LineCatOptions()
        {
            DbContexts = new ConcurrentDictionary<string, LineCatDbContextOptions>(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 获取 数据上下文配置信息
        /// </summary>
        public IDictionary<string, LineCatDbContextOptions> DbContexts { get; }


        public LineCatDbContextOptions? GetDbContextOptions(Type dbContextType)
        {
            return DbContexts.Values.SingleOrDefault(m => m.DbContextType == dbContextType);
        }



        public MailSenderOptions MailSender { get; set; }

        public JwtOptions Jwt { get; set; }
    }
}
