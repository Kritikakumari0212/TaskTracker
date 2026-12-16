
using MediatR;
using TaskTracker.Application.Commands;
using TaskTracker.Application.Interfaces;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Handlers;

public class UpdateTaskHandler : IRequestHandler<UpdateTaskCommand, Unit>
{
    private readonly ITaskRepository _repository;

    public UpdateTaskHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(
        UpdateTaskCommand command,
        CancellationToken cancellationToken)
    {
        var task = new TaskItem
        {
            Id = command.Id,
            Title = command.Title,
            Description = command.Description,
            Priority = command.Priority,
            DueDate = command.DueDate
        };

        await _repository.UpdateAsync(task);

        return Unit.Value;
    }
}
