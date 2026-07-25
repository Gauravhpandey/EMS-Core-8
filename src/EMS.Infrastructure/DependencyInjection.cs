using EMS.Application.Common.Interfaces;
using EMS.Application.Departments.Interfaces;
using EMS.Infrastructure.Data.Dapper;
using EMS.Infrastructure.Persistence;
using EMS.Infrastructure.Repositories.Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EMS.Application.Departments.Interfaces;
using EMS.Infrastructure.Repositories.Dapper;

namespace EMS.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' was not found.");

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddSingleton<IDbConnectionFactory>(
                new SqlConnectionFactory(connectionString));
            services.AddScoped<IDepartmentReadRepository, DepartmentReadRepository>();

            return services;
        }
    }
}