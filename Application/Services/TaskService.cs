using AutoMapper;
using TaskApp.Application.Dtos;
using TaskApp.Application.Interfaces;
using TaskApp.Domain.Entities;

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
            var task = await _repository.GetByIdAsync(id, cancellationToken);

            if (task is null)
            {
                return false;
            }

            _repository.Delete(task);
            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
