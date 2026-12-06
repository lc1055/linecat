using System.Security.Claims;
using LineCat.Identity.Models;

namespace LineCat.Identity
{
    /// <summary>
    /// 登录信息提供器 基类
    /// </summary>
    /// <typeparam name="TUser"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class UserClaimsProviderBase<TUser, TKey> : IUserClaimsProvider<TUser, TKey> where TUser : IdentityUser<TKey> where TKey : IEquatable<TKey>
    {
        /// <summary>
        /// 生成用户信息。虚方法默认实现，通常由子类重写更详细的用户信息
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public virtual Task<List<Claim>> GenerateClaimsAsync(TUser user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
            };
            return Task.FromResult(claims);
        }

        /// <summary>
        /// todo
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public virtual void Delete()
        {
            throw new NotImplementedException();
        }
    }
}
