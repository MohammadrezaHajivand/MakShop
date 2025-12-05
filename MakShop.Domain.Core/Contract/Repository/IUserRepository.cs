namespace MakShop.Domain.Core.Contract.Repository;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
}




