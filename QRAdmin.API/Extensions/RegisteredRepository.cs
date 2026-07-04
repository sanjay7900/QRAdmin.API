using QR.Data.Repository;
using QR.Data.Repository.Example;

namespace QRAdmin.API.Extensions
{
    public static class RegisteredRepository
    {
        public static IServiceCollection AddApplicationRepository(this IServiceCollection repository)
        {
            repository.AddScoped<IExample, Example>();
            repository.AddScoped<test>();
            return repository;
        }

    }
}
