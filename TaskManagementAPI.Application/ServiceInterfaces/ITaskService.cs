using Task = TaskManagementAPI.Domain.Task;

namespace TaskManagementAPI.Application.ServiceInterfaces;

public interface ITaskService
{
    Task<IEnumerable<Task>> List();
    Task<IEnumerable<Task>> Search(string name,TaskManagementAPI.Application.DTOs.PaginationFilter filter);
    Task<Task> Create(Task task);
    Task<Task> Update(Task task);
    Task<Task> Delete(int id);
}
