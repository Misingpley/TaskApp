namespace TaskApp.Application.Dtos
{
    public record TaskItemDto(int Id, string Title, bool IsDone, DateTime CreatedAt);
}
