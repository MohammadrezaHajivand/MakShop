using MakShop.Domain.Core.Dto;


namespace MakShop.Domain.Core.Contract.AppService;

public interface IAuthAppService
{
    Task<LoginResultDto> LoginAsync(LoginRequestDto request);
}
