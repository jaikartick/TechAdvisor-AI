using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using TechAdvisorAI.Application.Cart.DTOs;
using TechAdvisorAI.Application.Customers.DTOs;
using TechAdvisorAI.Application.Inventory.DTOs;
using TechAdvisorAI.Application.Orders.DTOs;
using TechAdvisorAI.Domain.Inventory.Entities;
using TechAdvisorAI.Domain.Orders.Entities;
using TechAdvisorAI.IntegrationTests.Fixtures;

namespace TechAdvisorAI.IntegrationTests.Api.Commerce;

[Collection(PostgreSqlCollection.Name)]
public sealed class CommerceApiTests(PostgreSqlFixture fixture) : IAsyncLifetime
{
    private TechAdvisorWebApplicationFactory _factory = null!;
    public async Task InitializeAsync()
    {
        await fixture.ResetDatabaseAsync();
        _factory = new TechAdvisorWebApplicationFactory(fixture);
    }
    public async Task DisposeAsync() => await _factory.DisposeAsync();

    [Fact]
    public async Task GetCustomerQuery_WithoutActor_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/customers/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/cart")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/orders")).StatusCode);
    }

    [Fact]
    public async Task ReceiveStockCommand_WithoutAdmin_ReturnsForbidden()
    {
        var product = await CatalogueSeed.SeedProductAsync(fixture);
        using var shopper = Client(Guid.NewGuid());
        var response = await shopper.PostAsJsonAsync($"/api/inventory/{product}/receive", new { quantity = 2 });
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpsertCustomerCommand_AndGetCustomerQuery_ReturnOwnProfile()
    {
        var actor = Guid.NewGuid();
        using var shopper = Client(actor);
        await CreateCustomerAsync(shopper);
        var profile = await ReadAsync<CustomerDto>(await shopper.GetAsync("/api/customers/me"));
        Assert.Equal(actor, profile.Id);
        Assert.Equal("Test shopper", profile.DisplayName);
        using var other = Client(Guid.NewGuid());
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync("/api/customers/me")).StatusCode);
    }

    [Fact]
    public async Task SetCartItemCommand_StaleRevision_ReturnsConflict()
    {
        var product = await CatalogueSeed.SeedProductAsync(fixture);
        using var shopper = Client(Guid.NewGuid());
        await CreateCustomerAsync(shopper);
        var cart = await SetCartAsync(shopper, product);
        var updated = await ReadAsync<CartDto>(await shopper.PutAsJsonAsync($"/api/cart/items/{product}",
            new { quantity = 2, expectedRevision = cart.Revision }));
        Assert.NotEqual(cart.Revision, updated.Revision);
        var stale = await shopper.PutAsJsonAsync($"/api/cart/items/{product}", new { quantity = 3, expectedRevision = cart.Revision });
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
    }

    [Fact]
    public async Task CheckoutCommand_ValidQuote_ReplayDoesNotDuplicateAndOtherOwnerCannotRead()
    {
        var product = await CatalogueSeed.SeedProductAsync(fixture);
        await ReceiveAsync(product, 2);
        var firstCustomerId = Guid.NewGuid();
        var secondCustomerId = Guid.NewGuid();

        using var shopper = Client(firstCustomerId);
        using var other = Client(secondCustomerId);
        await CreateCustomerAsync(shopper);
        await CreateCustomerAsync(other);
        await SetCartAsync(shopper, product);
        var quote = await QuoteAsync(shopper);
        var order = await ReadAsync<OrderDto>(await CheckoutAsync(shopper, quote, "same-key"));
        var replay = await ReadAsync<OrderDto>(await CheckoutAsync(shopper, quote, "same-key"));
        Assert.Equal(order.Id, replay.Id);
        Assert.Equal(100m, order.Total);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/orders/{order.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.PostAsync($"/api/orders/{order.Id}/cancel", null)).StatusCode);
        var otherCart = await other.GetAsync("/api/cart");
        Assert.Equal(HttpStatusCode.NoContent, otherCart.StatusCode);
        var tampered = quote with { Revision = Guid.NewGuid() };
        Assert.Equal(HttpStatusCode.Conflict, (await CheckoutAsync(shopper, tampered, "same-key")).StatusCode);
        await using var db = fixture.CreateDbContext();
        Assert.Equal(1, await db.Set<Order>().CountAsync(x => x.CustomerId == firstCustomerId || x.CustomerId == secondCustomerId));
        var stock = await db.Set<StockItem>().SingleAsync(x => x.ProductId == product);
        Assert.Equal(1, stock.AvailableQuantity);
        var reservation = await db.Set<StockReservation>().SingleAsync(x => x.ProductId == product);
        Assert.Equal(order.Id, reservation.OrderId);
        Assert.Equal(ReservationStatus.Consumed, reservation.Status);
        var cart = await ReadAsync<CartDto>(await shopper.GetAsync("/api/cart"));
        Assert.Empty(cart.Items);
    }

    [Fact]
    public async Task CheckoutCommand_PriceChangedAfterQuote_RejectsWithoutEffects()
    {
        var product = await CatalogueSeed.SeedProductAsync(fixture);
        await ReceiveAsync(product, 1);
        var customer = Guid.NewGuid();
        using var shopper = Client(customer);
        await CreateCustomerAsync(shopper);
        await SetCartAsync(shopper, product);
        var quote = await QuoteAsync(shopper);
        await CatalogueSeed.ChangePriceAsync(fixture, product, 200m);
        Assert.Equal(HttpStatusCode.Conflict, (await CheckoutAsync(shopper, quote, "stale")).StatusCode);
        var fresh = await QuoteAsync(shopper);
        Assert.Equal(200m, fresh.Total);
        await using var db = fixture.CreateDbContext();
        Assert.Equal(0, await db.Set<Order>().CountAsync(x => x.CustomerId == customer));
        Assert.Equal(0, await db.Set<StockReservation>().CountAsync(x => x.CustomerId == customer));
        Assert.Equal(1, (await db.Set<StockItem>().SingleAsync(x => x.ProductId == product)).AvailableQuantity);
    }

    [Fact]
    public async Task CheckoutCommand_TwoCustomersBuyLastUnit_OnlyOneOrderCommits()
    {
        var product = await CatalogueSeed.SeedProductAsync(fixture);
        await ReceiveAsync(product, 1);
        var firstCustomerId = Guid.NewGuid();
        var secondCustomerId = Guid.NewGuid();

        using var first = Client(firstCustomerId);
        using var second = Client(secondCustomerId);
        await CreateCustomerAsync(first);
        await CreateCustomerAsync(second);
        await SetCartAsync(first, product);
        await SetCartAsync(second, product);
        var firstQuote = await QuoteAsync(first);
        var secondQuote = await QuoteAsync(second);
        var results = await Task.WhenAll(CheckoutAsync(first, firstQuote, "key"), CheckoutAsync(second, secondQuote, "key"));
        Assert.Single(results, x => x.StatusCode == HttpStatusCode.OK);
        Assert.Single(results, x => x.StatusCode == HttpStatusCode.Conflict);
        await using var db = fixture.CreateDbContext();
        Assert.Equal(1, await db.Set<Order>().CountAsync(x => x.CustomerId == firstCustomerId || x.CustomerId == secondCustomerId));
        var stock = await db.Set<StockItem>().SingleAsync(x => x.ProductId == product);
        Assert.Equal(0, stock.AvailableQuantity);
        Assert.Equal(1, await db.Set<StockReservation>().CountAsync(x => x.ProductId == product));
        var losingClient = results[0].IsSuccessStatusCode ? second : first;
        Assert.Single((await ReadAsync<CartDto>(await losingClient.GetAsync("/api/cart"))).Items);
    }

    [Fact]
    public async Task CheckoutCommand_ConcurrentSameKey_CreatesOnlyOneOrderAndCanReplay()
    {
        var product = await CatalogueSeed.SeedProductAsync(fixture);
        await ReceiveAsync(product, 2);
        var customer = Guid.NewGuid();
        using var shopper = Client(customer);
        await CreateCustomerAsync(shopper);
        await SetCartAsync(shopper, product);
        var quote = await QuoteAsync(shopper);
        var results = await Task.WhenAll(CheckoutAsync(shopper, quote, "same"), CheckoutAsync(shopper, quote, "same"));
        Assert.Contains(results, x => x.IsSuccessStatusCode);
        Assert.All(results, x => Assert.True(x.StatusCode is HttpStatusCode.OK or HttpStatusCode.Conflict));
        var replay = await ReadAsync<OrderDto>(await CheckoutAsync(shopper, quote, "same"));
        foreach (var result in results.Where(x => x.IsSuccessStatusCode))
            Assert.Equal(replay.Id, (await ReadAsync<OrderDto>(result)).Id);
        await using var db = fixture.CreateDbContext();
        Assert.Equal(1, await db.Set<Order>().CountAsync(x => x.CustomerId == customer));
        Assert.Equal(1, (await db.Set<StockItem>().SingleAsync(x => x.ProductId == product)).AvailableQuantity);
    }

    [Fact]
    public async Task CancelOrderCommand_RepeatedCancellation_RestoresStockOnlyOnce()
    {
        var product = await CatalogueSeed.SeedProductAsync(fixture);
        await ReceiveAsync(product, 1);
        using var shopper = Client(Guid.NewGuid());
        await CreateCustomerAsync(shopper);
        await SetCartAsync(shopper, product);
        var order = await ReadAsync<OrderDto>(await CheckoutAsync(shopper, await QuoteAsync(shopper), "cancel"));
        var first = await ReadAsync<OrderDto>(await shopper.PostAsync($"/api/orders/{order.Id}/cancel", null));
        var replay = await ReadAsync<OrderDto>(await shopper.PostAsync($"/api/orders/{order.Id}/cancel", null));
        Assert.Equal("Cancelled", first.Status);
        Assert.Equal(first.Id, replay.Id);
        await using var db = fixture.CreateDbContext();
        Assert.Equal(1, (await db.Set<StockItem>().SingleAsync(x => x.ProductId == product)).AvailableQuantity);
        Assert.Equal(ReservationStatus.Returned, (await db.Set<StockReservation>().SingleAsync(x => x.ProductId == product)).Status);
    }

    private HttpClient Client(Guid? actor = null, bool admin = false)
    {
        var client = _factory.CreateClient();
        if (actor is Guid id) client.DefaultRequestHeaders.Add("X-TechAdvisor-Customer", id.ToString());
        if (admin) client.DefaultRequestHeaders.Add("X-TechAdvisor-Admin", "true");
        return client;
    }
    private static async Task CreateCustomerAsync(HttpClient client) =>
        (await client.PutAsJsonAsync("/api/customers/me", new { displayName = "Test shopper" })).EnsureSuccessStatusCode();
    private async Task ReceiveAsync(Guid product, int quantity)
    {
        using var admin = Client(admin: true);
        var stock = await ReadAsync<StockDto>(await admin.PostAsJsonAsync($"/api/inventory/{product}/receive", new { quantity }));
        Assert.Equal(quantity, stock.AvailableQuantity);
    }
    private static Task<CartDto> SetCartAsync(HttpClient client, Guid product) =>
        SetAsync(client, product);
    private static async Task<CartDto> SetAsync(HttpClient client, Guid product) =>
        await ReadAsync<CartDto>(await client.PutAsJsonAsync($"/api/cart/items/{product}", new { quantity = 1, expectedRevision = (Guid?)null }));
    private static async Task<CheckoutQuoteDto> QuoteAsync(HttpClient client) =>
        await ReadAsync<CheckoutQuoteDto>(await client.GetAsync("/api/orders/quote"));
    private static async Task<HttpResponseMessage> CheckoutAsync(HttpClient client, CheckoutQuoteDto quote, string key)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/orders/checkout");
        request.Headers.Add("Idempotency-Key", key);
        request.Content = JsonContent.Create(new { quote.CartId, quote.Revision, quote.Fingerprint, confirmed = true });
        return await client.SendAsync(request);
    }
    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }
}
