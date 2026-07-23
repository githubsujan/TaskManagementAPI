using Microsoft.AspNetCore.Mvc;
using Task = TaskManagementAPI.Domain.Task;

namespace TaskManagementAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskController : ControllerBase
{
    [HttpGet("list")]
    public IActionResult List()
    {
        return Ok(new List<Task>());
    }

    [HttpGet("search")] 
    public IActionResult Search([FromQuery] string name)
    {
        return Ok($"Search results for: {name}");
    }

    [HttpPost] 
    public IActionResult Create([FromBody] Task task)
    {
        return CreatedAtAction(nameof(List), new {}, task);
    }

    [HttpPut("{id:int}")] 
    public IActionResult Update(int id, [FromBody] Task task)
    {
        return Ok($"User {id} fully updated");
    }

     [HttpDelete("{id:int}")] 
    public IActionResult Delete(int id)
    {
        return Ok($"User {id} deleted");
    }
}
