namespace UsersConsole.Models;

// Results of LINQ projection / grouping / aggregation.
public record CityGroup(string City, int Count, IReadOnlyList<string> Names);

public record UserStatistics(
    int TotalUsers,
    int DistinctCities,
    int DistinctCompanies,
    string LongestName,
    double AverageNameLength);
