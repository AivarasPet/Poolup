using AutoMapper;
using Carpool.Application.DTOs;
using Carpool.Infrastructure.Entities;
using Infrastructure.Entities;

namespace Carpool.Infrastructure.Mappers
{
    public class InfrastructureMappingProfile : Profile
    {
        public InfrastructureMappingProfile()
        {
            // Entity to Application Service DTO mappings for efficient queries
            CreateMap<MessageEntity, MessageServiceDto>()
                .ForMember(dest => dest.ConversationId, opt => opt.MapFrom(src => src.ConversationId));
            
            // User-related mappings
            CreateMap<UserEntity, UserPreviewServiceDto>()
                .ForMember(dest => dest.Info, opt => opt.MapFrom(src => src.Info))
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => new UserRatingServiceDto 
                { 
                    Average = src.Rating, 
                    Count = src.RatingCount 
                }));
            CreateMap<UserInfoEntity, UserInfoServiceDto>();
            
            // UserReview mappings (basic fields only, author info handled separately)
            CreateMap<UserReviewEntity, UserReviewListItemServiceDto>()
                .ForMember(dest => dest.AuthorFirstName, opt => opt.Ignore())
                .ForMember(dest => dest.AuthorLastName, opt => opt.Ignore());
            
            // Location mappings
            CreateMap<LocationEntity, LocationServiceDto>()
                .ForMember(dest => dest.Coordinates, opt => opt.MapFrom(src => new CoordinatesServiceDto
                {
                    Latitude = src.Latitude,
                    Longitude = src.Longitude
                }));
        }
    }
}