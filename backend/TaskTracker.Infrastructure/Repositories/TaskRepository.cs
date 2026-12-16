
using System.Data;
using Dapper;
using TaskTracker.Domain.Entities;
using TaskTracker.Application.DTOs;
using TaskTracker.Application.Interfaces;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public TaskRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // 1. Create Task
    public async Task<int> CreateAsync(
        TaskItem task,
        CancellationToken cancellationToken)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                "dbo.Kritika_Task_Create",
                new
                {
                    task.Title,
                    task.Description,
                    task.Priority,
                    task.DueDate
                },
                commandType: CommandType.StoredProcedure,
                commandTimeout: 30,
                cancellationToken: cancellationToken
            )
        );
    }

    // 2. Get Task By Id
    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleOrDefaultAsync<TaskItem>(
            "dbo.Kritika_Task_GetById",
            new { Id = id },
            commandType: CommandType.StoredProcedure
        );
    }

    // 3. Search Tasks
    public async Task<TaskSearchResultDto> SearchAsync(
        string? search,
        string? status,
        string? priority,
        int page,
        int pageSize)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var result = await connection.QueryMultipleAsync(
            "dbo.Kritika_Task_Search",
            new
            {
                Search = search,
                Status = status,
                Priority = priority,
                Page = page,
                PageSize = pageSize
            },
            commandType: CommandType.StoredProcedure
        );

        var totalCount = await result.ReadSingleAsync<int>();

        var tasks = await result.ReadAsync<TaskItem>();

        return new TaskSearchResultDto
        {
            TotalCount = totalCount,
            Tasks = tasks.ToList()
        };
    }

    // 4. Update Task
    public async Task UpdateAsync(TaskItem task)
    {
        using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteAsync(
            "dbo.Kritika_Task_Update",
            new
            {
                task.Id,
                task.Title,
                task.Description,
                task.Priority,
                task.DueDate
            },
            commandType: CommandType.StoredProcedure
        );
    }

    // 5. Change Task Status
    public async Task ChangeStatusAsync(int id, string newStatus)
    {
        using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteAsync(
            "dbo.Kritika_Task_ChangeStatus",
            new
            {
                Id = id,
                NewStatus = newStatus
            },
            commandType: CommandType.StoredProcedure
        );
    }

    // 6. Delete Task
    public async Task DeleteAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteScalarAsync<int>(
            "dbo.Kritika_Task_Delete",
            new { Id = id },
            commandType: CommandType.StoredProcedure
        );
    }

    // 7. Count Tasks By Priority
    public async Task<IEnumerable<dynamic>> CountByPriorityAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync(
            "dbo.Kritika_Task_CountByPriority",
            commandType: CommandType.StoredProcedure
        );
    }
}
