using MediatR;
using FluentValidation;
using MenuHub.Application.Common.Interfaces;
using MenuHub.Application.Restaurants.Commands;
using MenuHub.Application.Restaurants.Queries;
using MenuHub.Domain.Restaurants;

namespace MenuHub.Application.Restaurants.Handlers;

public sealed class CreateRestaurantCommandHandler : IRequestHandler<CreateRestaurantCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateRestaurantRequest> _validator;
    private readonly ICurrentUserService _currentUserService;

    public CreateRestaurantCommandHandler(
        IUnitOfWork unitOfWork,
        IValidator<CreateRestaurantRequest> validator,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _currentUserService = currentUserService;
    }

    public async Task<Guid> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(request.Request, cancellationToken);
        if (!validation.IsValid)
        {
            throw new ValidationException(validation.Errors);
        }

        if (string.IsNullOrEmpty(_currentUserService.UserId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        var slug = GenerateSlug(request.Request.RestaurantName);
        
        var existingRestaurant = await _unitOfWork.Restaurants.ListAsync(r => r.Slug == slug, cancellationToken);
        if (existingRestaurant.Any())
        {
            throw new InvalidOperationException($"A restaurant with the slug '{slug}' already exists.");
        }

        var restaurant = new Restaurant
        {
            OwnerUserId = Guid.Parse(_currentUserService.UserId),
            RestaurantName = request.Request.RestaurantName,
            Slug = slug,
            Description = request.Request.Description,
            Address = request.Request.Address,
            City = request.Request.City,
            State = request.Request.State,
            Country = request.Request.Country,
            PostalCode = request.Request.PostalCode,
            PhoneNumber = request.Request.PhoneNumber,
            Email = request.Request.Email,
            Website = request.Request.Website,
            OpeningTime = request.Request.OpeningTime,
            ClosingTime = request.Request.ClosingTime,
            LogoUrl = request.Request.LogoUrl,
            CoverImageUrl = request.Request.CoverImageUrl,
            FacebookUrl = request.Request.FacebookUrl,
            InstagramUrl = request.Request.InstagramUrl,
            TwitterUrl = request.Request.TwitterUrl,
            SeoTitle = request.Request.SeoTitle,
            SeoDescription = request.Request.SeoDescription,
            IsPublished = request.Request.IsPublished
        };

        await _unitOfWork.Restaurants.AddAsync(restaurant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return restaurant.Id;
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

public sealed class UpdateRestaurantCommandHandler : IRequestHandler<UpdateRestaurantCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateRestaurantRequest> _validator;
    private readonly ICurrentUserService _currentUserService;

    public UpdateRestaurantCommandHandler(
        IUnitOfWork unitOfWork,
        IValidator<UpdateRestaurantRequest> validator,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _currentUserService = currentUserService;
    }

    public async Task<bool> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(request.Request, cancellationToken);
        if (!validation.IsValid)
        {
            throw new ValidationException(validation.Errors);
        }

        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(request.Request.Id, cancellationToken);
        if (restaurant is null)
        {
            throw new KeyNotFoundException($"Restaurant with ID {request.Request.Id} not found.");
        }

        if (!string.IsNullOrEmpty(_currentUserService.UserId))
        {
            var userId = Guid.Parse(_currentUserService.UserId);
            if (restaurant.OwnerUserId != userId)
            {
                throw new UnauthorizedAccessException("You do not have permission to update this restaurant.");
            }
        }

        restaurant.RestaurantName = request.Request.RestaurantName;
        restaurant.Description = request.Request.Description;
        restaurant.Address = request.Request.Address;
        restaurant.City = request.Request.City;
        restaurant.State = request.Request.State;
        restaurant.Country = request.Request.Country;
        restaurant.PostalCode = request.Request.PostalCode;
        restaurant.PhoneNumber = request.Request.PhoneNumber;
        restaurant.Email = request.Request.Email;
        restaurant.Website = request.Request.Website;
        restaurant.OpeningTime = request.Request.OpeningTime;
        restaurant.ClosingTime = request.Request.ClosingTime;
        restaurant.LogoUrl = request.Request.LogoUrl;
        restaurant.CoverImageUrl = request.Request.CoverImageUrl;
        restaurant.FacebookUrl = request.Request.FacebookUrl;
        restaurant.InstagramUrl = request.Request.InstagramUrl;
        restaurant.TwitterUrl = request.Request.TwitterUrl;
        restaurant.SeoTitle = request.Request.SeoTitle;
        restaurant.SeoDescription = request.Request.SeoDescription;
        restaurant.IsPublished = request.Request.IsPublished;

        _unitOfWork.Restaurants.Update(restaurant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

public sealed class DeleteRestaurantCommandHandler : IRequestHandler<DeleteRestaurantCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public DeleteRestaurantCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<bool> Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(request.Id, cancellationToken);
        if (restaurant is null)
        {
            throw new KeyNotFoundException($"Restaurant with ID {request.Id} not found.");
        }

        if (!string.IsNullOrEmpty(_currentUserService.UserId))
        {
            var userId = Guid.Parse(_currentUserService.UserId);
            if (restaurant.OwnerUserId != userId)
            {
                throw new UnauthorizedAccessException("You do not have permission to delete this restaurant.");
            }
        }

        _unitOfWork.Restaurants.Remove(restaurant);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
