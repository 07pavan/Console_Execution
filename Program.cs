using UsersConsole.Infrastructure;
using UsersConsole.Models;
using UsersConsole.Presentation;
using UsersConsole.Repositories;
using UsersConsole.Services;

// Program.cs only creates the objects and connects them.
// Optional: dotnet run -- <other base url>   (handy to test error handling)
string baseUrl = args.Length > 0 ? args[0] : "https://jsonplaceholder.typicode.com/";

if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out Uri? uri))
{
    Console.WriteLine("Cannot start: the base URL is not valid.");
    return 1;
}

// HTTPCLIENT: one configured instance for the whole app.
using var http = new HttpClient { BaseAddress = uri, Timeout = TimeSpan.FromSeconds(15) };

var client = new ApiClient(http);
var repository = new Repository<User>(client, "users");
var service = new UserService(repository);

Console.WriteLine($"Data source: {uri}users");
await new Menu(service).RunAsync();
return 0;
