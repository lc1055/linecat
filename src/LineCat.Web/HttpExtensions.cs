using LineCat.Infrastructure.Data;
using Microsoft.AspNetCore.Http;

namespace LineCat.Web
{
    public static class HttpExtensions
    {
        public static bool UseJson(this HttpRequest request)
        {
            return request.IsAjaxRequest() || request.IsJsonContextType();
        }

        public static bool IsAjaxRequest(this HttpRequest request)
        {
            Check.NotNull(request);

            if (!string.Equals(request.Query["X-Requested-With"], "XMLHttpRequest", StringComparison.Ordinal))
            {
                return string.Equals(request.Headers.XRequestedWith, "XMLHttpRequest", StringComparison.Ordinal);
            }
            return true;

        }

        public static bool IsJsonContextType(this HttpRequest request)
        {
            Check.NotNull(request);
            bool flag = request.Headers?["Content-Type"].ToString().IndexOf("application/json", StringComparison.OrdinalIgnoreCase) > -1
                || request.Headers?["Content-Type"].ToString().IndexOf("text/json", StringComparison.OrdinalIgnoreCase) > -1;
            if (flag)
            {
                return true;
            }
            flag = request.Headers?["Accept"].ToString().IndexOf("application/json", StringComparison.OrdinalIgnoreCase) > -1
                || request.Headers?["Accept"].ToString().IndexOf("text/json", StringComparison.OrdinalIgnoreCase) > -1;
            return flag;
        }

        public static string GetIpAddress(this HttpRequest request)
        {
            var context = request.HttpContext;
            if (context == null)
            {
                return "";
            }

            // 获取客户端的IP地址
            string remoteIpAddress = context.Connection.RemoteIpAddress?.ToString() ?? "";

            // 如果使用了代理服务器，需要考虑获取代理服务器的IP地址
            if (context.Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                var X_Forwarded_For = context.Request.Headers["X-Forwarded-For"];
                remoteIpAddress = X_Forwarded_For.ToString();
            }

            return remoteIpAddress;
        }
    }
}
