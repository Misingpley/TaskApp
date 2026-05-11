using TaskApp.Data;
using TaskApp.Dtos;
using TaskApp.Models;

namespace TaskApp.Services
{
    public class TaskService
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        public List<TaskItemDto> GetAll()
        {
            return _context.Tasks
                .OrderBy(task => task.Id)
                .Select(task => ToDto(task))
                .ToList();
        }

        public TaskItemDto? GetById(int id)
        {
            var task = _context.Tasks.Find(id);

            return task is null ? null : ToDto(task);
        }

        public TaskItemDto Create(CreateTaskItemDto dto)
        {
            var task = new TaskItem
            {
                Title = dto.Title.Trim(),
                IsDone = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            _context.SaveChanges();

            return ToDto(task);
        }

        public TaskItemDto? Update(int id, UpdateTaskItemDto dto)
        {
            var task = _context.Tasks.Find(id);

            if (task is null)
            {
                return null;
            }

            task.Title = dto.Title.Trim();
            task.IsDone = dto.IsDone;

            _context.SaveChanges();

            return ToDto(task);
}

        public bool Delete(int id)
        {
            var task = _context.Tasks.Find(id);

            if (task is null)
            {
                return false;
            }

            _context.Tasks.Remove(task);
            _context.SaveChanges();

            return true;
        }

        private static TaskItemDto ToDto(TaskItem task)
        {
            return new TaskItemDto(task.Id, task.Title, task.IsDone, task.CreatedAt);
        }
    }
}
