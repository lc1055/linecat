using LineCat.Core.Options;
using LineCat.Identity.Models;
using LineCat.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LineCat.Identity
{
    public class SignInManager<TUser, TKey> where TUser : IdentityUser<TKey> where TKey : IEquatable<TKey>
    {
        /// <summary>
        /// 登录失败次数
        /// </summary>
        public const string LoginFailCount = "SYS_FAILCOUNT";


        UserManager<TUser, TKey> _userManager;
        IUserClaimsProvider<TUser, TKey> _claimsProv;
        IHttpContextAccessor _contextAccessor;
        IMemoryCache _cache;

        public SignInManager(IHttpContextAccessor contextAccessor, IMemoryCache cache, UserManager<TUser, TKey> userManager, IUserClaimsProvider<TUser, TKey> claimsProv)
        {
            _contextAccessor = contextAccessor;
            _cache = cache;
            _userManager = userManager;
            _claimsProv = claimsProv;
        }

        public async Task<LoginResult> SignInAsync(string account, string password, bool jwt = false)
        {
            var r = new LoginResult();

            var _user = _userManager.FindByName(account);
            if (_user == null)
            {
                r.LoginFail(LoginResultEnum.Err_UserNotExist);
                return r;
            }

            var cacheKey = $"{LoginFailCount}_{account}";

            //对密码输入错误次数的处理 从缓存取
            int failCount = 0;
            _cache.TryGetValue(cacheKey, out string? nameCountTime);
            if (!string.IsNullOrWhiteSpace(nameCountTime))
            {
                failCount = nameCountTime.ToInt32();
                if (failCount > 4)
                {
                    r.LoginFail(LoginResultEnum.Err_DurativeLogError);
                    return r;
                }
            }

            LoginResultEnum _result = LoginResultEnum.Succeed;
            if (_user.PasswordFormat == 0)
            {
                if (_user.Password != password)
                {
                    _result = LoginResultEnum.Err_PwdError;
                }
            }
            else if (_user.PasswordFormat == 1)
            {
                string pwd = Utility.Security.HashHelper.GetMd5(password);
                if (_user.Password != pwd)
                {
                    _result = LoginResultEnum.Err_PwdError;
                }
            }
            else if (_user.PasswordFormat == 2)
            {
                var password_salt = password + _user.Salt;
                string pwd = Utility.Security.HashHelper.GetMd5(password_salt);
                if (_user.Password != pwd)
                {
                    _result = LoginResultEnum.Err_PwdError;
                }
                else
                {
                    //生成新salt码，存库
                    _user.Salt = LineCat.Utility.RandHelper.Number(4);
                    //将password+新salt码生成md5，作为新密码存库
                    _user.Password = Utility.Security.HashHelper.GetMd5(password + _user.Salt);
                    //_user.LastActivityDate = DateTime.Now;
                    //_user.LastActivityIP = _contextAccessor.HttpContext?.Request?.GetIpAddress() ?? "";
                    await _userManager.UpdateAsync(_user);
                }
            }

            if (_result == LoginResultEnum.Err_PwdError)
            {
                //对密码输入错误次数的处理 存入缓存
                var count = (failCount + 1).ToString();
                _cache.Set(cacheKey, count, new DateTimeOffset(DateTime.Now.AddMinutes(5)));

                r.LoginFail(LoginResultEnum.Err_PwdError);
                return r;
            }
            _cache.Remove(cacheKey);

            if (_contextAccessor.HttpContext == null)
            {
                throw new Exception("http请求异常");
            }

            var claims = await _claimsProv.GenerateClaimsAsync(_user);
            if (claims == null || claims.Count == 0)
            {
                //创建一个默认的登录信息
                claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, _user.Id.ToString()!),
                    new Claim(ClaimTypes.Name, _user.UserName)
                };
            }

            if (!jwt)
            {
                var _scheme = Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme;
                var claimsIdentity = new ClaimsIdentity(claims, _scheme);
                await _contextAccessor.HttpContext.SignInAsync(_scheme, new ClaimsPrincipal(claimsIdentity));
                r.LoginSuccess();
            }
            else
            {
                r.LoginSuccess(claims);
            }

            return r;
        }

        public async Task<LoginResult> GetToken(JwtOptions settings, string account, string password)
        {
            var r = await SignInAsync(account, password, true);

            if (!r.IsSuccess())
            {
                return r;
            }

            var claims = r.data as List<Claim>;

            var jwtTokenOptions = settings;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtTokenOptions.Secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //令牌
            var expires = DateTime.Now.AddMinutes(jwtTokenOptions.Expires);
            var token = new JwtSecurityToken(
                issuer: jwtTokenOptions.Issuer,
                audience: jwtTokenOptions.Audience,
                claims: claims,
                notBefore: DateTime.Now,
                expires: expires,
                signingCredentials: credentials
                );
            string jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

            r.data = jwtToken;
            return r;
        }

        public async Task SignOutAsync(string scheme = CookieAuthenticationDefaults.AuthenticationScheme)
        {
            if (_contextAccessor.HttpContext != null)
            {
                await _contextAccessor.HttpContext.SignOutAsync(scheme);


                _claimsProv?.Delete();

            }
        }
    }
}
