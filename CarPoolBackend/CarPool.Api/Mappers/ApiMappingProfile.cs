using AutoMapper;
using CarPool.Api.DTOs.Responses;
using CarPool.Api.DTOs.User;
using CarPool.Api.DTOs.Car;
using Carpool.Application.DTOs;
using Carpool.Domain.Dto;

namespace CarPool.Api.Mappers
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            // API DTOs to Application Command DTOs
            CreateMap<UserInfoSaveDto, SaveUserInfoCommand>();
            CreateMap<CarSaveDto, SaveCarCommand>();
            CreateMap<SendMessageDto, SendMessageCommand>();
            
            // Application Service DTOs to API Response DTOs
            CreateMap<UserInfoServiceDto, UserInfoResponseDto>();
            CreateMap<CarServiceDto, CarResponseDto>();
            CreateMap<CarServiceDto, CarDto>();
            CreateMap<MessageServiceDto, MessageResponseDto>();
            
            // Paged results mapping
            CreateMap<PagedResult<MessageServiceDto>, PagedResponseDto<MessageResponseDto>>();
            
            // Application Service DTOs to Domain DTOs (for backward compatibility during migration)
            CreateMap<UserRatingServiceDto, Carpool.Domain.Dto.UserRatingDto>();
            CreateMap<UserInfoServiceDto, Carpool.Domain.Dto.UserInfoDto>();
            CreateMap<UserPreviewServiceDto, Carpool.Domain.Dto.UserPreviewDto>();
            CreateMap<LocationServiceDto, Carpool.Domain.Dto.LocationDto>();
            CreateMap<CoordinatesServiceDto, Carpool.Domain.Dto.CoordinatesDto>();
            CreateMap<UserTripServiceDto, Carpool.Domain.Dto.Trips.UserTripDto>();
            CreateMap<TripLocationServiceDto, Carpool.Domain.Dto.Trips.TripLocationDto>();
            CreateMap<TripReservationViewServiceDto, Carpool.Domain.Dto.TripReservationViewDto>();
            CreateMap<ConversationListItemServiceDto, Carpool.Domain.Dto.ConversationListItemDto>();
            CreateMap<MessageServiceDto, Carpool.Domain.Dto.MessageDto>();
            CreateMap<PagedResult<ConversationListItemServiceDto>, Carpool.Domain.Dto.PagedListDto<Carpool.Domain.Dto.ConversationListItemDto>>()
                .ForMember(dest => dest.CurrentPage, opt => opt.MapFrom(src => src.Page))
                .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src.Items));
        }
    }
}