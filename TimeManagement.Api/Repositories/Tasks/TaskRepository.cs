using Microsoft.EntityFrameworkCore;
using TimeManagement.Api.Data;
using TimeManagement.Api.Entities.Tasks;
using TaskStatus = TimeManagement.Api.Entities.Tasks.TaskStatus;


namespace TimeManagement.Api.Repositories.Tasks;

public sealed class TaskRepository(AppDbContext dbContext) : ITaskRepository
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task AddAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        await _dbContext.Tasks.AddAsync(task, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && t.DeletedAt == null, cancellationToken);
    }

    public async Task<(IReadOnlyList<TaskItem> Items, int Total)> GetPagedAsync(
        TaskStatus? status,
        int page,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Tasks
            .AsNoTracking()
            .Where(t => t.DeletedAt == null);

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}