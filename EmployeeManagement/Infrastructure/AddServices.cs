using EmployeeManagement.Database;
using EmployeeManagement.Filters;
using EmployeeManagement.Services.abstracts;
using EmployeeManagement.Services.Concretes;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace EmployeeManagement.Infrastructure
{
    public static class AddServices
    {
        public static void AddCustomServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            services.AddDbContext<AppDbContext>(opt =>
            {
                string connectionStr = configuration.GetConnectionString("sql");
                opt.UseNpgsql(connectionStr);
            });

            services.AddScoped<IFileService, ServerFileService>();
            services.AddTransient<EmployeeFilters>();
            services.AddTransient<EmployeeSorter>();
        }
    }
}
