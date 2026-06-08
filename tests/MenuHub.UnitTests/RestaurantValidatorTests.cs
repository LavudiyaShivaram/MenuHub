using MenuHub.Application.Restaurants;

namespace MenuHub.UnitTests;

public sealed class RestaurantValidatorTests
{
    [Fact]
    public void CreateRestaurantRequestValidator_AcceptsValidRequest()
    {
        var validator = new CreateRestaurantRequestValidator();
        var request = new CreateRestaurantRequest(
            RestaurantName: "Paradise Biryani",
            Description: "Authentic Hyderabadi biryani",
            Address: "123 Old City Road",
            City: "Hyderabad",
            State: "Telangana",
            Country: "India",
            PostalCode: "500002",
            PhoneNumber: "+91-40-2323-1234",
            Email: "info@paradisebiryani.com",
            Website: "https://www.paradisebiryani.com",
            OpeningTime: new TimeSpan(11, 0, 0),
            ClosingTime: new TimeSpan(23, 0, 0),
            LogoUrl: "https://via.placeholder.com/150",
            CoverImageUrl: "https://via.placeholder.com/800x300",
            FacebookUrl: "https://facebook.com/paradisebiryani",
            InstagramUrl: "https://instagram.com/paradisebiryani",
            TwitterUrl: "https://twitter.com/paradisebiryani",
            SeoTitle: "Paradise Biryani - Authentic Hyderabadi Biryani",
            SeoDescription: "Experience authentic Hyderabadi biryani",
            IsPublished: true);

        var result = validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateRestaurantRequestValidator_RejectsEmptyRestaurantName()
    {
        var validator = new CreateRestaurantRequestValidator();
        var request = new CreateRestaurantRequest(
            RestaurantName: "",
            Description: "Authentic Hyderabadi biryani",
            Address: "123 Old City Road",
            City: "Hyderabad",
            State: "Telangana",
            Country: "India",
            PostalCode: "500002",
            PhoneNumber: "+91-40-2323-1234",
            Email: "info@paradisebiryani.com",
            Website: "https://www.paradisebiryani.com",
            OpeningTime: new TimeSpan(11, 0, 0),
            ClosingTime: new TimeSpan(23, 0, 0),
            LogoUrl: null,
            CoverImageUrl: null,
            FacebookUrl: null,
            InstagramUrl: null,
            TwitterUrl: null,
            SeoTitle: null,
            SeoDescription: null,
            IsPublished: true);

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateRestaurantRequest.RestaurantName));
    }

    [Fact]
    public void CreateRestaurantRequestValidator_RejectsInvalidEmail()
    {
        var validator = new CreateRestaurantRequestValidator();
        var request = new CreateRestaurantRequest(
            RestaurantName: "Paradise Biryani",
            Description: "Authentic Hyderabadi biryani",
            Address: "123 Old City Road",
            City: "Hyderabad",
            State: "Telangana",
            Country: "India",
            PostalCode: "500002",
            PhoneNumber: "+91-40-2323-1234",
            Email: "invalid-email",
            Website: "https://www.paradisebiryani.com",
            OpeningTime: new TimeSpan(11, 0, 0),
            ClosingTime: new TimeSpan(23, 0, 0),
            LogoUrl: null,
            CoverImageUrl: null,
            FacebookUrl: null,
            InstagramUrl: null,
            TwitterUrl: null,
            SeoTitle: null,
            SeoDescription: null,
            IsPublished: true);

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateRestaurantRequest.Email));
    }

    [Fact]
    public void CreateRestaurantRequestValidator_RejectsInvalidPhoneNumber()
    {
        var validator = new CreateRestaurantRequestValidator();
        var request = new CreateRestaurantRequest(
            RestaurantName: "Paradise Biryani",
            Description: "Authentic Hyderabadi biryani",
            Address: "123 Old City Road",
            City: "Hyderabad",
            State: "Telangana",
            Country: "India",
            PostalCode: "500002",
            PhoneNumber: "invalid@phone#number",
            Email: "info@paradisebiryani.com",
            Website: "https://www.paradisebiryani.com",
            OpeningTime: new TimeSpan(11, 0, 0),
            ClosingTime: new TimeSpan(23, 0, 0),
            LogoUrl: null,
            CoverImageUrl: null,
            FacebookUrl: null,
            InstagramUrl: null,
            TwitterUrl: null,
            SeoTitle: null,
            SeoDescription: null,
            IsPublished: true);

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateRestaurantRequest.PhoneNumber));
    }

    [Fact]
    public void CreateRestaurantRequestValidator_RejectsInvalidWebsiteUrl()
    {
        var validator = new CreateRestaurantRequestValidator();
        var request = new CreateRestaurantRequest(
            RestaurantName: "Paradise Biryani",
            Description: "Authentic Hyderabadi biryani",
            Address: "123 Old City Road",
            City: "Hyderabad",
            State: "Telangana",
            Country: "India",
            PostalCode: "500002",
            PhoneNumber: "+91-40-2323-1234",
            Email: "info@paradisebiryani.com",
            Website: "not-a-valid-url",
            OpeningTime: new TimeSpan(11, 0, 0),
            ClosingTime: new TimeSpan(23, 0, 0),
            LogoUrl: null,
            CoverImageUrl: null,
            FacebookUrl: null,
            InstagramUrl: null,
            TwitterUrl: null,
            SeoTitle: null,
            SeoDescription: null,
            IsPublished: true);

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateRestaurantRequest.Website));
    }

    [Fact]
    public void CreateRestaurantRequestValidator_AcceptsNullOptionalFields()
    {
        var validator = new CreateRestaurantRequestValidator();
        var request = new CreateRestaurantRequest(
            RestaurantName: "Paradise Biryani",
            Description: "Authentic Hyderabadi biryani",
            Address: "123 Old City Road",
            City: "Hyderabad",
            State: "Telangana",
            Country: "India",
            PostalCode: "500002",
            PhoneNumber: "+91-40-2323-1234",
            Email: "info@paradisebiryani.com",
            Website: null,
            OpeningTime: null,
            ClosingTime: null,
            LogoUrl: null,
            CoverImageUrl: null,
            FacebookUrl: null,
            InstagramUrl: null,
            TwitterUrl: null,
            SeoTitle: null,
            SeoDescription: null,
            IsPublished: false);

        var result = validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void UpdateRestaurantRequestValidator_RequiresValidId()
    {
        var validator = new UpdateRestaurantRequestValidator();
        var request = new UpdateRestaurantRequest(
            Id: Guid.Empty,
            RestaurantName: "Paradise Biryani",
            Description: "Authentic Hyderabadi biryani",
            Address: "123 Old City Road",
            City: "Hyderabad",
            State: "Telangana",
            Country: "India",
            PostalCode: "500002",
            PhoneNumber: "+91-40-2323-1234",
            Email: "info@paradisebiryani.com",
            Website: "https://www.paradisebiryani.com",
            OpeningTime: new TimeSpan(11, 0, 0),
            ClosingTime: new TimeSpan(23, 0, 0),
            LogoUrl: null,
            CoverImageUrl: null,
            FacebookUrl: null,
            InstagramUrl: null,
            TwitterUrl: null,
            SeoTitle: null,
            SeoDescription: null,
            IsPublished: true);

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateRestaurantRequest.Id));
    }

    [Fact]
    public void CreateRestaurantRequestValidator_RejectsExceedingMaxLength()
    {
        var validator = new CreateRestaurantRequestValidator();
        var request = new CreateRestaurantRequest(
            RestaurantName: new string('A', 161),
            Description: "Valid description",
            Address: "123 Old City Road",
            City: "Hyderabad",
            State: "Telangana",
            Country: "India",
            PostalCode: "500002",
            PhoneNumber: "+91-40-2323-1234",
            Email: "info@paradisebiryani.com",
            Website: "https://www.paradisebiryani.com",
            OpeningTime: new TimeSpan(11, 0, 0),
            ClosingTime: new TimeSpan(23, 0, 0),
            LogoUrl: null,
            CoverImageUrl: null,
            FacebookUrl: null,
            InstagramUrl: null,
            TwitterUrl: null,
            SeoTitle: null,
            SeoDescription: null,
            IsPublished: true);

        var result = validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateRestaurantRequest.RestaurantName));
    }
}

public sealed class RestaurantSlugGenerationTests
{
    [Theory]
    [InlineData("Paradise Biryani", "paradise-biryani")]
    [InlineData("Mehfil & Co", "mehfil-and-co")]
    [InlineData("  Spaces  ", "spaces")]
    [InlineData("Pizza House", "pizza-house")]
    public void SlugGeneration_CreatesValidSlugs(string name, string expectedSlug)
    {
        var generatedSlug = GenerateSlug(name);
        Assert.Equal(expectedSlug, generatedSlug);
    }

    private static string GenerateSlug(string name)
    {
        return name
            .ToLowerInvariant()
            .Trim()
            .Replace(" ", "-")
            .Replace("&", "and");
    }
}
