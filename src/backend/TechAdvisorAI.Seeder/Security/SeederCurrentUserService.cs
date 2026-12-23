using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Seeder.Security;

// The uploaded create/seed handlers do not require a current user.
// Do not manufacture a customer or admin session for this console process.
internal sealed class SeederCurrentUserService : ICurrentUserService
{
    public SeederCurrentUserService() { }

    public Guid? CustomerId => null;
    public bool IsAuthenticated => false;
    public bool IsAdmin => false;
}
