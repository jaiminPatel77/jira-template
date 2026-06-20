using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using TaskFlow.Application.Exceptions;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Infrastructure.Services;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated == true;

    public Guid GetCurrentUserId()
    {
        var userIdValue = _httpContextAccessor.HttpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userIdValue is null || !Guid.TryParse(userIdValue, out var userId))
        {
            throw new UnauthorizedAppException("Invalid authentication token.");
        }

        return userId;
    }

    public UserRole GetCurrentUserRole()
    {
        var roleValue = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Role);

        if (roleValue is null || !Enum.TryParse<UserRole>(roleValue, out var role))
        {
            throw new UnauthorizedAppException("Invalid authentication token.");
        }

        return role;
    }
}
