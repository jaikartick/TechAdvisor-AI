using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TechAdvisorAI.Application.Assistant.Queries.AskAssistant;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TechAdvisorAI.Application.Cart.Commands;
using TechAdvisorAI.Application.Cart.DTOs;
using TechAdvisorAI.Application.Cart.Interfaces;
using TechAdvisorAI.Application.Cart.Queries;
using TechAdvisorAI.Application.Cart.Services;
using TechAdvisorAI.Application.Catalogue.Categories.Commands.CreateCategory;
using TechAdvisorAI.Application.Catalogue.Categories.Commands.UpdateCategory;
using TechAdvisorAI.Application.Catalogue.Categories.DTOs;
using TechAdvisorAI.Application.Catalogue.Categories.Queries.GetCategories;
using TechAdvisorAI.Application.Catalogue.Categories.Queries.GetCategoryById;
using TechAdvisorAI.Application.Catalogue.Products.Commands.ActivateProduct;
using TechAdvisorAI.Application.Catalogue.Products.Commands.AddProductSpecification;
using TechAdvisorAI.Application.Catalogue.Products.Commands.ChangeProductPrice;
using TechAdvisorAI.Application.Catalogue.Products.Commands.CreateProduct;
using TechAdvisorAI.Application.Catalogue.Products.Commands.DeactivateProduct;
using TechAdvisorAI.Application.Catalogue.Products.Commands.RemoveProductSpecification;
using TechAdvisorAI.Application.Catalogue.Products.Commands.UpdateProduct;
using TechAdvisorAI.Application.Catalogue.Products.Commands.UpdateProductSpecification;
using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Catalogue.Products.Queries.GetProductById;
using TechAdvisorAI.Application.Catalogue.Products.Queries.SearchProducts;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Common.Models;
using TechAdvisorAI.Application.Common.Validation;
using TechAdvisorAI.Application.Customers.Commands;
using TechAdvisorAI.Application.Customers.DTOs;
using TechAdvisorAI.Application.Customers.Interfaces;
using TechAdvisorAI.Application.Customers.Queries;
using TechAdvisorAI.Application.Customers.Services;
using TechAdvisorAI.Application.Inventory.Commands;
using TechAdvisorAI.Application.Inventory.DTOs;
using TechAdvisorAI.Application.Inventory.Interfaces;
using TechAdvisorAI.Application.Inventory.Queries;
using TechAdvisorAI.Application.Inventory.Services;
using TechAdvisorAI.Application.Orders.Commands;
using TechAdvisorAI.Application.Orders.DTOs;
using TechAdvisorAI.Application.Orders.Queries;

namespace TechAdvisorAI.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.TryAddSingleton<TimeProvider>(TimeProvider.System);

            AddCategoryHandlers(services);
            AddProductHandlers(services);
            AddCartHandlers(services);
            AddCustomerHandlers(services);
            AddInventoryHandlers(services);
            AddOrderHandlers(services);
            AddAssistantHandlers(services);
            
            return services;
        }

        private static void AddCategoryHandlers(IServiceCollection services)
        {
            services.AddScoped<ICommandHandler<CreateCategoryCommand, Guid>, CreateCategoryCommandHandler>();
            services.AddScoped<ICommandHandler<UpdateCategoryCommand, Guid>, UpdateCategoryCommandHandler>();
            services.AddScoped<IQueryHandler<GetCategoryByIdQuery, CategoryDto>, GetCategoryByIdQueryHandler>();
            services.AddScoped<IQueryHandler<GetCategoriesQuery, PagedResult<CategoryDto>>, GetCategoriesQueryHandler>();
        }

        private static void AddProductHandlers(IServiceCollection services)
        {
            // Create Product

            services.AddScoped<ICommandHandler<CreateProductCommand, Guid>, CreateProductCommandHandler>();

            // Update Product

            services.AddScoped<ICommandHandler<UpdateProductCommand, Guid>, UpdateProductCommandHandler>();

            services.AddScoped<ICommandHandler<ChangeProductPriceCommand, Guid>, ChangeProductPriceCommandHandler>();

            services.AddScoped<ICommandHandler<ActivateProductCommand, Guid>, ActivateProductCommandHandler>();

            services.AddScoped<ICommandHandler<DeactivateProductCommand, Guid>, DeactivateProductCommandHandler>();

            // Manage Specifications

            services.AddScoped<ICommandHandler<AddProductSpecificationCommand, Guid>, AddProductSpecificationCommandHandler>();

            services.AddScoped<ICommandHandler<UpdateProductSpecificationCommand, Guid>, UpdateProductSpecificationCommandHandler>();

            services.AddScoped<ICommandHandler<RemoveProductSpecificationCommand, Guid>, RemoveProductSpecificationCommandHandler>();

            // Queries

            services.AddScoped<IQueryHandler<GetProductByIdQuery, ProductDto>, GetProductByIdQueryHandler>();

            services.AddScoped<IQueryHandler<SearchProductsQuery, PagedResult<ProductSummaryDto>>, SearchProductsQueryHandler>();
        }

        private static void AddCartHandlers(IServiceCollection services)
        {
            services.AddScoped<ICommandHandler<RemoveCartItemCommand, CartDto>, RemoveCartItemCommandHandler>();
            services.AddScoped<ICommandHandler<SetCartItemCommand, CartDto>, SetCartItemCommandHandler>();

            services.AddScoped<IQueryHandler<GetCartQuery, CartDto?>, GetCartQueryHandler>();
            services.AddScoped<ICartCheckoutService, CartCheckoutService>();
        }

        private static void AddCustomerHandlers(IServiceCollection services)
        {
            services.AddScoped<ICommandHandler<UpsertCustomerCommand, CustomerDto>, UpsertCustomerCommandHandler>();
            services.AddScoped<IQueryHandler<GetCustomerQuery, CustomerDto>, GetCustomerQueryHandler>();
            services.AddScoped<ICustomerLookupService, CustomerLookupService>();
        }

        private static void AddInventoryHandlers(IServiceCollection services)
        {
            services.AddScoped<ICommandHandler<ReceiveStockCommand, StockDto>, ReceiveStockCommandHandler>();
            services.AddScoped<IQueryHandler<GetStockQuery, StockDto>, GetStockQueryHandler>();
            services.AddScoped<IInventoryCheckoutService, InventoryCheckoutService>();
        }

        private static void AddOrderHandlers(IServiceCollection services)
        {
            services.AddScoped<ICommandHandler<CancelOrderCommand, OrderDto>, CancelOrderCommandHandler>();
            services.AddScoped<ICommandHandler<CheckoutCommand, OrderDto>, CheckoutCommandHandler>();

            services.AddScoped<IQueryHandler<GetCheckoutQuoteQuery, CheckoutQuoteDto>, GetCheckoutQuoteQueryHandler>();
            services.AddScoped<IQueryHandler<GetOrderQuery, OrderDto>, GetOrdersQueryHandler>();
            services.AddScoped<IQueryHandler<ListOrdersQuery, IReadOnlyList<OrderDto>>, ListOrdersQueryHandler>();

        }

        private static void AddAssistantHandlers(IServiceCollection services)
        {   
            services.AddScoped<IValidator<AskAssistantQuery>, AskAssistantQueryValidator>();
            services.AddValidatedQueryHandler<AskAssistantQuery, AskAssistantResponse, AskAssistantQueryHandler>();
        }
    }
}
