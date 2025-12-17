
using Domain.Shared;
using Domain.Shares;
using Domain.Users.Enum;
using Domain.Wallets;

namespace Domain.Users;

public class User:BaseEntity
{
    public string UserName { get;private set; }
    public string Password { get;private set; }
    public string FullName { get;private set; }
    public Guid WalletId { get; private set; }
    public int Age { get; private set; }
    public Role Role { get; private set; }
    public virtual List<Share> Shares { get; private set; }
    public Wallet Wallet { get; private set; }
    public User(Guid WalletId, string UserName ,string Password,string FullName , int Age , Role Role)
    {
        this.WalletId = WalletId;
        this.UserName = UserName;
        this.Password = Password;
        this.FullName = FullName;
        this.Age = Age;
        this.Role = Role;
    }
    public void UpdateRole(Role Role)
    {
        this.Role = Role;
        this.UpdatedAt = DateTime.Now;
    }
}
