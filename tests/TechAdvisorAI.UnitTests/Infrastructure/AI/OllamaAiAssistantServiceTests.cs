
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Infrastructure.AI.Configuration;
using TechAdvisorAI.Infrastructure.AI.Services;

namespace TechAdvisorAI.UnitTests.Infrastructure.AI;

public sealed class OllamaAiAssistantServiceTests
{
    private static readonly OllamaOptions Settings = new()
    {
        BaseUrl = "http://localhost:11434",
        Model = "qwen3:4b",
        Temperature = 0.2,
        ContextWindow = 8192,
        MaxOutputTokens = 3072,
        TimeoutSeconds = 120,
        Think = true
    };

    private const string SuccessfulResponse = """
        {
          "model": "qwen3:4b",
          "message": {
            "role": "assistant",
            "content": "NVMe uses PCIe.",
            "thinking": "Internal model reasoning."
          },
          "done": true,
          "done_reason": "stop",
          "prompt_eval_count": 22,
          "eval_count": 2258,
          "total_duration": 57060907333
        }
        """;

    private static HttpClient CreateClient(
        FakeHttpMessageHandler handler)
    {
        return new HttpClient(handler)
        {
            BaseAddress = new Uri(Settings.BaseUrl + "/"),
            Timeout = TimeSpan.FromSeconds(
                Settings.TimeoutSeconds)
        };
    }

    private static OllamaAiAssistantService CreateService(
        HttpClient client)
    {
        return new OllamaAiAssistantService(
            client,
            Options.Create(Settings),
            NullLogger<OllamaAiAssistantService>.Instance);
    }

