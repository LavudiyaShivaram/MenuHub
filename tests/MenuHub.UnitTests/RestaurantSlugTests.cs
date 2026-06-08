using MenuHub.Application.Restaurants;

namespace MenuHub.UnitTests;

public sealed class RestaurantSlugTests
{
    [Theory]
    [InlineData("Paradise Biryani", "paradise-biryani")]
    [InlineData("  Mehfil Restaurant  ", "mehfil-restaurant")]
    [InlineData("Pista House!!!", "pista-house")]
    public void Create_ReturnsSeoFriendlySlug(string input, string expected)
    {
        var actual = RestaurantSlug.Create(input);
        Assert.Equal(expected, actual);
    }
}
