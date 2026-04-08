using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Infrastructure.Authentication;

public class TenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int CompanyId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User?.FindFirstValue("CompanyId");
            return claim != null ? int.Parse(claim) : 0;
        }
    }

    public int UserId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim) : 0;
        }
    }

    public string Role
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        }
    }
}
