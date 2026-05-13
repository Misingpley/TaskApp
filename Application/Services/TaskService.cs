using AutoMapper;
using TaskApp.Application.Dtos;
using TaskApp.Application.Interfaces;
using TaskApp.Domain.Entities;
using TaskApp.Application.Exceptions;

namespace TaskApp.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;
        private readonly IMapper _mapper;

        public TaskService(ITaskRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<TaskItemDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            var tasks = await _repository.GetAllAsync(cancellationToken);

            return _mapper.Map<IReadOnlyList<TaskItemDto>>(tasks);
        }

        public async Task<TaskItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var task = await _repository.GetByIdAsync(id, cancellationToken);

            return task is null ? null : _mapper.Map<TaskItemDto>(task);
        }

        public async Task<TaskItemDto> CreateAsync(CreateTaskItemDto dto, CancellationToken cancellationToken)
        {
            EnsureValidTitle(dto.Title);
            var task = _mapper.Map<TaskItem>(dto);

            await _repository.AddAsync(task, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return _mapper.Map<TaskItemDto>(task);
        }

        public async Task<TaskItemDto?> UpdateAsync(
            int id,
            UpdateTaskItemDto dto,
            CancellationToken cancellationToken)
        {
            EnsureValidId(id);
            EnsureValidTitle(dto.Title);
            var task = await _repository.GetByIdAsync(id, cancellationToken);

            if (task is null)
            {
                return null;
            }

            _mapper.Map(dto, task);
            await _repository.SaveChangesAsync(cancellationToken);

            return _mapper.Map<TaskItemDto>(task);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            EnsureValidId(id);
            var task = await _repository.GetByIdAsync(id, cancellationToken);

            if (task is null)
            {
                return false;
            }

            _repository.Delete(task);
            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }

        private static void EnsureValidId(int id)
{
    if (id <= 0)
    {
        throw new ArgumentException("Task id must be greater than zero.");
    }
}

        private static void EnsureValidTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Task title is required.");
            }

            if (title.Contains("forbidden", StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException("Task title contains forbidden business state.");
            }

            if (title.Contains("fail-db", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Simulated data access failure while saving a task.");
            }
        }
        public Task SimulateDataAccessErrorAsync(CancellationToken cancellationToken)
{
    throw new InvalidOperationException("Simulated data access failure while reading tasks.");
}


    }
}
