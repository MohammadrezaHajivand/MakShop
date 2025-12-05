using MakShop.Domain.Core.Contract.Repository;
using MakShop.Domain.Core.Contract.Service;

namespace MakShop.Domain.Service.Servoce
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _userRepository.GetByUsernameAsync(username);
        }
    }


}
