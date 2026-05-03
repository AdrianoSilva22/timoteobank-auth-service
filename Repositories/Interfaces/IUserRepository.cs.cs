using TimoteoBank.AuthService.API.Entities;

namespace TimoteoBank.AuthService.API.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<UserEntity?> GetUserByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task AddUserAsync(UserEntity user);
    }
}