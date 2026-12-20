namespace TechAdvisorAI.Api.Contracts.Cart;

public sealed record SetCartItemRequest(int Quantity, Guid? ExpectedRevision);
