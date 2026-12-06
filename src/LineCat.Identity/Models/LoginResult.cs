using LineCat.Infrastructure.Dtos;
using LineCat.Infrastructure.Reflection;
using System.ComponentModel;

namespace LineCat.Identity.Models;

/// <summary>
/// 登录结果枚举
/// </summary>
public enum LoginResultEnum
{
    /// <summary>
    /// 登录状态正常
    /// </summary>
    [Description("登录成功")]
    Succeed,

    /// <summary>
    /// 用户不存在
    /// </summary>
    [Description("用户不存在")]
    Err_UserNotExist,

    /// <summary>
    /// 管理员不存在
    /// </summary>
    [Description("管理员不存在")]
    Err_AdminNotExist,

    /// <summary>
    /// 用户密码错误
    /// </summary>
    [Description("用户密码错误")]
    Err_PwdError,

    /// <summary>
    /// 管理员密码错误
    /// </summary>
    [Description("管理员密码错误")]
    Err_AdminPwdError,

    /// <summary>
    /// 用户被锁定
    /// </summary>
    [Description("用户被锁定")]
    Err_Locked,

    /// <summary>
    /// 管理员锁定
    /// </summary>
    [Description("管理员锁定")]
    Err_AdminLocked,
    
    /// <summary>
    /// 用户IP被限制
    /// </summary>
    [Description("用户IP被限制")]
    Err_IPLimited,

    /// <summary>
    /// 用户权限不足
    /// </summary>
    [Description("用户权限不足")]
    Err_NoAuthority,

    /// <summary>
    /// 非管理员
    /// </summary>
    [Description("非管理员")]
    Err_NotAdmin,

    /// <summary>
    /// 连续登录错误锁定
    /// </summary>
    [Description("连续登录失败，账号锁定")]
    Err_DurativeLogError,

}


public class LoginResult : ApiResult
{
    /// <summary>
    /// 成功
    /// </summary>
    public void LoginSuccess(object? data = null)
    {
        code = ApiResultCode.Success;
        this.msg = LoginResultEnum.Succeed.GetEnumDescription();
        this.data = data;
    }

    /// <summary>
    /// 失败
    /// </summary>
    /// <param name="resultEnum"></param>
    /// <param name="data"></param>
    public void LoginFail(LoginResultEnum resultEnum, object? data = null)
    {
        code = ApiResultCode.Fail;
        this.msg = resultEnum.ToDescription();
        this.data = data;
    }

}
