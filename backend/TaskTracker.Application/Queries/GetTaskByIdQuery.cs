using MediatR;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Queries;

public class GetTaskByIdQuery : IRequest<TaskItem?>
{
    public int Id { get; set; }
}