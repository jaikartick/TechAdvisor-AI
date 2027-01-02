namespace TechAdvisorAI.UnitTests.Infrastructure.AI;

internal sealed class FakeHttpMessageHandler(
    Func<HttpRequestMessage,
        CancellationToken,
        Task<HttpResponseMessage>> handler)
    : HttpMessageHandler
{
    public int InvocationCount { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        InvocationCount++;

        return handler(request, cancellationToken);
    }
}