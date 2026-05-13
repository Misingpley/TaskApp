namespace TaskApp.Application.Dtos
{
    public record ApiErrorResponse(int StatusCode, string Message, string? Details, string TraceId);
}
