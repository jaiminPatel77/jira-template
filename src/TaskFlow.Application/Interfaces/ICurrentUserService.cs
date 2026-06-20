using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Interfaces;

public interface ICurrentUserService
{
    bool IsAuthenticated { get; }

    Guid GetCurrentUserId();

    UserRole GetCurrentUserRole();
}