    private static HttpResponseMessage JsonResponse(
        string json,
        HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        return new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json")
        };
    }

    [Fact]
    public async Task AskAsync_ValidResponse_ReturnsAnswer()
    {
        var handler = new FakeHttpMessageHandler(
            (_, _) => Task.FromResult(
                JsonResponse(SuccessfulResponse)));

        using var client = CreateClient(handler);
        var service = CreateService(client);

        var answer = await service.AskAsync("Explain NVMe.");

        Assert.Equal("NVMe uses PCIe.", answer);
        Assert.Equal(1, handler.InvocationCount);
    }

    [Fact]
    public async Task AskAsync_ValidQuestion_SendsExpectedRequest()
    {
        var handler = new FakeHttpMessageHandler(
            async (request, cancellationToken) =>
            {
                Assert.Equal(HttpMethod.Post, request.Method);

                Assert.Equal(
                    "/api/chat",
                    request.RequestUri!.AbsolutePath);

                Assert.Equal(
                    "application/json",
                    request.Content!.Headers.ContentType!.MediaType);

                var body = await request.Content
                    .ReadAsStringAsync(cancellationToken);

                using var document = JsonDocument.Parse(body);

                var root = document.RootElement;

                Assert.Equal(
                    Settings.Model,
                    root.GetProperty("model").GetString());

                Assert.False(
                    root.GetProperty("stream").GetBoolean());

                Assert.True(
                    root.GetProperty("think").GetBoolean());

                var messages = root.GetProperty("messages");

                Assert.Equal(1, messages.GetArrayLength());

                Assert.Equal(
                    "user",
                    messages[0].GetProperty("role").GetString());

                Assert.Equal(
                    "Explain NVMe.",
                    messages[0].GetProperty("content").GetString());

                var options = root.GetProperty("options");

                Assert.Equal(
                    Settings.Temperature,
                    options.GetProperty("temperature").GetDouble());

                Assert.Equal(
                    Settings.ContextWindow,
                    options.GetProperty("num_ctx").GetInt32());

                Assert.Equal(
                    Settings.MaxOutputTokens,
                    options.GetProperty("num_predict").GetInt32());

                return JsonResponse(SuccessfulResponse);
            });

        using var client = CreateClient(handler);
        var service = CreateService(client);

        await service.AskAsync("Explain NVMe.");

        Assert.Equal(1, handler.InvocationCount);
    }

    [Fact]
    public async Task AskAsync_ThinkingPresent_ExcludesReasoning()
    {
        var handler = new FakeHttpMessageHandler(
            (_, _) => Task.FromResult(
                JsonResponse(SuccessfulResponse)));

        using var client = CreateClient(handler);
        var service = CreateService(client);

        var answer = await service.AskAsync("Explain NVMe.");

        Assert.DoesNotContain(
            "Internal model reasoning",
            answer);

        Assert.Equal("NVMe uses PCIe.", answer);
    }

    [Theory]
    [InlineData("""
        {
          "done": true,
          "done_reason": "length",
          "message": { "content": "Partial answer" }
        }
        """)]
    [InlineData("""
        {
          "done": false,
          "done_reason": "stop",
          "message": { "content": "Answer" }
        }
        """)]
    [InlineData("""
        {
          "done": true,
          "done_reason": "stop",
          "message": { "content": "" }
        }
        """)]
    [InlineData("""
        {
          "done": true,
          "done_reason": "stop",
          "message": { "content": "   " }
        }
        """)]
    [InlineData("""
        {
          "done": true,
          "done_reason": "stop"
        }
        """)]
    [InlineData("""
        {
          "done": true,
          "message": { "content": "Answer" }
        }
        """)]
    [InlineData("null")]
    [InlineData("not valid JSON")]
    public async Task AskAsync_InvalidResponse_ThrowsResponseException(
        string json)
    {
        var handler = new FakeHttpMessageHandler(
            (_, _) => Task.FromResult(JsonResponse(json)));

        using var client = CreateClient(handler);
        var service = CreateService(client);

        await Assert.ThrowsAsync<AiServiceResponseException>(
            () => service.AskAsync("Explain NVMe."));

        Assert.Equal(1, handler.InvocationCount);
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task AskAsync_ProviderUnavailable_ThrowsUnavailableException(
        HttpStatusCode statusCode)
    {
        var handler = new FakeHttpMessageHandler(
            (_, _) => Task.FromResult(
                JsonResponse("{}", statusCode)));

        using var client = CreateClient(handler);
        var service = CreateService(client);

        await Assert.ThrowsAsync<AiServiceUnavailableException>(
            () => service.AskAsync("Explain NVMe."));

        Assert.Equal(1, handler.InvocationCount);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task AskAsync_UnexpectedStatus_ThrowsResponseException(
        HttpStatusCode statusCode)
    {
        var handler = new FakeHttpMessageHandler(
            (_, _) => Task.FromResult(
                JsonResponse("{}", statusCode)));

        using var client = CreateClient(handler);
        var service = CreateService(client);

        await Assert.ThrowsAsync<AiServiceResponseException>(
            () => service.AskAsync("Explain NVMe."));
    }

    [Fact]
    public async Task AskAsync_ConnectionFailure_ThrowsUnavailableException()
    {
        var handler = new FakeHttpMessageHandler(
            (_, _) => Task.FromException<HttpResponseMessage>(
                new HttpRequestException("Connection refused")));

        using var client = CreateClient(handler);
        var service = CreateService(client);

        await Assert.ThrowsAsync<AiServiceUnavailableException>(
            () => service.AskAsync("Explain NVMe."));
    }

    [Fact]
    public async Task AskAsync_HttpTimeout_ThrowsTimeoutException()
    {
        var handler = new FakeHttpMessageHandler(
            async (_, cancellationToken) =>
            {
                await Task.Delay(
                    Timeout.InfiniteTimeSpan,
                    cancellationToken);

                return JsonResponse(SuccessfulResponse);
            });

        using var client = CreateClient(handler);

        client.Timeout = TimeSpan.FromMilliseconds(100);

        var service = CreateService(client);

        await Assert.ThrowsAsync<AiServiceTimeoutException>(
            () => service.AskAsync("Explain NVMe."));
    }

    [Fact]
    public async Task AskAsync_CallerCancels_PropagatesCancellation()
    {
        var started = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        var handler = new FakeHttpMessageHandler(
            async (_, cancellationToken) =>
            {
                started.TrySetResult(true);

                await Task.Delay(
                    Timeout.InfiniteTimeSpan,
                    cancellationToken);

                return JsonResponse(SuccessfulResponse);
            });

        using var client = CreateClient(handler);
        using var cancellation = new CancellationTokenSource();

        var service = CreateService(client);

        var task = service.AskAsync(
            "Explain NVMe.",
            cancellation.Token);

        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));

        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => task);
    }
}
