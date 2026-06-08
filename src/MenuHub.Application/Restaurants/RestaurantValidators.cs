using FluentValidation;

namespace MenuHub.Application.Restaurants;

public sealed class CreateRestaurantRequestValidator : AbstractValidator<CreateRestaurantRequest>
{
    public CreateRestaurantRequestValidator()
    {
        RuleFor(x => x.RestaurantName)
            .NotEmpty().WithMessage("Restaurant name is required.")
            .MaximumLength(160).WithMessage("Restaurant name cannot exceed 160 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required.")
            .MaximumLength(250).WithMessage("Address cannot exceed 250 characters.");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required.")
            .MaximumLength(120).WithMessage("City cannot exceed 120 characters.");

        RuleFor(x => x.State)
            .NotEmpty().WithMessage("State is required.")
            .MaximumLength(120).WithMessage("State cannot exceed 120 characters.");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country is required.")
            .MaximumLength(120).WithMessage("Country cannot exceed 120 characters.");

        RuleFor(x => x.PostalCode)
            .NotEmpty().WithMessage("Postal code is required.")
            .MaximumLength(20).WithMessage("Postal code cannot exceed 20 characters.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(40).WithMessage("Phone number cannot exceed 40 characters.")
            .Matches(@"^[\d\s\-\+\(\)\.]*$").WithMessage("Phone number contains invalid characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.")
            .MaximumLength(180).WithMessage("Email cannot exceed 180 characters.");

        RuleFor(x => x.Website)
            .MaximumLength(500).WithMessage("Website URL cannot exceed 500 characters.")
            .Must(x => x == null || IsValidUrl(x)).WithMessage("Website must be a valid URL.");

        RuleFor(x => x.LogoUrl)
            .MaximumLength(500).WithMessage("Logo URL cannot exceed 500 characters.")
            .Must(x => x == null || IsValidUrl(x)).WithMessage("Logo URL must be a valid URL.");

        RuleFor(x => x.CoverImageUrl)
            .MaximumLength(500).WithMessage("Cover image URL cannot exceed 500 characters.")
            .Must(x => x == null || IsValidUrl(x)).WithMessage("Cover image URL must be a valid URL.");

        RuleFor(x => x.FacebookUrl)
            .MaximumLength(500).WithMessage("Facebook URL cannot exceed 500 characters.")
            .Must(x => x == null || IsValidUrl(x)).WithMessage("Facebook URL must be a valid URL.");

        RuleFor(x => x.InstagramUrl)
            .MaximumLength(500).WithMessage("Instagram URL cannot exceed 500 characters.")
            .Must(x => x == null || IsValidUrl(x)).WithMessage("Instagram URL must be a valid URL.");

        RuleFor(x => x.TwitterUrl)
            .MaximumLength(500).WithMessage("Twitter URL cannot exceed 500 characters.")
            .Must(x => x == null || IsValidUrl(x)).WithMessage("Twitter URL must be a valid URL.");

        RuleFor(x => x.SeoTitle)
            .MaximumLength(160).WithMessage("SEO title cannot exceed 160 characters.");

        RuleFor(x => x.SeoDescription)
            .MaximumLength(160).WithMessage("SEO description cannot exceed 160 characters.");

        RuleFor(x => x.OpeningTime)
            .Must((x, time) => time == null || (time.Value >= TimeSpan.Zero && time.Value < TimeSpan.FromHours(24)))
            .WithMessage("Opening time must be a valid time of day.");

        RuleFor(x => x.ClosingTime)
            .Must((x, time) => time == null || (time.Value >= TimeSpan.Zero && time.Value < TimeSpan.FromHours(24)))
            .WithMessage("Closing time must be a valid time of day.");
    }

    private static bool IsValidUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return true;

        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }
}

public sealed class UpdateRestaurantRequestValidator : AbstractValidator<UpdateRestaurantRequest>
{
    public UpdateRestaurantRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Restaurant ID is required.");

        RuleFor(x => x.RestaurantName)
            .NotEmpty().WithMessage("Restaurant name is required.")
            .MaximumLength(160).WithMessage("Restaurant name cannot exceed 160 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required.")
            .MaximumLength(250).WithMessage("Address cannot exceed 250 characters.");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required.")
            .MaximumLength(120).WithMessage("City cannot exceed 120 characters.");

        RuleFor(x => x.State)
            .NotEmpty().WithMessage("State is required.")
            .MaximumLength(120).WithMessage("State cannot exceed 120 characters.");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country is required.")
            .MaximumLength(120).WithMessage("Country cannot exceed 120 characters.");

        RuleFor(x => x.PostalCode)
            .NotEmpty().WithMessage("Postal code is required.")
            .MaximumLength(20).WithMessage("Postal code cannot exceed 20 characters.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(40).WithMessage("Phone number cannot exceed 40 characters.")
            .Matches(@"^[\d\s\-\+\(\)\.]*$").WithMessage("Phone number contains invalid characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.")
            .MaximumLength(180).WithMessage("Email cannot exceed 180 characters.");

        RuleFor(x => x.Website)
            .MaximumLength(500).WithMessage("Website URL cannot exceed 500 characters.")
            .Must(x => x == null || IsValidUrl(x)).WithMessage("Website must be a valid URL.");

        RuleFor(x => x.LogoUrl)
            .MaximumLength(500).WithMessage("Logo URL cannot exceed 500 characters.")
            .Must(x => x == null || IsValidUrl(x)).WithMessage("Logo URL must be a valid URL.");

        RuleFor(x => x.CoverImageUrl)
            .MaximumLength(500).WithMessage("Cover image URL cannot exceed 500 characters.")
            .Must(x => x == null || IsValidUrl(x)).WithMessage("Cover image URL must be a valid URL.");

        RuleFor(x => x.FacebookUrl)
            .MaximumLength(500).WithMessage("Facebook URL cannot exceed 500 characters.")
            .Must(x => x == null || IsValidUrl(x)).WithMessage("Facebook URL must be a valid URL.");

        RuleFor(x => x.InstagramUrl)
            .MaximumLength(500).WithMessage("Instagram URL cannot exceed 500 characters.")
            .Must(x => x == null || IsValidUrl(x)).WithMessage("Instagram URL must be a valid URL.");

        RuleFor(x => x.TwitterUrl)
            .MaximumLength(500).WithMessage("Twitter URL cannot exceed 500 characters.")
            .Must(x => x == null || IsValidUrl(x)).WithMessage("Twitter URL must be a valid URL.");

        RuleFor(x => x.SeoTitle)
            .MaximumLength(160).WithMessage("SEO title cannot exceed 160 characters.");

        RuleFor(x => x.SeoDescription)
            .MaximumLength(160).WithMessage("SEO description cannot exceed 160 characters.");

        RuleFor(x => x.OpeningTime)
            .Must((x, time) => time == null || (time.Value >= TimeSpan.Zero && time.Value < TimeSpan.FromHours(24)))
            .WithMessage("Opening time must be a valid time of day.");

        RuleFor(x => x.ClosingTime)
            .Must((x, time) => time == null || (time.Value >= TimeSpan.Zero && time.Value < TimeSpan.FromHours(24)))
            .WithMessage("Closing time must be a valid time of day.");
    }

    private static bool IsValidUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return true;

        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }
}
