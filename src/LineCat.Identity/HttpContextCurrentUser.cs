using LineCat.Core.Identity;
using LineCat.Identity.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace LineCat.Identity
{
    /// <summary>
    /// 当前登录用户
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    public class HttpContextCurrentUser<TKey> : ICurrentUser<TKey> where TKey : IEquatable<TKey>
    {
        private readonly IHttpContextAccessor _context;

        private readonly List<Claim> claims = new List<Claim>();

        public HttpContextCurrentUser(IServiceProvider serviceProvider)
        {
            _context = serviceProvider.GetRequiredService<IHttpContextAccessor>();

            var user = _context.HttpContext?.User?.Identity as System.Security.Claims.ClaimsIdentity;
            if (user != null)
            {
                claims = user.Claims.ToList();
            }
        }

        
        public TKey Id
        {
            get
            {
                var claim = claims.FirstOrDefault(p => p.Type == System.Security.Claims.ClaimTypes.NameIdentifier);
                return ConvertKey(claim?.Value ?? "");
            }
        }

        public string UserName
        {
            get
            {
                var claim = claims.FirstOrDefault(p => p.Type == System.Security.Claims.ClaimTypes.Name);
                return claim?.Value ?? "游客";
            }
        }

        public bool IsAuthenticated =>
            _context.HttpContext?.User?.Identity?.IsAuthenticated == true;




        private static TKey ConvertKey(string value)
        {
            if (typeof(TKey) == typeof(string))
            {
                return (TKey)(object)value;
            }

            if (string.IsNullOrWhiteSpace(value))
            {
                return default!;
            }

            var targetType = Nullable.GetUnderlyingType(typeof(TKey)) ?? typeof(TKey);

            if (targetType.IsEnum)
            {
                return (TKey)Enum.Parse(targetType, value, ignoreCase: true);
            }

            var converter = TypeDescriptor.GetConverter(targetType);
            if (converter.CanConvertFrom(typeof(string)))
            {
                return (TKey)converter.ConvertFromInvariantString(value)!;
            }

            return (TKey)Convert.ChangeType(value, targetType);
        }

    }
}
