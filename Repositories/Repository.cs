using UsersConsole.Exceptions;
using UsersConsole.Infrastructure;
using UsersConsole.Models;

namespace UsersConsole.Repositories;

// GENERICS: a repository that works for ANY entity (User, Post, Todo, ...).
public interface IRepository<T> where T : class, IEntity
{
    Task<IReadOnlyList<T>> GetAllAsync();
    Task<T> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> FindAsync(Func<T, bool> predicate);   // predicate is a lambda
}

public class Repository<T> : IRepository<T> where T : class, IEntity
{
    private readonly ApiClient _client;
    private readonly string _endpoint;
    private IReadOnlyList<T>? _cache;   // download once, reuse afterwards

    public Repository(ApiClient client, string endpoint)
    {
        _client = client;
        _endpoint = endpoint;
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        if (_cache is null)
        {
            ApiResponse<List<T>> response = await _client.GetAsync<List<T>>(_endpoint);
            _cache = response.Data ?? new List<T>();
        }
        return _cache;
    }

    public async Task<T> GetByIdAsync(int id)
    {
        IReadOnlyList<T> all = await GetAllAsync();
        return all.FirstOrDefault(item => item.Id == id)
               ?? throw new EntityNotFoundException(typeof(T).Name, id);
    }

    public async Task<IReadOnlyList<T>> FindAsync(Func<T, bool> predicate)
    {
        IReadOnlyList<T> all = await GetAllAsync();
        return all.Where(predicate).ToList();
    }
}
