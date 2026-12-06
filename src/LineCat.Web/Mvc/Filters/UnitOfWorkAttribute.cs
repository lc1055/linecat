using Microsoft.AspNetCore.Mvc;

namespace LineCat.Web.Mvc.Filters
{
    /// <summary>
    /// 自动提交工作单元事务
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class UnitOfWorkAttribute : ServiceFilterAttribute
    {
        /// <summary>
        /// 自动提交工作单元事务
        /// </summary>
        public UnitOfWorkAttribute()
            : base(typeof(UnitOfWorkImpl))
        { }
    }
}
