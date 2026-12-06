using LineCat.Core.Entity;
using LineCat.Identity.Models;
using Microsoft.Extensions.DependencyInjection;

namespace LineCat.Identity
{
    public class UserManager<TUser, TKey> where TUser : IdentityUser<TKey> where TKey : IEquatable<TKey>
    {
        IServiceProvider _serviceProvider;

        public UserManager(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IRepository<TUser, TKey> UserRepository => _serviceProvider.GetService<IRepository<TUser, TKey>>();

        public TUser? FindByName(string userName)
        {
            var user = UserRepository.QueryAsNoTracking().FirstOrDefault(p => p.UserName.Equals(userName));
            return user;
        }

        public async Task<TUser> CreateAsync(TUser user)
        {
            await UserRepository.InsertAsync(user);
            return user;
        }

        public async Task<int> UpdateAsync(TUser user)
        {
            var r = await UserRepository.UpdateAsync(user);
            return r;
        }

        public async Task<int> DeleteAsync(TUser user)
        {
            var r = await UserRepository.DeleteAsync(user);
            return r;
        }
    }
}
