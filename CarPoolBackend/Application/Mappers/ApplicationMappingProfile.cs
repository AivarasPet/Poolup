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
            CreateMap<SendMessageCommand, Message>()
                .ConstructUsing(src => new Message(0)); // Use 0 as default id, will be updated by repository
            
            // Domain Models to Service DTOs
            CreateMap<UserInfo, UserInfoServiceDto>();
            CreateMap<Car, CarServiceDto>();
            CreateMap<Message, MessageServiceDto>();
            
            // Additional Service DTOs for Infrastructure layer
            CreateMap<UserPreviewServiceDto, Carpool.Domain.Dto.UserPreviewDto>()
                .ConstructUsing(src => new Carpool.Domain.Dto.UserPreviewDto(
                    src.Id,
                    new Carpool.Domain.Dto.UserInfoDto
                    {
                        FirstName = src.Info.FirstName,
                        LastName = src.Info.LastName,
                        ProfileUrl = src.Info.ProfileUrl,
                        BirthDate = src.Info.BirthDate
                    },
                    new Carpool.Domain.Dto.UserRatingDto
                    {
                        Average = src.Rating.Average,
                        Count = src.Rating.Count
                    }));
            CreateMap<UserRatingServiceDto, Carpool.Domain.Dto.UserRatingDto>();
        }
    }
}