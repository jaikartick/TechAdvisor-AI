namespace TechAdvisorAI.Api.Contracts.Ordering;


public sealed record CheckoutRequest(Guid CartId, Guid Revision, string Fingerprint, bool Confirmed);
