
using MediatR;

namespace TaskTracker.Application.Commands;

public class ChangeTaskStatusCommand : IRequest<Unit>
{
    public int Id { get; set; }
    public string NewStatus { get; set; } = string.Empty;
}
