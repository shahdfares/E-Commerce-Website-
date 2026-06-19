using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Talabat.APIs.Errors;
using Talabat.Application.Identity;
using Talabat.Application.Orders;
using Talabat.Application.Payment;
using Talabat.Application.Products;
using Talabat.Core.DTOs.Helper;
using Talabat.Core.Entity.Identity;
using Talabat.Core.RepositoryContract;
using Talabat.Core.ServicesContract;
using Talabat.Core.ServicesContract.Identity;
using Talabat.Core.ServicesContract.Payment;
using Talabat.Infrastructure;
using Talabat.Infrastructure.Data;
using Talabat.Infrastructure.Data.Identity.Contexts;
using Talabat.Infrastructure.Data.Repository;

namespace Talabat.APIs.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddBuiltInServices();  
            services.AddSwagerServices();
            services.AddDbContextServices(configuration);
            services.AddHandlingValidationErrorServices();
            services.AddUserDefinedService();
            services.AddAutoMapperServices();
            services.AddRedisServices(configuration);

            return services;
        }

        private static IServiceCollection AddBuiltInServices(this IServiceCollection services)
        {
            // Add services to the container.

            services.AddControllers();

            return services;
        }
        private static IServiceCollection AddSwagerServices(this IServiceCollection services)
        {
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }
        private static IServiceCollection AddDbContextServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<StoreDbContext>(options =>

            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))

           );

            services.AddDbContext<StoreIdentityDbContext>(options =>

           options.UseSqlServer(configuration.GetConnectionString("IdentityConnection"))
           );

            return services;
        }
        private static IServiceCollection AddHandlingValidationErrorServices(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState
                                                 .Where(P => P.Value.Errors.Count() > 0)
                                                 .SelectMany(P => P.Value.Errors)
                                                 .Select(P => P.ErrorMessage)
                                                 .ToList();

                    var ValidationErrorResponse = new ApiValidationErrorResponse()
                    {
                        Errors = errors
                    };

                    return new BadRequestObjectResult(ValidationErrorResponse);
                };
            });


            return services;
        }
        private static IServiceCollection AddUserDefinedService(this IServiceCollection services)
        {
            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
            services.AddScoped(typeof(IProductService), typeof(ProductServer));
            services.AddScoped(typeof(IBasketRepository),typeof(BasketRepository));
            services.AddScoped(typeof(IOrderService), typeof(OrderService));
            services.AddScoped(typeof(IUserService), typeof(UserService));
            services.AddScoped(typeof(IPaymentService), typeof(PaymentService));
            

            return services;
        }
        private static IServiceCollection AddAutoMapperServices(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(MappingProfile));

            return services;
        }
        private static IServiceCollection AddRedisServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IConnectionMultiplexer>((serverProvider) =>
            {
                // Add Connection String
                var connection = configuration.GetConnectionString("Redis");

                return ConnectionMultiplexer.Connect(connection);
            });

            return services;
        }
      
    }
}
