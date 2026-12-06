
using LineCat.Infrastructure.Reflection;

namespace LineCat.Infrastructure.Dtos
{
    /// <summary>
    /// Api统一响应格式
    /// </summary>
    public interface IApiResult
    {
        public ApiResultCode code { get; set; }

        public string? msg { get; set; }
    }

    /// <summary>
    /// Api统一响应格式
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IApiResult<T> : IApiResult
    {
        public T? data { get; set; }
    }



    public class ApiResult<T> : IApiResult<T>
    {
        /// <summary>
        /// 初始化一个<see cref="ApiResult"/>类型的新实例
        /// </summary>
        public ApiResult() : this(false)
        {
        }

        /// <summary>
        /// 初始化一个<see cref="ApiResult"/>类型的新实例
        /// </summary>
        public ApiResult(bool isOK, string? msg = null, T? data = default)
        {
            this.code = isOK ? ApiResultCode.Success : ApiResultCode.Fail;
            this.msg = msg ?? code.ToDescription();
            this.data = data;
        }

        /// <summary>
        /// 获取或设置 Ajax操作结果类型
        /// </summary>
        public ApiResultCode code { get; set; }

        /// <summary>
        /// 获取或设置 消息内容
        /// </summary>
        public string msg { get; set; } = "";

        /// <summary>
        /// 获取或设置 返回数据
        /// </summary>
        public T? data { get; set; }


        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess()
        {
            return code == ApiResultCode.Success;
        }

        /// <summary>
        /// 是否错误
        /// </summary>
        public bool IsError()
        {
            return code == ApiResultCode.Fail;
        }

        /// <summary>
        /// 成功
        /// </summary>
        public void Success(string? msg = null, T? data = default)
        {
            this.code = ApiResultCode.Success;
            this.msg = msg ?? "操作成功";
            this.data = data;
        }

        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="data"></param>
        public void Fail(string? msg = null, T? data = default)
        {
            this.code = ApiResultCode.Fail;
            this.msg = msg ?? "操作失败";
            this.data = data;
        }

        /// <summary>
        /// 数据不存在
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="data"></param>
        public void NotFound(string? msg = null, T? data = default)
        {
            this.code = ApiResultCode.NotFound;
            this.msg = msg ?? "数据不存在";
            this.data = data;
        }

        public void Forbidden(string? msg = null)
        {
            this.code = ApiResultCode.Forbidden;
            this.msg = msg ?? "未授权";
            this.data = data;
        }
    }


    public class ApiResult : ApiResult<object>
    {
        public ApiResult() : base(false)
        {

        }

        public ApiResult(bool isOK, string? msg = null, object? data = default) : base(isOK, msg, data)
        {

        }
    }
}
