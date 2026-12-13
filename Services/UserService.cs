using UsersConsole.Exceptions;
using UsersConsole.Extensions;
using UsersConsole.Models;
using UsersConsole.Repositories;

namespace UsersConsole.Services;

// Validation + LINQ on top of the repository. The menu only talks to this class.
public class UserService
{
    private readonly IRepository<User> _repository;

    public UserService(IRepository<User> repository) => _repository = repository;

    public Task<IReadOnlyList<User>> GetAllAsync() => _repository.GetAllAsync();

    public Task<User> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new InvalidInputException("Id must be a positive number.");
        return _repository.GetByIdAsync(id);
    }

    public async Task<IReadOnlyList<User>> SearchAsync(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            throw new InvalidInputException("Keyword cannot be empty.");

        var users = await _repository.GetAllAsync();
        return users.WhereMatches(keyword.Trim()).ToList();
    }

    public async Task<IReadOnlyList<User>> GetSortedAsync(UserSortField field, bool descending)
    {
        var users = await _repository.GetAllAsync();
        return users.SortBy(field, descending).ToList();
    }

    public async Task<IReadOnlyList<User>> GetByCityAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new InvalidInputException("City cannot be empty.");

        // Lambda used as the filter.
        return await _repository.FindAsync(u => u.Address.City.ContainsIgnoreCase(city.Trim()));
    }

    public async Task<IReadOnlyList<CityGroup>> GetCityGroupsAsync()
    {
        var users = await _repository.GetAllAsync();
        return users.ToCityGroups().ToList();
    }

    public async Task<UserStatistics> GetStatisticsAsync()
    {
        var users = await _repository.GetAllAsync();
        return users.ToStatistics();
    }
}
