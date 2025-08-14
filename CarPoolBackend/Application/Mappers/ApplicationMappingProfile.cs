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
            CreateMap<SaveUserInfoCommand, UserInfo>();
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
                    new UserInfoDto
                    {
                        FirstName = src.Info.FirstName,
                        LastName = src.Info.LastName,
                        ProfileUrl = src.Info.ProfileUrl,
                        BirthDate = src.Info.BirthDate
                    },
                    new UserRatingDto
                    {
                        Average = src.Rating.Average,
                        Count = src.Rating.Count
                    }));
            CreateMap<UserRatingServiceDto, UserRatingDto>();
        }
    }
}