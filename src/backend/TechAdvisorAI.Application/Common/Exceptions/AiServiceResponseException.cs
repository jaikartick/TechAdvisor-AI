namespace TechAdvisorAI.Application.Common.Exceptions;

public sealed class AiServiceResponseException(
    string message,
    Exception? innerException = null)
    : Exception(message, innerException);