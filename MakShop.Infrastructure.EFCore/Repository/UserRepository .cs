using MakShop.Domain.Core.Contract.Repository;
using MakShop.Infrastructure.EFCore.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MakShop.Infrastructure.EFCore.Repository;

public class UserRepository : IUserRepository
{
    private readonly ShopDbContext _context;

    public UserRepository(ShopDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
    }
}


