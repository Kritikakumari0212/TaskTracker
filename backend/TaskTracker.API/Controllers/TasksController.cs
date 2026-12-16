using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.Commands;
using TaskTracker.Application.Queries;

namespace TaskTracker.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ISender _sender;

    public TasksController(ISender sender)
    {
        _sender = sender;
    }

    // POST: api/tasks
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateTaskCommand command,
        CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id },
            new { id, message = "Task created successfully." });
    }

    // GET: api/tasks/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var task = await _sender.Send(
            new GetTaskByIdQuery { Id = id },
            cancellationToken);

        if (task == null)
            return NotFound(new { message = "Task not found." });

        return Ok(task);
    }

    // GET: api/tasks?search=SQL&status=Todo&page=1&pageSize=10
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] SearchTasksQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(query, cancellationToken);

        return Ok(result);
    }

    // PUT: api/tasks/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateTaskCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;

        await _sender.Send(command, cancellationToken);

        return Ok(new { message = "Task updated successfully." });
    }

    // PATCH: api/tasks/1/status
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeStatus(
        int id,
        ChangeTaskStatusCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;

        await _sender.Send(command, cancellationToken);

        return Ok(new { message = "Task status updated successfully." });
    }

    // DELETE: api/tasks/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(
            new DeleteTaskCommand { Id = id },
            cancellationToken);

        return NoContent();
    }

    // GET: api/tasks/count-by-priority
    [HttpGet("count-by-priority")]
    public async Task<IActionResult> CountByPriority(
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CountTasksByPriorityQuery(),
            cancellationToken);

        return Ok(result);
    }
}