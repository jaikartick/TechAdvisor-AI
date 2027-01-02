using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TechAdvisorAI.Application.Assistant.Services;
using TechAdvisorAI.Application.Cart.Interfaces;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.Interfaces;
using TechAdvisorAI.Application.Inventory.Interfaces;
using TechAdvisorAI.Application.Orders.Interfaces;
using TechAdvisorAI.Infrastructure.AI.Configuration;
using TechAdvisorAI.Infrastructure.AI.Services;
using TechAdvisorAI.Infrastructure.Cart;
using TechAdvisorAI.Infrastructure.Catalogue.ReadServices;
using TechAdvisorAI.Infrastructure.Catalogue.Repositories;
using TechAdvisorAI.Infrastructure.Customers;
using TechAdvisorAI.Infrastructure.Inventory;
using TechAdvisorAI.Infrastructure.Orders;
using TechAdvisorAI.Infrastructure.Persistence;

namespace TechAdvisorAI.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            AddPersistence(services, configuration);
            AddCatalogueServices(services);
            AddCustomerServices(services);
            AddCartServices(services);
            AddInventoryServices(services);
            AddOrderServices(services);
            AddAiServices(services, configuration);

            return services;
        }

        private static void AddPersistence(IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<TechAdvisorDbContext>((serviceProvider, options) =>
            {
                var config = serviceProvider
                    .GetRequiredService<IConfiguration>();

                var connectionString = config.GetConnectionString("TechAdvisorDb");

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException(
                        "Connection string 'TechAdvisorDb' is not configured.");
                }

                options.UseNpgsql(connectionString);
            });

            services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<TechAdvisorDbContext>());
        }

        private static void AddCatalogueServices(IServiceCollection services)
        {
            // Repositories

            services.AddScoped<ICategoryRepository, CategoryRepository>();

            services.AddScoped<IProductRepository, ProductRepository>();

            // Read Services

            services.AddScoped<ICategoryReadService, CategoryReadService>();

            services.AddScoped<IProductReadService, ProductReadService>();

            services.AddScoped<ICommerceCatalogueReadService, CommerceCatalogueReadService>();
        }

        private static void AddCustomerServices(IServiceCollection services)
        {
            // Repositories

            services.AddScoped<ICustomerRepository, CustomerRepository>();
        }

        private static void AddCartServices(IServiceCollection services)
        {
            // Repositories

            services.AddScoped<ICartRepository, CartRepository>();
        }

        private static void AddInventoryServices(IServiceCollection services)
        {
            // Repositories

            services.AddScoped<IInventoryRepository, InventoryRepository>();
        }

        private static void AddOrderServices(IServiceCollection services)
        {
            // Repositories

            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<ITransactionManager, TransactionManager>();
        }

        private static void AddAiServices(IServiceCollection services, IConfiguration configuration)
        {
            var enabled = configuration.GetValue<bool>("Ai:Enabled");
            if (!enabled)
            {
                services.AddScoped<IAiAssistantService, DisabledAiAssistantService>();
                return;
            }

            services.AddOptions<OllamaOptions>()
                .Bind(configuration.GetSection(OllamaOptions.SectionName))
                .ValidateDataAnnotations()
                .Validate(
                    options => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var uri) &&
                               (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps),
                    "Ollama BaseUrl must be a valid HTTP or HTTPS URL.")
                .Validate(options => options.MaxOutputTokens < options.ContextWindow,
                    "MaxOutputTokens must be less than ContextWindow.")
                .ValidateOnStart();

            services.AddHttpClient<IAiAssistantService, OllamaAiAssistantService>((serviceProvider, client) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<OllamaOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            });
        }
    }
}
