using Microsoft.AspNetCore.Mvc;
using Task = TaskManagementAPI.Domain.Task;
using TaskManagementAPI.Application.ServiceInterfaces;

namespace TaskManagementAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TaskController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet("list")]
    public IActionResult List()
    {
        var result = _taskService.List();
        return Ok(result.Result);
    }

    [HttpGet("search")] 
    public IActionResult Search([FromQuery] string name,[FromQuery] string pageNumber,[FromQuery] string pageSize)
    {
        var filter = new TaskManagementAPI.Application.DTOs.PaginationFilter(
            string.IsNullOrEmpty(pageNumber) ? 1 : int.Parse(pageNumber),
            string.IsNullOrEmpty(pageSize) ? 10 : int.Parse(pageSize)
        );

        var result = _taskService.Search(name, filter);
        return Ok(result.Result);
    }

    [HttpPost] 
    public IActionResult Create([FromBody] Task task)
    {
        var result = _taskService.Create(task);
        return CreatedAtAction(nameof(List), new {}, result);
    }

    [HttpPut("{id:int}")] 
    public IActionResult Update(int id, [FromBody] Task task)
    {
        var result = _taskService.Update(task);
        return Ok($"Task with id {id} updated"); 
    }

     [HttpDelete("{id:int}")] 
    public IActionResult Delete(int id)
    {
        var result = _taskService.Delete(id);
        return Ok($"Task with id {id} deleted");
    }
}
