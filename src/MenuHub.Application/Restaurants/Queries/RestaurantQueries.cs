using MediatR;

namespace MenuHub.Application.Restaurants.Queries;

public sealed record GetRestaurantByIdQuery(Guid Id) : IRequest<RestaurantResponse?>;

public sealed record GetRestaurantBySlugQuery(string Slug) : IRequest<RestaurantResponse?>;

public sealed record GetRestaurantsQuery(
    string? SearchTerm = null,
    string? SortBy = "Name",
    bool SortDescending = false,
    int PageNumber = 1,
    int PageSize = 10) : IRequest<PaginatedRestaurantResponse>;
