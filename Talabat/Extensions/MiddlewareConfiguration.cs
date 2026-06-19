using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Talabat.APIs.Middleware;
using Talabat.Core.Entity.Identity;
using Talabat.Infrastructure.Data;
using Talabat.Infrastructure.Data.Identity.Contexts;
using Talabat.Infrastructure.Data.Identity.DataSeeds;

namespace Talabat.APIs.Extensions
{
    public static  class MiddlewareConfiguration
    {
        public static async  Task<WebApplication>  MiddlewareConfigurationAsync(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();
            var service = scope.ServiceProvider;
            var _dbcontext = service.GetRequiredService<StoreDbContext>();   //Ask CLR For Creating Object From StoreDbContext Explicitly

            var _identityStore = service.GetRequiredService<StoreIdentityDbContext>();    //Ask CLR For Creating Object From StoreIdentityDbContext Explicitly
            var userManager = service.GetRequiredService<UserManager<AppUser>>();  //Ask CLR for creating object from StoreIdentityDbContext Explicitly

            var loggerFactory = service.GetRequiredService<ILoggerFactory>();

            try
            {
                await _dbcontext.Database.MigrateAsync();           //Update DB
                await _identityStore.Database.MigrateAsync();

                await StoreContextSeed.SeedAsync(_dbcontext);      // Data Seeds
                await StoreIdentityContextSeeds.SeedAppUserAsync(userManager);
            }
            catch (Exception ex)
            {

                // 1. Get Logher

                var logger = loggerFactory.CreateLogger<Program>();

                //Set Friendly Message
                logger.LogError(ex, "an error has been occured apply the migartion");
            }

            app.UseMiddleware<ExeptionMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
           
            app.UseStatusCodePagesWithReExecute("/Error/{0}");

            app.UseHttpsRedirection();

            app.UseStaticFiles();
          
            app.UseAuthentication();
            app.UseAuthorization();
           


            app.MapControllers();

            return app;
        }
    }
}
