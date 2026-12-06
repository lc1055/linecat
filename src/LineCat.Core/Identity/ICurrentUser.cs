using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LineCat.Core.Identity
{
    public interface ICurrentUser<TUserKey> where TUserKey : IEquatable<TUserKey>
    {
        TUserKey Id { get; }
        string UserName { get; }
        bool IsAuthenticated { get; }
    }
}
