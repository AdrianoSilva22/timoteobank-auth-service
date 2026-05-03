using TimoteoBank.AuthService.API.Entities;

namespace TimoteoBank.AuthService.API.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(UserEntity user);
    }
}