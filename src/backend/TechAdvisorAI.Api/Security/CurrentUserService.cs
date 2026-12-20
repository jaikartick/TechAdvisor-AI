using System.Security.Claims;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Api.Security;

public sealed class CurrentUserService(
    IHttpContextAccessor httpContextAccessor,
    IWebHostEnvironment environment,
    IConfiguration configuration) : ICurrentUserService
{
    private HttpContext? Context =>
        httpContextAccessor.HttpContext;

    public bool IsAuthenticated =>
        Context?.User.Identity?.IsAuthenticated == true;

    public Guid? CustomerId
    {
        get
        {
            if (Context is null)
                return null;

            if (IsAuthenticated)
            {
                var value = Context.User
                    .FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? Context.User.FindFirst("sub")?.Value;

                return ParseCustomerId(value);
            }

            if (!IsLocalIdentityEnabled)
                return null;

            return ParseCustomerId(
                Context.Request.Headers["X-TechAdvisor-Customer"]
                    .ToString());
        }
    }

    public bool IsAdmin
    {
        get
        {
            if (Context is null)
                return false;

            if (IsAuthenticated)
                return Context.User.IsInRole("Admin");

            if (!IsLocalIdentityEnabled)
                return false;

            return string.Equals(
                Context.Request.Headers["X-TechAdvisor-Admin"]
                    .ToString(),
                "true",
                StringComparison.OrdinalIgnoreCase);
        }
    }

    private bool IsLocalIdentityEnabled =>
        (environment.IsDevelopment() ||
         environment.IsEnvironment("Testing")) &&
        configuration.GetValue<bool>(
            "Authentication:EnableDevelopmentIdentityHeaders");

    private static Guid? ParseCustomerId(string? value)
    {
        return Guid.TryParse(value, out var customerId)
               && customerId != Guid.Empty
            ? customerId
            : null;
    }
}