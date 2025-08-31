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
                .ConstructUsing(src => new MessageResponseDto(
                    src.Id,
                    src.Content,
                    src.SenderId,
                    src.MessageType,
                    src.Timestamp,
                    src.ConversationId,
                    src.IsMine
                ));
            
            // Paged results mapping
            CreateMap<PagedListDto<MessageServiceDto>, PagedResponseDto<MessageResponseDto>>();
            CreateMap<PagedListDto<UserTripServiceDto>, PagedResponseDto<UserTripDto>>();
            CreateMap<PagedListDto<UserTripServiceDto>, PagedResponseDto<TripListItemDto>>();
            
            // Application Service DTOs to Application DTOs
            CreateMap<UserRatingServiceDto, UserRatingDto>();
            CreateMap<UserInfoServiceDto, UserInfoDto>();
            CreateMap<UserPreviewServiceDto, UserPreviewDto>();
            CreateMap<LocationServiceDto, LocationDto>()
                .ConstructUsing(src => new LocationDto(src.Id, src.Name ?? string.Empty, 
                    src.Coordinates != null ? new CoordinatesDto(src.Coordinates.Latitude, src.Coordinates.Longitude) : new CoordinatesDto(0, 0)));
            CreateMap<CoordinatesServiceDto, CoordinatesDto>()
                .ConstructUsing(src => new CoordinatesDto(src.Latitude, src.Longitude));
            CreateMap<UserTripServiceDto, UserTripDto>();
            CreateMap<UserTripServiceDto, TripListItemDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.TripId))
                .ForMember(dest => dest.IsMine, opt => opt.MapFrom(src => src.IsDriver));
            CreateMap<TripLocationServiceDto, TripLocationDto>()
                .ConstructUsing(src => new TripLocationDto(src.Id, src.Name ?? string.Empty, new CoordinatesDto(src.Coordinates.Latitude, src.Coordinates.Longitude)));
            CreateMap<TripReservationViewServiceDto, TripReservationViewDto>();
            CreateMap<ConversationListItemServiceDto, ConversationListItemDto>();
            CreateMap<MessageServiceDto, MessageDto>();
            CreateMap<PagedListDto<ConversationListItemServiceDto>, PagedListDto<ConversationListItemDto>>();
        }
    }
}