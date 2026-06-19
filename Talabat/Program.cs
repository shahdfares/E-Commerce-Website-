using Talabat.APIs.Extensions;

namespace Talabat
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var webApplicationBuilder = WebApplication.CreateBuilder(args);

            #region Configuration Service

            webApplicationBuilder.Services.AddApplicationService(webApplicationBuilder.Configuration);

            webApplicationBuilder.Services.AddIdentityServices(webApplicationBuilder.Configuration);

            #endregion

            var app = webApplicationBuilder.Build();

            
            #region Kestrel Configuration

             await app.MiddlewareConfigurationAsync();

            #endregion

            app.Run();
        }
    }
}
