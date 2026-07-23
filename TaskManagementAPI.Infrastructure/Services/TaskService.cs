using TaskManagementAPI.Application.ServiceInterfaces;
using Task = TaskManagementAPI.Domain.Task;
using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Application.DTOs;

namespace TaskManagementAPI.Infrastructure.Services;

public class TaskService : ITaskService
{
    private readonly ApplicationDbContext _context;

    public TaskService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Task>> List()
    {
        return await _context.Tasks.AsNoTracking().ToListAsync();
    }

    public async System.Threading.Tasks.Task<IEnumerable<Task>> Search(string query,PaginationFilter filter)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return await _context.Tasks.AsNoTracking().ToListAsync();
        }

        var searchTerm = query.Trim();
        int skip = (filter.PageNumber - 1) * filter.PageSize;

        return await _context.Tasks
            .AsNoTracking()
            .Where(task => task.Title.Contains(searchTerm) || task.Status.ToString().Contains(searchTerm) || task.Priority.ToString().Contains(searchTerm))
            .OrderBy(u => u.Id)
            .Skip(skip)
            .Take(filter.PageSize)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task<Task> Create(Task task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async System.Threading.Tasks.Task<Task> Update(Task task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async System.Threading.Tasks.Task<Task> Delete(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task != null)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
        return task;
    }
}
