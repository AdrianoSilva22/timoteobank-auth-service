using MassTransit;

namespace TimoteoBank.AuthService.API.Infra.Rabbitmq.Events
{
    [MessageUrn("user.created")]
    public record UserCreatedEvent(
        Guid AuthUserId,
        string FullName,
        string Email,
        string? Phone
    );
}
