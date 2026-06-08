using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MenuHub.Application.Common.Models;
using MenuHub.Application.Restaurants;
using MenuHub.Application.Restaurants.Commands;
using MenuHub.Application.Restaurants.Queries;
using MenuHub.Persistence.Seeding;

namespace MenuHub.Api.Controllers;

/// <summary>
/// Restaurant management endpoints
/// </summary>
[ApiController]
[Route("api/restaurants")]
[Authorize]
public sealed class RestaurantsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RestaurantsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Create a new restaurant
    /// </summary>
    /// <param name="request">Restaurant creation details</param>
    /// <returns>Created restaurant ID</returns>
    [HttpPost]
    [Authorize(Roles = $"{Roles.RestaurantOwner},{Roles.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateRestaurant(CreateRestaurantRequest request)
    {
        try
        {
            var restaurantId = await _mediator.Send(new CreateRestaurantCommand(request), HttpContext.RequestAborted);
            return CreatedAtAction(nameof(GetRestaurantById), new { id = restaurantId },
                ApiResponse<Guid>.Ok(restaurantId, "Restaurant created successfully."));
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(ApiResponse<Guid>.Fail(
                "Restaurant creation request is invalid.",
                ex.Errors.Select(e => e.ErrorMessage).ToArray()));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<Guid>.Fail(ex.Message));
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(ApiResponse<Guid>.Fail("User is not authenticated."));
        }
    }

    /// <summary>
    /// Update an existing restaurant
    /// </summary>
    /// <param name="id">Restaurant ID</param>
    /// <param name="request">Updated restaurant details</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = $"{Roles.RestaurantOwner},{Roles.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> UpdateRestaurant(Guid id, UpdateRestaurantRequest request)
    {
        if (id != request.Id)
        {
            return BadRequest(ApiResponse<object>.Fail("Restaurant ID in URL does not match request body."));
        }

        try
        {
            await _mediator.Send(new UpdateRestaurantCommand(request), HttpContext.RequestAborted);
            return Ok(ApiResponse<object>.Ok(null, "Restaurant updated successfully."));
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(ApiResponse<object>.Fail(
                "Restaurant update request is invalid.",
                ex.Errors.Select(e => e.ErrorMessage).ToArray()));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Fail(ex.Message));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    /// <summary>
    /// Delete a restaurant
    /// </summary>
    /// <param name="id">Restaurant ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = $"{Roles.RestaurantOwner},{Roles.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteRestaurant(Guid id)
    {
        try
        {
            await _mediator.Send(new DeleteRestaurantCommand(id), HttpContext.RequestAborted);
            return Ok(ApiResponse<object>.Ok(null, "Restaurant deleted successfully."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Fail(ex.Message));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    /// <summary>
    /// Get all restaurants with pagination and search
    /// </summary>
    /// <param name="searchTerm">Optional search term (name, description, city)</param>
    /// <param name="sortBy">Sort field: name, city, or created (default: name)</param>
    /// <param name="sortDescending">Sort in descending order</param>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10, max: 100)</param>
    /// <returns>Paginated list of restaurants</returns>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PaginatedRestaurantResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PaginatedRestaurantResponse>>> GetRestaurants(
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? sortBy = "Name",
        [FromQuery] bool sortDescending = false,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _mediator.Send(
            new GetRestaurantsQuery(searchTerm, sortBy, sortDescending, pageNumber, pageSize),
            HttpContext.RequestAborted);

        return Ok(ApiResponse<PaginatedRestaurantResponse>.Ok(result, "Restaurants retrieved successfully."));
    }

    /// <summary>
    /// Get a specific restaurant by ID
    /// </summary>
    /// <param name="id">Restaurant ID</param>
    /// <returns>Restaurant details</returns>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<RestaurantResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<RestaurantResponse>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<RestaurantResponse>>> GetRestaurantById(Guid id)
    {
        var restaurant = await _mediator.Send(new GetRestaurantByIdQuery(id), HttpContext.RequestAborted);
        if (restaurant is null)
        {
            return NotFound(ApiResponse<RestaurantResponse>.Fail($"Restaurant with ID {id} not found."));
        }

        return Ok(ApiResponse<RestaurantResponse>.Ok(restaurant, "Restaurant retrieved successfully."));
    }

    /// <summary>
    /// Get a restaurant by slug
    /// </summary>
    /// <param name="slug">Restaurant slug</param>
    /// <returns>Restaurant details</returns>
    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<RestaurantResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<RestaurantResponse>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<RestaurantResponse>>> GetRestaurantBySlug(string slug)
    {
        var restaurant = await _mediator.Send(new GetRestaurantBySlugQuery(slug), HttpContext.RequestAborted);
        if (restaurant is null)
        {
            return NotFound(ApiResponse<RestaurantResponse>.Fail($"Restaurant with slug '{slug}' not found."));
        }

        return Ok(ApiResponse<RestaurantResponse>.Ok(restaurant, "Restaurant retrieved successfully."));
    }
}
