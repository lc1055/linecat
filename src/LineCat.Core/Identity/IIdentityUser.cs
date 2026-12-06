
namespace LineCat.Core.Identity
{
    public interface IIdentityUser<out TKey> : IUser<TKey>
    {
        string Password { get; set; }
        int PasswordFormat { get; set; }
        string? Salt { get; set; }
    }
}
