using AutoMapper;
using CarPool.Api.DTOs.Responses;
using CarPool.Api.DTOs.User;
using CarPool.Api.DTOs.Car;
using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;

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
            CreateMap<CarServiceDto, CarPool.Api.DTOs.Car.CarDto>();
            CreateMap<MessageServiceDto, MessageResponseDto>()
                .ForMember(dest => dest.IsMy, opt => opt.Ignore());
            
            // Paged results mapping
            CreateMap<PagedResult<MessageServiceDto>, PagedResponseDto<MessageResponseDto>>();
            
            // Application Service DTOs to Application DTOs
            CreateMap<UserRatingServiceDto, UserRatingDto>();
            CreateMap<UserInfoServiceDto, UserInfoDto>();
            CreateMap<UserPreviewServiceDto, UserPreviewDto>();
            CreateMap<LocationServiceDto, LocationDto>();
            CreateMap<CoordinatesServiceDto, CoordinatesDto>();
            CreateMap<UserTripServiceDto, UserTripDto>();
            CreateMap<TripLocationServiceDto, TripLocationDto>();
            CreateMap<TripReservationViewServiceDto, TripReservationViewDto>();
            CreateMap<ConversationListItemServiceDto, ConversationListItemDto>();
            CreateMap<MessageServiceDto, MessageDto>();
            CreateMap<PagedResult<ConversationListItemServiceDto>, PagedListDto<ConversationListItemDto>>()
                .ForMember(dest => dest.CurrentPage, opt => opt.MapFrom(src => src.Page))
                .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src.Items));
        }
    }
}