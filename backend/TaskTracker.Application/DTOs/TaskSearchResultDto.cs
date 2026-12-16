using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.DTOs;

public class TaskSearchResultDto
{
    public int TotalCount { get; set; }

    public List<TaskItem> Tasks { get; set; } = new();
}