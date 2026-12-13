# UsersConsole (.NET 10)

Console app that downloads https://jsonplaceholder.typicode.com/users and lets you explore it from a menu.

Run: `dotnet run` (needs the .NET 10 SDK).
Test errors: `dotnet run -- https://no-such-host.invalid/` or `dotnet run -- https://jsonplaceholder.typicode.com/wrong/`

Flow: `Menu -> UserService -> IRepository<User> -> ApiClient -> HttpClient -> web`

| Topic | Where |
|---|---|
| Generics | `ApiResponse<T>`, `IRepository<T>` / `Repository<T>`, `ApiClient.GetAsync<T>`, `PrintAll<T>`, `OrderByDirection<TSource,TKey>` |
| Exceptions | `ApiException`, `InvalidInputException`, `EntityNotFoundException`; try/catch/finally in `ApiClient` and `Menu.ExecuteSafelyAsync` |
| Lambda expressions | `FindAsync(u => ...)` in `UserService`, sort keys in `SortBy`, filters in `WhereMatches` |
| Extension methods | `Truncate`, `ContainsIgnoreCase`, `PrintAll`, `OrderByDirection`, `WhereMatches`, `SortBy`, `ToCityGroups`, `ToStatistics` |
| LINQ | Filter `Where`, sort `OrderBy`, group `GroupBy`, project `Select`, aggregate `Count/Distinct/Average/MaxBy` |
| Async/Await | Every API, repository, service and menu method is `async Task` |
| HttpClient | One configured instance (base URL, timeout) in `Program.cs`, used by `ApiClient` |

Try: option 2 with `5` (works), `0`, `-3`, `abc` (invalid input), `99` (not found); option 3 with `ann`; option 4 with `2` then `y`; option 5 with `Gwenborough`.
