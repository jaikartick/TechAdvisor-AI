namespace TechAdvisorAI.Application.Common.Interfaces
{
    public interface ICurrentUserService
    {
        Guid? CustomerId { get; }

        bool IsAuthenticated { get; }

        bool IsAdmin { get; }
    }
}
