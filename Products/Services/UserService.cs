using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Products.Entities;
using Products.Exceptions;
using Products.Interfaces;
using Products.Models;

namespace Products.Services;

public class UserService : IUserService
{
    private readonly ProductsDbContext _dbContext;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly AuthenticationSettings _authenticationSettings;
    
    public UserService(ProductsDbContext dbContext, IPasswordHasher<User> passwordHasher, AuthenticationSettings authenticationSettings)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _authenticationSettings = authenticationSettings;
    }

    public string GenerateJwt(LoginDto loginDto)
    {
        var user = _dbContext.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.Email == loginDto.Email);

        if (user is null)
        {
            throw new BadRequestException("Invalid username or password");
        }

        var results = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);

        if (results == PasswordVerificationResult.Failed)
        {
            throw new BadRequestException("Invalid username or password");
        }

        var claims = new List<Claim>()
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
            new Claim(ClaimTypes.Role, user.Role.Name)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_authenticationSettings.JwtKey));
        var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.Now.AddDays(_authenticationSettings.JwtExpireDays);
        
        var token = new JwtSecurityToken(_authenticationSettings.JwtIssuer, _authenticationSettings.JwtIssuer, claims, expires: expires, signingCredentials: cred);
        
        var tokenHandler = new JwtSecurityTokenHandler();
        return tokenHandler.WriteToken(token);
    }

    public void RegisterUser(RegisterUserDto registerUserDto)
    {
        var newUser = new User()
        {
            Email = registerUserDto.Email,
            FirstName = registerUserDto.FirstName,
            LastName = registerUserDto.LastName,
            RoleId = registerUserDto.RoleId
        };
        
        var hashedPassword = _passwordHasher.HashPassword(newUser, registerUserDto.Password);
        newUser.PasswordHash = hashedPassword;
        
        _dbContext.Users.Add(newUser);
        _dbContext.SaveChanges();
    }
}