
using MediatR;
using TaskTracker.Application.Commands;
using TaskTracker.Application.Interfaces;

namespace TaskTracker.Application.Handlers;

public class DeleteTaskHandler : IRequestHandler<DeleteTaskCommand, Unit>
{
    private readonly ITaskRepository _repository;

    public DeleteTaskHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(
        DeleteTaskCommand command,
        CancellationToken cancellationToken)
    {
        await _repository.DeleteAsync(command.Id);

        return Unit.Value;
    }
}
