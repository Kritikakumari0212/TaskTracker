using TaskTracker.Domain.Entities;
using TaskTracker.Application.DTOs;

namespace TaskTracker.Application.Interfaces;

public interface ITaskRepository
{
    Task<int> CreateAsync(TaskItem task, CancellationToken cancellationToken);

    Task<TaskItem?> GetByIdAsync(int id);

    Task<TaskSearchResultDto> SearchAsync(
        string? search,
        string? status,
        string? priority,
        int page,
        int pageSize);

    Task UpdateAsync(TaskItem task);

    Task ChangeStatusAsync(int id, string newStatus);

    Task DeleteAsync(int id);

    Task<IEnumerable<dynamic>> CountByPriorityAsync();
}