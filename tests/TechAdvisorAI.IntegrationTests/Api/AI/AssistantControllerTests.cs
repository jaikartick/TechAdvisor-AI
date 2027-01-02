
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TechAdvisorAI.Application.Assistant.Services;
using TechAdvisorAI.Application.Assistant.Queries.AskAssistant;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.IntegrationTests.Fixtures;

namespace TechAdvisorAI.IntegrationTests.Api.Assistant;

[Collection(PostgreSqlCollection.Name)]
public sealed class AssistantControllerTests(
    PostgreSqlFixture fixture)
{
    private sealed class StubAiAssistantService(
        Func<string, CancellationToken, Task<string>> handler)
        : IAiAssistantService
    {
        public int InvocationCount { get; private set; }

        public Task<string> AskAsync(
            string question,
            CancellationToken cancellationToken = default)
        {
            InvocationCount++;

            return handler(question, cancellationToken);
        }
    }

    private static WebApplicationFactory<Program> CreateFactory(
        TechAdvisorWebApplicationFactory factory,
        IAiAssistantService service)
    {
        return factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IAiAssistantService>();

                services.AddSingleton<IAiAssistantService>(
                    service);
            });
        });
    }

    private static HttpClient CreateClient(
        WebApplicationFactory<Program> factory)
    {
        return factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
    }

    [Fact]
    public async Task Ask_ValidQuestion_ReturnsOk()
    {
        var service = new StubAiAssistantService(
            (_, _) => Task.FromResult("NVMe uses PCIe."));

        await using var rootFactory =
            new TechAdvisorWebApplicationFactory(fixture);

        await using var factory =
            CreateFactory(rootFactory, service);

        using var client = CreateClient(factory);

        using var response = await client.PostAsJsonAsync(
            "/api/assistant/ask",
            new { Question = "Explain NVMe." });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<AskAssistantResponse>();

        Assert.NotNull(result);
        Assert.Equal("NVMe uses PCIe.", result.Answer);
        Assert.Equal(1, service.InvocationCount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Ask_InvalidQuestion_ReturnsBadRequest(
        string question)
    {
        var service = new StubAiAssistantService(
            (_, _) => Task.FromResult("Unexpected answer"));

        await using var rootFactory =
            new TechAdvisorWebApplicationFactory(fixture);

        await using var factory =
            CreateFactory(rootFactory, service);

        using var client = CreateClient(factory);

        using var response = await client.PostAsJsonAsync(
            "/api/assistant/ask",
            new { Question = question });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        Assert.Equal(0, service.InvocationCount);
    }

    [Fact]
    public async Task Ask_QuestionTooLong_ReturnsBadRequest()
    {
        var service = new StubAiAssistantService(
            (_, _) => Task.FromResult("Unexpected answer"));

        await using var rootFactory =
            new TechAdvisorWebApplicationFactory(fixture);

        await using var factory =
            CreateFactory(rootFactory, service);

        using var client = CreateClient(factory);

        using var response = await client.PostAsJsonAsync(
            "/api/assistant/ask",
            new { Question = new string('a', 2001) });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        Assert.Equal(0, service.InvocationCount);
    }

    [Theory]
    [InlineData(502)]
    [InlineData(503)]
    [InlineData(504)]
    public async Task Ask_ProviderFailure_ReturnsProblemDetails(
        int expectedStatus)
    {
        Exception exception = expectedStatus switch
        {
            502 => new AiServiceResponseException(
                "Invalid AI response."),

            503 => new AiServiceUnavailableException(
                "AI service unavailable."),

            504 => new AiServiceTimeoutException(
                "AI service timed out."),

            _ => throw new ArgumentOutOfRangeException(
                nameof(expectedStatus))
        };

        var service = new StubAiAssistantService(
            (_, _) => Task.FromException<string>(exception));

        await using var rootFactory =
            new TechAdvisorWebApplicationFactory(fixture);

        await using var factory =
            CreateFactory(rootFactory, service);

        using var client = CreateClient(factory);

        using var response = await client.PostAsJsonAsync(
            "/api/assistant/ask",
            new { Question = "Explain NVMe." });

        Assert.Equal(
            (HttpStatusCode)expectedStatus,
            response.StatusCode);

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content
            .ReadFromJsonAsync<ProblemDetails>();

        Assert.NotNull(problem);
        Assert.Equal(expectedStatus, problem.Status);
        Assert.Equal(1, service.InvocationCount);
    }
}
