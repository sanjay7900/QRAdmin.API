namespace QRAdmin.API.Extensions
{
    public static class RegisteredServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddApplicationRepository();


            return services;
        }
    }
}
