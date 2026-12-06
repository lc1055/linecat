
using System.ComponentModel;

namespace LineCat.Infrastructure.Dtos
{
    public enum ApiResultCode
    {
        /// <summary>
        /// 操作成功
        /// </summary>
        [Description("操作成功")]
        Success = 200,

        ///// <summary>
        ///// 消息结果类型
        ///// </summary>
        //[Description("消息结果类型")]
        //Info = 203,

        /// <summary>
        /// 操作失败
        /// </summary>
        [Description("操作失败")]
        Fail = 400,

        /// <summary>
        /// 用户未登录
        /// </summary>
        [Description("用户未登录")]
        UnAuth = 401,

        /// <summary>
        /// 权限不足
        /// </summary>
        [Description("权限不足")]
        Forbidden = 403,

        /// <summary>
        /// 资源未找到
        /// </summary>
        [Description("资源未找到")]
        NotFound = 404,

        /// <summary>
        /// 不支持的请求方式
        /// </summary>
        [Description("不支持的请求方式")]
        UnSupportedMethod = 405,

        /// <summary>
        /// 不支持的媒体类型
        /// </summary>
        [Description("不支持的媒体类型")]
        UnSupportedMideaType = 415,

        /// <summary>
        /// 资源被锁定
        /// </summary>
        [Description("资源被锁定")]
        Locked = 423,

        /// <summary>
        /// 服务器错误
        /// </summary>
        [Description("服务器错误")]
        ServerError = 500
    }

}
