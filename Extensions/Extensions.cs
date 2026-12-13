using UsersConsole.Models;

namespace UsersConsole.Extensions;

// EXTENSION METHODS: reusable helpers added to existing types.
public static class Extensions
{
    // ---- string ----
    public static string Truncate(this string text, int max) =>
        text.Length <= max ? text : text[..(max - 3)] + "...";

    public static bool ContainsIgnoreCase(this string text, string value) =>
        text.Contains(value, StringComparison.OrdinalIgnoreCase);

    // ---- any sequence (generic) ----
    public static void PrintAll<T>(this IEnumerable<T> items, Func<T, string> format)
    {
        int count = 0;
        foreach (T item in items)
        {
            Console.WriteLine(format(item));
            count++;
        }
        Console.WriteLine($"({count} item(s))");
    }

    // Generic sort helper: lambda picks the key, bool picks the direction.
    public static IEnumerable<TSource> OrderByDirection<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, bool descending) =>
        descending ? source.OrderByDescending(keySelector) : source.OrderBy(keySelector);

    // ---- User operations ----
    public static IEnumerable<User> WhereMatches(this IEnumerable<User> users, string keyword) =>
        users.Where(u => u.Name.ContainsIgnoreCase(keyword)
                      || u.Username.ContainsIgnoreCase(keyword)
                      || u.Email.ContainsIgnoreCase(keyword));

    public static IEnumerable<User> SortBy(this IEnumerable<User> users, UserSortField field, bool descending) =>
        field switch
        {
            UserSortField.Id => users.OrderByDirection(u => u.Id, descending),
            UserSortField.Name => users.OrderByDirection(u => u.Name, descending),
            UserSortField.Username => users.OrderByDirection(u => u.Username, descending),
            UserSortField.Email => users.OrderByDirection(u => u.Email, descending),
            UserSortField.City => users.OrderByDirection(u => u.Address.City, descending),
            UserSortField.Company => users.OrderByDirection(u => u.Company.Name, descending),
            _ => users
        };

    public static IEnumerable<CityGroup> ToCityGroups(this IEnumerable<User> users) =>
        users.GroupBy(u => u.Address.City)
             .Select(g => new CityGroup(g.Key, g.Count(), g.Select(u => u.Name).ToList()))
             .OrderBy(g => g.City);

    public static UserStatistics ToStatistics(this IReadOnlyCollection<User> users) =>
        users.Count == 0
            ? new UserStatistics(0, 0, 0, "-", 0)
            : new UserStatistics(
                users.Count,
                users.Select(u => u.Address.City).Distinct().Count(),
                users.Select(u => u.Company.Name).Distinct().Count(),
                users.MaxBy(u => u.Name.Length)!.Name,
                users.Average(u => u.Name.Length));
}
