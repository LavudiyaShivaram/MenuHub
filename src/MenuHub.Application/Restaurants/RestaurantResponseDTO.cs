namespace MenuHub.Application.Restaurants;

public sealed record RestaurantResponse(
    Guid Id,
    Guid OwnerUserId,
    string RestaurantName,
    string Slug,
    string? Description,
    string Address,
    string City,
    string State,
    string Country,
    string PostalCode,
    string PhoneNumber,
    string Email,
    string? Website,
    TimeSpan? OpeningTime,
    TimeSpan? ClosingTime,
    string? LogoUrl,
    string? CoverImageUrl,
    string? FacebookUrl,
    string? InstagramUrl,
    string? TwitterUrl,
    string? SeoTitle,
    string? SeoDescription,
    bool IsPublished,
    DateTimeOffset CreatedDate,
    DateTimeOffset? UpdatedDate);

public sealed record RestaurantListResponse(
    Guid Id,
    string RestaurantName,
    string Slug,
    string? Description,
    string City,
    string? LogoUrl,
    bool IsPublished,
    DateTimeOffset CreatedDate);

public sealed record RestaurantListItemResponse(
    Guid Id,
    string RestaurantName,
    string Slug,
    string? Description,
    string City,
    string? LogoUrl,
    bool IsPublished,
    int ItemCount = 0,
    DateTimeOffset CreatedDate = default);

public sealed record PaginatedRestaurantResponse(
    IReadOnlyList<RestaurantListResponse> Items,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages);
