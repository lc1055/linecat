using System.ComponentModel;
using LineCat.Core.Entity;
using LineCat.Core.Identity;
using LineCat.Infrastructure;
using Microsoft.AspNetCore.Http;

namespace LineCat.Identity.Models
{
    public class IdentityUser<TKey> : EntityBase<TKey>, IIdentityUser<TKey> where TKey : IEquatable<TKey>
    {
        public virtual string UserName { get; set; } = "";
        public virtual string Password { get; set; } = "";
        public virtual int PasswordFormat { get; set; }
        public virtual string? Salt { get; set; }

    }
}
