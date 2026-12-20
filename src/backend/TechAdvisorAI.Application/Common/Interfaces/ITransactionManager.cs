namespace TechAdvisorAI.Application.Common.Interfaces
{
    public interface ITransactionManager
    {
        Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken ct);
    }
}
