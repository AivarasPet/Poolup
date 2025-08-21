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
                .ConstructUsing(src => new UserPreviewServiceDto(
                    src.Id,
                    src.Info != null ? new UserInfoServiceDto
                    {
                        Id = 0, // UserInfoEntity doesn't have Id field
                        UserId = src.Info.UserId,
                        FirstName = src.Info.FirstName,
                        LastName = src.Info.LastName,
                        ProfileUrl = src.Info.ProfileUrl,
                        BirthDate = src.Info.BirthDate,
                        CreatedAt = DateTime.UtcNow, // Default value
                        UpdatedAt = DateTime.UtcNow  // Default value
                    } : new UserInfoServiceDto
                    {
                        Id = 0,
                        UserId = src.Id,
                        FirstName = "Unknown",
                        LastName = "User",
                        ProfileUrl = null,
                        BirthDate = DateTime.UtcNow.AddYears(-25),
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new UserRatingServiceDto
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