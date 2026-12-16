using MediatR;
using TaskTracker.Application.Queries;
using TaskTracker.Application.Interfaces;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Handlers;

public class GetTaskByIdHandler
    : IRequestHandler<GetTaskByIdQuery, TaskItem?>
{
    private readonly ITaskRepository _repository;

    public GetTaskByIdHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskItem?> Handle(
        GetTaskByIdQuery query,
        CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(query.Id);
    }
}