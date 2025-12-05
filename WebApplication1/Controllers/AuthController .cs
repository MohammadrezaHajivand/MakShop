using MakShop.Domain.Core.Contract.AppService;
using MakShop.Domain.Core.Dto;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class AuthController : Controller
{
    private readonly IAuthAppService _authAppService;

    public AuthController(IAuthAppService authAppService)
    {
        _authAppService = authAppService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        var result = await _authAppService.LoginAsync(new LoginRequestDto
        {
            Username = vm.Username,
            Password = vm.Password
        });

        if (!result.Success)
        {
            vm.ErrorMessage = result.ErrorMessage;
            return View(vm);
        }

        HttpContext.Session.SetInt32("UserId", result.UserId.Value);
        HttpContext.Session.SetString("Username", result.Username);

        return RedirectToAction("Index", "Home");
    }
}


