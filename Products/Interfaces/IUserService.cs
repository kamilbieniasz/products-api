using Products.Models;

namespace Products.Interfaces;

public interface IUserService
{
    string GenerateJwt(LoginDto loginDto);
    void RegisterUser(RegisterUserDto registerUserDto);
}