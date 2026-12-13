using UsersConsole.Exceptions;
using UsersConsole.Extensions;
using UsersConsole.Models;
using UsersConsole.Services;

namespace UsersConsole.Presentation;

// Console input/output only. All logic is in UserService.
public class Menu
{
    private readonly UserService _service;

    public Menu(UserService service) => _service = service;

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("===== USERS EXPLORER =====");
            Console.WriteLine("1. Show all users");
            Console.WriteLine("2. Find user by id");
            Console.WriteLine("3. Search by name / username / email");
            Console.WriteLine("4. Sort users");
            Console.WriteLine("5. Filter by city");
            Console.WriteLine("6. Group users by city");
            Console.WriteLine("7. Statistics");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            string? choice = Console.ReadLine()?.Trim();
            if (choice == "0") return;

            // EXCEPTIONS: every action runs inside one safe wrapper.
            await ExecuteSafelyAsync(choice switch
            {
                "1" => ShowAllAsync,
                "2" => FindByIdAsync,
                "3" => SearchAsync,
                "4" => SortAsync,
                "5" => FilterByCityAsync,
                "6" => GroupByCityAsync,
                "7" => StatisticsAsync,
                _ => () => { Console.WriteLine("Invalid choice. Enter a number from 0 to 7."); return Task.CompletedTask; }
            });
        }
    }

    private static async Task ExecuteSafelyAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (InvalidInputException ex)   { Console.WriteLine($"Invalid input: {ex.Message}"); }
        catch (EntityNotFoundException ex) { Console.WriteLine($"Not found: {ex.Message}"); }
        catch (ApiException ex)            { Console.WriteLine($"API error: {ex.Message}"); }
        finally
        {
            Console.WriteLine("--------------------------");
        }
    }

    private static string Row(User u) =>
        $"{u.Id,2}  {u.Name,-26} {u.Username,-18} {u.Email.Truncate(28),-28} {u.Address.City,-16} {u.Company.Name}";

    private async Task ShowAllAsync() =>
        (await _service.GetAllAsync()).PrintAll(Row);

    private async Task FindByIdAsync()
    {
        string input = Ask("Enter user id: ");
        if (!int.TryParse(input, out int id))
            throw new InvalidInputException("Id must be a whole number.");

        User u = await _service.GetByIdAsync(id);
        Console.WriteLine($"Id       : {u.Id}");
        Console.WriteLine($"Name     : {u.Name} ({u.Username})");
        Console.WriteLine($"Email    : {u.Email}");
        Console.WriteLine($"Phone    : {u.Phone}");
        Console.WriteLine($"Website  : {u.Website}");
        Console.WriteLine($"Address  : {u.Address.Suite}, {u.Address.Street}, {u.Address.City} {u.Address.Zipcode}");
        Console.WriteLine($"Location : {u.Address.Geo.Lat}, {u.Address.Geo.Lng}");
        Console.WriteLine($"Company  : {u.Company.Name} - \"{u.Company.CatchPhrase}\"");
    }

    private async Task SearchAsync() =>
        (await _service.SearchAsync(Ask("Enter keyword: "))).PrintAll(Row);

    private async Task SortAsync()
    {
        Console.WriteLine("Sort by: 1 Id, 2 Name, 3 Username, 4 Email, 5 City, 6 Company");
        if (!Enum.TryParse(Ask("Field number: "), out UserSortField field) || !Enum.IsDefined(field))
            throw new InvalidInputException("Choose a number from 1 to 6.");

        bool descending = Ask("Descending? (y/n): ").Equals("y", StringComparison.OrdinalIgnoreCase);
        (await _service.GetSortedAsync(field, descending)).PrintAll(Row);
    }

    private async Task FilterByCityAsync() =>
        (await _service.GetByCityAsync(Ask("Enter city (or part of it): "))).PrintAll(Row);

    private async Task GroupByCityAsync() =>
        (await _service.GetCityGroupsAsync())
            .PrintAll(g => $"{g.City,-16} {g.Count} user(s): {string.Join(", ", g.Names)}");

    private async Task StatisticsAsync()
    {
        UserStatistics s = await _service.GetStatisticsAsync();
        Console.WriteLine($"Total users         : {s.TotalUsers}");
        Console.WriteLine($"Distinct cities     : {s.DistinctCities}");
        Console.WriteLine($"Distinct companies  : {s.DistinctCompanies}");
        Console.WriteLine($"Longest name        : {s.LongestName}");
        Console.WriteLine($"Average name length : {s.AverageNameLength:F1}");
    }

    private static string Ask(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }
}
