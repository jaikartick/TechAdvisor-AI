using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TechAdvisorAI.Application.Assistant.Services;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Infrastructure.AI.Configuration;
using TechAdvisorAI.Infrastructure.AI.Models;

namespace TechAdvisorAI.Infrastructure.AI.Services;

public sealed class OllamaAiAssistantService(
    HttpClient httpClient, IOptions<OllamaOptions> options, 
    ILogger<OllamaAiAssistantService> logger) : IAiAssistantService
{
    private readonly OllamaOptions _options = options.Value;
    public async Task<string> AskAsync(string question, CancellationToken cancellationToken = default)
    {
        var request = new OllamaChatRequest(
            Model: _options.Model,
            Messages:
            [
                new OllamaChatMessage("user", question)
            ],
            Stream: false,
            Think: _options.Think,
            Options: new OllamaGenerationOptions(
                _options.Temperature, _options.ContextWindow, _options.MaxOutputTokens
            )
        );

        try
        {
            using var response = await httpClient.PostAsJsonAsync("api/chat", request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Ollama returned HTTP status {StatusCode}", (int)response.StatusCode);

                if (response.StatusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable)
                {
                    throw new AiServiceUnavailableException("The AI assistant is temporary unavailable.");
                }

                throw new AiServiceResponseException("The AI provider returned an unsuccessful response.");
            }

            var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(cancellationToken);
            if (result is null || !result.Done || result.DoneReason != "stop" ||
                string.IsNullOrWhiteSpace(result.Message?.Content))
            {
                logger.LogWarning(
                    "Ollama returned an incomplete or invalid response. " +
                    "DoneReason: {DoneReason}",
                    result?.DoneReason);

                throw new AiServiceResponseException(
                    "The AI provider returned an incomplete or invalid answer.");
            }
            
            logger.LogInformation(
                "AI inference completed. Model: {Model}, " +
                "PromptTokens: {PromptTokens}, " +
                "GeneratedTokens: {GeneratedTokens}, " +
                "DurationMs: {DurationMs}",
                _options.Model,
                result.PromptTokenCount,
                result.GeneratedTokenCount,
                result.TotalDuration / 1_000_000.0);

            return result.Message.Content;
        }
        catch (OperationCanceledException exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(
                "Ollama inference timed out.");

            throw new AiServiceTimeoutException(
                "The AI assistant took too long to respond.",
                exception);
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(
                exception,
                "Unable to communicate with Ollama.");

            throw new AiServiceUnavailableException(
                "The AI assistant is temporarily unavailable.",
                exception);
        }
        catch (JsonException exception)
        {
            logger.LogWarning(
                "Ollama returned invalid JSON.");

            throw new AiServiceResponseException(
                "The AI provider returned an invalid response.",
                exception);
        }
    }
}