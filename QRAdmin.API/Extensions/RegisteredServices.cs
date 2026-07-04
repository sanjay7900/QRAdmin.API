using QR.Business.TestService;
using QR.Data.DbContexts;

namespace QRAdmin.API.Extensions
{
    public static class RegisteredServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<DapperContext>();
            services.AddApplicationRepository();
            services.AddScoped<ITestService, TestService>();



            return services;
        }
    }
}
