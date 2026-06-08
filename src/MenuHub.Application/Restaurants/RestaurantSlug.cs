using System.Text.RegularExpressions;

namespace MenuHub.Application.Restaurants;

public static partial class RestaurantSlug
{
    public static string Create(string name)
    {
        var normalized = name.Trim().ToLowerInvariant();
        normalized = NonAlphaNumeric().Replace(normalized, "-");
        normalized = DuplicateDashes().Replace(normalized, "-").Trim('-');
        return string.IsNullOrWhiteSpace(normalized) ? Guid.NewGuid().ToString("N") : normalized;
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphaNumeric();

    [GeneratedRegex("-+")]
    private static partial Regex DuplicateDashes();
}
