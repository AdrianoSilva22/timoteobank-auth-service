using TimoteoBank.AuthService.API.DTOs;
using TimoteoBank.AuthService.API.Entities;
using TimoteoBank.AuthService.API.Repositories.Interfaces;
using TimoteoBank.AuthService.API.Services.Interfaces;
using BCrypt.Net;
using MassTransit.Testing;
using MassTransit;
using TimoteoBank.AuthService.API.Infra.Rabbitmq.Events;

namespace TimoteoBank.AuthService.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _jwtService;
        private readonly IPublishEndpoint _publishEndpoint;
        public AuthService(IUserRepository authRepository, ITokenService jwtService, IPublishEndpoint publishEndpoint)
        {
            _userRepository = authRepository;
            _jwtService = jwtService;
            _publishEndpoint = publishEndpoint;
        }
        public async Task<string> LoginAsync(LoginDTO dto)
        {
            var user = await _userRepository.GetUserByEmailAsync(dto.Email);

            if (user == null)
                throw new Exception("Credenciais inválidas");

            if (!user.IsActive)
                throw new Exception("Usuário inativo");

            var isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

            if (!isPasswordValid)
                return("Credenciais inválidas");

            var token = _jwtService.GenerateToken(user);

            return token;
        }
        public async Task<string> RegisterAsync(RegisterDTO dto)
        {
            var exists = await _userRepository.EmailExistsAsync(dto.Email);
            if (exists)
                throw new Exception("Email já está em uso");

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _userRepository.AddUserAsync(user);
            await _publishEndpoint.Publish(new UserCreatedEvent(
                user.Id,
                dto.FullName,
                dto.Email,
                user?.Phone),
            publishContext => publishContext.SetRoutingKey("auth.user.created")
            );

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("🔥 PUBLISH USER.CREATED — NOVO CÓDIGO 🔥");
            Console.ResetColor();


            return "Usuário criado com sucesso";
        }
    }
}