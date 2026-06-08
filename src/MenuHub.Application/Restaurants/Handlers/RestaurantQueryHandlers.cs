using MediatR;
using AutoMapper;
using MenuHub.Application.Common.Interfaces;
using MenuHub.Application.Restaurants.Queries;
using MenuHub.Application.Restaurants;

namespace MenuHub.Application.Restaurants.Handlers;

public sealed class GetRestaurantByIdQueryHandler : IRequestHandler<GetRestaurantByIdQuery, RestaurantResponse?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetRestaurantByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<RestaurantResponse?> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(request.Id, cancellationToken);
        return restaurant is null ? null : _mapper.Map<RestaurantResponse>(restaurant);
    }
}

public sealed class GetRestaurantBySlugQueryHandler : IRequestHandler<GetRestaurantBySlugQuery, RestaurantResponse?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetRestaurantBySlugQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<RestaurantResponse?> Handle(GetRestaurantBySlugQuery request, CancellationToken cancellationToken)
    {
        var restaurants = await _unitOfWork.Restaurants.ListAsync(r => r.Slug == request.Slug, cancellationToken);
        var restaurant = restaurants.FirstOrDefault();
        return restaurant is null ? null : _mapper.Map<RestaurantResponse>(restaurant);
    }
}

public sealed class GetRestaurantsQueryHandler : IRequestHandler<GetRestaurantsQuery, PaginatedRestaurantResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetRestaurantsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PaginatedRestaurantResponse> Handle(GetRestaurantsQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Restaurants.Query();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLowerInvariant();
            query = query.Where(r => 
                r.RestaurantName.ToLower().Contains(searchTerm) ||
                r.Description!.ToLower().Contains(searchTerm) ||
                r.City.ToLower().Contains(searchTerm));
        }

        query = (request.SortBy?.ToLowerInvariant()) switch
        {
            "name" => request.SortDescending ? query.OrderByDescending(r => r.RestaurantName) : query.OrderBy(r => r.RestaurantName),
            "city" => request.SortDescending ? query.OrderByDescending(r => r.City) : query.OrderBy(r => r.City),
            "created" => request.SortDescending ? query.OrderByDescending(r => r.CreatedDate) : query.OrderBy(r => r.CreatedDate),
            _ => request.SortDescending ? query.OrderByDescending(r => r.RestaurantName) : query.OrderBy(r => r.RestaurantName)
        };

        var totalCount = query.Count();
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Max(1, Math.Min(100, request.PageSize));
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var restaurants = query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var items = _mapper.Map<List<RestaurantListResponse>>(restaurants);

        return new PaginatedRestaurantResponse(items, totalCount, pageNumber, pageSize, totalPages);
    }
}
