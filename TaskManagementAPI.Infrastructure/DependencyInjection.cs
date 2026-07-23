using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TaskManagementAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
    
        services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("TaskDb"));

        // Register custom repositories here...
        // services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}
