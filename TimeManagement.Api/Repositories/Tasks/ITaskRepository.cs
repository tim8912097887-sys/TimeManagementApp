using TimeManagement.Api.Entities.Tasks;
using TaskStatus = TimeManagement.Api.Entities.Tasks.TaskStatus;

namespace TimeManagement.Api.Repositories.Tasks;

public interface ITaskRepository
{
    Task AddAsync(TaskItem task, CancellationToken cancellationToken = default);

    Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<TaskItem> Items, int Total)> GetPagedAsync(
        TaskStatus? status,
        int page,
        int limit,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}