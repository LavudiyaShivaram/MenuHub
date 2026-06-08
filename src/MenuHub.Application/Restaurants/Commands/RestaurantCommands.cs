using MediatR;

namespace MenuHub.Application.Restaurants.Commands;

public sealed record CreateRestaurantCommand(CreateRestaurantRequest Request) : IRequest<Guid>;

public sealed record UpdateRestaurantCommand(UpdateRestaurantRequest Request) : IRequest<bool>;

public sealed record DeleteRestaurantCommand(Guid Id) : IRequest<bool>;
