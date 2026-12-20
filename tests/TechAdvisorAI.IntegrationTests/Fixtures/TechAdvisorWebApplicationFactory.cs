using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace TechAdvisorAI.IntegrationTests.Fixtures;

public sealed class TechAdvisorWebApplicationFactory(
    PostgreSqlFixture fixture)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:TechAdvisorDb"] =
                        fixture.ConnectionString,

                    ["Authentication:EnableDevelopmentIdentityHeaders"] =
                        "true"
                });
        });
    }
}