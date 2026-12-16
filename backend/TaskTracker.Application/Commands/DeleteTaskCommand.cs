
using MediatR;

namespace TaskTracker.Application.Commands;

public class DeleteTaskCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
