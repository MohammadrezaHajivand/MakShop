using MakShop.Domain.Core.Contract.AppService;
using MakShop.Domain.Core.Contract.Service;
using MakShop.Domain.Core.Dto;

namespace MakShop.Application.AppService;

public class AuthAppService : IAuthAppService
{
    private readonly IUserService _userService;

    public AuthAppService(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<LoginResultDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _userService.GetUserByUsernameAsync(request.Username);

        if (user == null)
        {
            return new LoginResultDto
            {
                Success = false,
                ErrorMessage = "کاربری با این نام وجود ندارد."
            };
        }

 
        if (user.PasswordHash != request.Password)
        {
            return new LoginResultDto
            {
                Success = false,
                ErrorMessage = "رمز عبور اشتباه است."
            };
        }

        return new LoginResultDto
        {
            Success = true,
            UserId = user.Id,
            Username = user.Username
        };
    }
}


