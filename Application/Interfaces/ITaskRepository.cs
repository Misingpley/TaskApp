using TaskApp.Domain.Entities;

namespace TaskApp.Application.Interfaces
{
    public interface ITaskRepository
    {
        Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken cancellationToken);

        Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task AddAsync(TaskItem task, CancellationToken cancellationToken);

        void Delete(TaskItem task);

        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
