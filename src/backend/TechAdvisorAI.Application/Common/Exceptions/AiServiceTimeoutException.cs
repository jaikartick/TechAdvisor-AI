namespace TechAdvisorAI.Application.Common.Exceptions;

public sealed class AiServiceTimeoutException(
    string message,
    Exception? innerException = null)
    : Exception(message, innerException);