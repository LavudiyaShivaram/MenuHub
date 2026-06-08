using AutoMapper;
using MenuHub.Domain.Restaurants;

namespace MenuHub.Application.Restaurants;

public sealed class RestaurantMappingProfile : Profile
{
    public RestaurantMappingProfile()
    {
        CreateMap<CreateRestaurantRequest, Restaurant>()
            .ForMember(dest => dest.RestaurantName, opt => opt.MapFrom(src => src.RestaurantName))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.Ignore())
            .ForMember(dest => dest.OwnerUserId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedBy, opt => opt.Ignore());

        CreateMap<UpdateRestaurantRequest, Restaurant>()
            .ForMember(dest => dest.RestaurantName, opt => opt.MapFrom(src => src.RestaurantName))
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedBy, opt => opt.Ignore())
            .ForMember(dest => dest.OwnerUserId, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.Ignore());

        CreateMap<Restaurant, RestaurantResponse>()
            .ForMember(dest => dest.RestaurantName, opt => opt.MapFrom(src => src.RestaurantName));

        CreateMap<Restaurant, RestaurantListResponse>()
            .ForMember(dest => dest.RestaurantName, opt => opt.MapFrom(src => src.RestaurantName));

        CreateMap<Restaurant, RestaurantListItemResponse>()
            .ForMember(dest => dest.RestaurantName, opt => opt.MapFrom(src => src.RestaurantName));
    }
}
