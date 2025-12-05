namespace MakShop.Domain.Core.Contract.Service;

public interface IUserService
{
    Task<User?> GetUserByUsernameAsync(string username);
}
