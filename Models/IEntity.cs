namespace UsersConsole.Models;

// Anything that comes from the API and has an Id. Lets the generic repository find items by id.
public interface IEntity
{
    int Id { get; }
}
