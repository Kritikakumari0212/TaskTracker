
using MediatR;
using TaskTracker.Application.DTOs;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Queries;

namespace TaskTracker.Application.Handlers;

public class SearchTasksHandler : IRequestHandler<SearchTasksQuery, TaskSearchResultDto>
{
    private readonly ITaskRepository _repository;

    public SearchTasksHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskSearchResultDto> Handle(
        SearchTasksQuery query,
        CancellationToken cancellationToken)
    {
        return await _repository.SearchAsync(
            query.Search,
            query.Status,
            query.Priority,
            query.Page,
            query.PageSize);
    }
}

