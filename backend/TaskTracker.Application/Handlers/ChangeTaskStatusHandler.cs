
using MediatR;
using TaskTracker.Application.Commands;
using TaskTracker.Application.Interfaces;

namespace TaskTracker.Application.Handlers;

public class ChangeTaskStatusHandler : IRequestHandler<ChangeTaskStatusCommand, Unit>
{
    private readonly ITaskRepository _repository;

    public ChangeTaskStatusHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(
        ChangeTaskStatusCommand command,
        CancellationToken cancellationToken)
    {
        await _repository.ChangeStatusAsync(
            command.Id,
            command.NewStatus);

        return Unit.Value;
    }
}
