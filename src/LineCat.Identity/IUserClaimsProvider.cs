using System.Security.Claims;
using LineCat.Core.Identity;

namespace LineCat.Identity
{
    /// <summary>
    /// 登录信息提供器
    /// </summary>
    /// <typeparam name="TUser"></typeparam>
    public interface IUserClaimsProvider<TUser, TKey> where TUser : IIdentityUser<TKey>
    {
        /// <summary>
        /// 从用户对象中取相关信息，生成用户登录信息
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        Task<List<Claim>> GenerateClaimsAsync(TUser user);

        void Delete();
    }
}
