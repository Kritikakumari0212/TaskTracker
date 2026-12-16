
using MediatR;

namespace TaskTracker.Application.Queries;

public class CountTasksByPriorityQuery : IRequest<IEnumerable<object>>
{
    public string Priority { get; set; } = "Medium";
}
