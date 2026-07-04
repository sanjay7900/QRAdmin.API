using Microsoft.EntityFrameworkCore;
using QR.Core.Constents.AppSetting;
using QR.Data.Contexts;
using QR.Data.DbContexts;

namespace QRAdmin.API.Configurations
{
    public static class SqlServerConfiguration
    {
        public static IServiceCollection AddSqlServerConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString(AppSettingConstent.ConnectionString);
            services.AddDbContext<QRDbContext>(options =>
                options.UseSqlServer(connectionString));

            return services;
        }
    }
}
