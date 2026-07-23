using Microsoft.EntityFrameworkCore;
using Task = TaskManagementAPI.Domain.Task;

namespace TaskManagementAPI.Infrastructure;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Task> Tasks { get; set; }
}
