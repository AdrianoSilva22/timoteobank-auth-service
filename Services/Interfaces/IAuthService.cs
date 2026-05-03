using TimoteoBank.AuthService.API.DTOs;

namespace TimoteoBank.AuthService.API.Services.Interfaces
{
    public interface IAuthService
    {   
        Task<string> RegisterAsync(RegisterDTO dto);
        Task<string> LoginAsync(LoginDTO dto);
    }
}
