using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LineCat.Core.Options
{
    public class LineCatDbContextOptions
    {
        /// <summary>
        /// 初始化一个<see cref="OsharpDbContextOptions"/>类型的新实例
        /// </summary>
        public LineCatDbContextOptions()
        {
            LazyLoadingProxiesEnabled = false;
            AuditEntityEnabled = false;
            AutoMigrationEnabled = false;
        }

        /// <summary>
        /// 获取 上下文类型
        /// </summary>
        public Type DbContextType => string.IsNullOrEmpty(DbContextTypeName) ? null : Type.GetType(DbContextTypeName, true);

        /// <summary>
        /// 获取或设置 上下文类型全名
        /// </summary>
        [Required(ErrorMessage = "上下文类型全名不能为空")]
        public string DbContextTypeName { get; set; }

        /// <summary>
        /// 获取或设置 主数据库连接字符串
        /// </summary>
        [Required(ErrorMessage = "数据库连接串不能为空")]
        public string ConnectionString { get; set; }

        /// <summary>
        /// 获取或设置 数据库类型
        /// </summary>
        public Entity.DatabaseType DatabaseType { get; set; }

        /// <summary>
        /// 获取或设置 从数据库选择策略名
        /// </summary>
        public string SlaveSelectorName { get; set; }

        ///// <summary>
        ///// 获取或设置 从数据库选项集合
        ///// </summary>
        //public SlaveDatabaseOptions[] Slaves { get; set; }

        /// <summary>
        /// 获取或设置 是否启用延迟加载代理
        /// </summary>
        public bool LazyLoadingProxiesEnabled { get; set; }

        /// <summary>
        /// 获取或设置 是否允许审计实体
        /// </summary>
        public bool AuditEntityEnabled { get; set; }

        /// <summary>
        /// 获取或设置 是否自动迁移
        /// </summary>
        public bool AutoMigrationEnabled { get; set; }
    }
}
