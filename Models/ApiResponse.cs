namespace UsersConsole.Models;

// GENERICS: one reusable response wrapper for any type of data.
public class ApiResponse<T>
{
    public T? Data { get; init; }
    public int StatusCode { get; init; }
    public bool IsSuccess => StatusCode is >= 200 and < 300;
}
