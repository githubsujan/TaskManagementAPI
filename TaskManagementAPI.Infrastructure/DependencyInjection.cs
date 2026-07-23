using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManagementAPI.Application.ServiceInterfaces;
using TaskManagementAPI.Infrastructure.Services;

namespace TaskManagementAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
    
        services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("TaskDb"));

        services.AddScoped<ITaskService, TaskService>();

        return services;
    }
}
