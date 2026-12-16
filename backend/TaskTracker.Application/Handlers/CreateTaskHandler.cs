using MediatR;
using TaskTracker.Application.Commands;
using TaskTracker.Application.Interfaces;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Handlers;

public class CreateTaskHandler : IRequestHandler<CreateTaskCommand, int>
{
    private readonly ITaskRepository _repository;

    public CreateTaskHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(
        CreateTaskCommand command,
        CancellationToken cancellationToken)
    {
        var task = new TaskItem
        {
            Title = command.Title,
            Description = command.Description,
            Priority = command.Priority,
            DueDate = command.DueDate
        };

        return await _repository.CreateAsync(task,cancellationToken);
    }
}