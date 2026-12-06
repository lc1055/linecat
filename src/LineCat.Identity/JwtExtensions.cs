using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Configuration;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using LineCat.Identity.Models;
using LineCat.Core;
using Microsoft.IdentityModel.Tokens;
using LineCat.Core.Options;

namespace LineCat.Identity;
public static class JwtExtensions
{
    public static void AddJWT(this AuthenticationBuilder builder)
    {
        IConfiguration Configuration = builder.Services.GetConfiguration();
        var jwtSection = Configuration.GetSection("LineCat:Jwt");

        builder.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            JwtOptions jwtSettings = jwtSection.Get<JwtOptions>();
            options.TokenValidationParameters = new TokenValidationParameters()
            {
                // 验证发行人
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,

                // 验证受众人
                ValidateAudience = false,
                ValidAudience = jwtSettings.Audience,

                // 验证token的生命周期
                ValidateLifetime = true,

                // 验证签名
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),

                // 是否要求Token的Claims中必须包含Expires
                RequireExpirationTime = true,

                // 允许服务器时间偏移量(默认300秒)
                // 即我们配置的过期时间加上这个允许偏移的时间值，才是真正过期的时间(过期时间 +偏移值)
                // 也可以设置为0，ClockSkew = TimeSpan.Zero
                ClockSkew = TimeSpan.FromSeconds(jwtSettings.Expires)
            };

            //options.Events = new JwtBearerEvents
            //{
            //    OnTokenValidated = context =>
            //     {
            //         var token = context.SecurityToken as JwtSecurityToken;
            //         var identity = context.Principal?.Identity as ClaimsIdentity;
            //         if (!string.IsNullOrEmpty(token?.Issuer))
            //             context.Success();
            //         else
            //             context.Fail($"Token invalid");
            //         return Task.CompletedTask;
            //     },
            //    OnAuthenticationFailed = context =>
            //    {
            //        context.Fail(context.Exception);
            //        return Task.CompletedTask;
            //    },
            //    OnForbidden = context =>
            //    {
            //        context.Fail("403 forbidden");
            //        return Task.CompletedTask;
            //    },
            //    OnChallenge = context =>
            //    {
            //        var error = context.Error;
            //        return Task.CompletedTask;
            //    },
            //    OnMessageReceived = context =>
            //    {
            //        var token = context.Token;
            //        return Task.CompletedTask;
            //    }
            //};

        });

    }
}
