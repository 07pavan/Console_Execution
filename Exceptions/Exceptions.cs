namespace UsersConsole.Exceptions;

// EXCEPTIONS: custom types so each kind of problem can be handled separately.

/// <summary>Problem talking to the API (network, timeout, bad HTTP status, bad JSON).</summary>
public class ApiException : Exception
{
    public int? StatusCode { get; }

    public ApiException(string message, int? statusCode = null, Exception? inner = null)
        : base(message, inner) => StatusCode = statusCode;
}

/// <summary>The user typed something that is not valid (for example id -5 or an empty keyword).</summary>
public class InvalidInputException : Exception
{
    public InvalidInputException(string message) : base(message) { }
}

/// <summary>The data is valid but no item with that id exists.</summary>
public class EntityNotFoundException : Exception
{
    public EntityNotFoundException(string entityName, int id)
        : base($"{entityName} with id {id} was not found.") { }
}
