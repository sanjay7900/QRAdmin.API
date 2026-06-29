using Microsoft.EntityFrameworkCore;
using QRAdmin.Core.Constents.AppSetting;
using QRAdmin.Data.Contexts;
using QRAdmin.Data.DbContexts;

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
