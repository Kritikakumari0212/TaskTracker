
using MediatR;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Queries;

namespace TaskTracker.Application.Handlers;

public class CountTasksByPriorityHandler
    : IRequestHandler<CountTasksByPriorityQuery, IEnumerable<object>>
{
    private readonly ITaskRepository _repository;

    public CountTasksByPriorityHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<object>> Handle(
        CountTasksByPriorityQuery query,
        CancellationToken cancellationToken)
    {
        return (await _repository.CountByPriorityAsync()).Cast<object>();
    }
}
