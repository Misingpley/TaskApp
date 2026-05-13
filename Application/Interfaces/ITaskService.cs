using TaskApp.Application.Dtos;
using TaskApp.Application.Exceptions;

namespace TaskApp.Application.Interfaces
{
    public interface ITaskService
    {
        Task<IReadOnlyList<TaskItemDto>> GetAllAsync(CancellationToken cancellationToken);

        Task<TaskItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task<TaskItemDto> CreateAsync(CreateTaskItemDto dto, CancellationToken cancellationToken);

        Task<TaskItemDto?> UpdateAsync(int id, UpdateTaskItemDto dto, CancellationToken cancellationToken);

        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);

        Task SimulateDataAccessErrorAsync(CancellationToken cancellationToken);
    }
}
