using AutoMapper;
using Carpool.Application.DTOs;
using Carpool.Domain.DomainObjects;

namespace Carpool.Application.Mappers
{
    public class ApplicationMappingProfile : Profile
    {
        public ApplicationMappingProfile()
        {
            // Command DTOs to Domain Models
            CreateMap<SaveUserInfoCommand, UserInfo>()
                .ForMember(dest => dest.ProfileUrlOverrideOnLogin,
                    opt => opt.MapFrom(src => src.ProfileUrlOverrideOnLogin ?? true));
            CreateMap<SaveCarCommand, Car>();
            CreateMap<SendMessageCommand, Message>();

            // Domain Models to Service DTOs
            CreateMap<UserInfo, UserInfoServiceDto>();
            CreateMap<Car, CarServiceDto>();
            CreateMap<Message, MessageServiceDto>();

            // Additional Service DTOs for Infrastructure layer
            CreateMap<UserPreviewServiceDto, UserPreviewDto>()
                .ConstructUsing(src => new UserPreviewDto(
                    src.Id,
                    new UserInfoDto(
                        src.Info.FirstName,
                        src.Info.LastName,
                        src.Info.ProfileUrl,
                        src.Info.BirthDate
                    ),
                    new UserRatingDto(src.Rating.Average, src.Rating.Count)
                ));
            CreateMap<UserRatingServiceDto, UserRatingDto>();
        }
    }
}
