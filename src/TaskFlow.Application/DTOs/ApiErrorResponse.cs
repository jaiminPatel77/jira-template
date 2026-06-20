namespace TaskFlow.Application.DTOs;

public sealed class ApiErrorResponse
{
    public string Message { get; set; } = string.Empty;
    public IReadOnlyList<string> Errors { get; set; } = [];
}
