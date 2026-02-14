using Microsoft.AspNetCore.Mvc;
using Products.Interfaces;
using Products.Models;

namespace Products.Controllers;

[Route("api/Auth")]
[ApiController]
public class UserController: ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public ActionResult RegisterUser([FromBody] RegisterUserDto registerUserDto)
    {
        _userService.RegisterUser(registerUserDto);
        return Ok();
    }

    [HttpPost("login")]
    public ActionResult LoginUser([FromBody] LoginDto loginDto)
    {
        string token = _userService.GenerateJwt(loginDto);
        return Ok(token);
    }
}