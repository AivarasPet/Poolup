using Carpool.Application.Interfaces;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
using CarPool.Api.DTOs.Trip;
using CarPool.Api.DTOs.TripReservation;
using CarPool.Api.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("api/trip-reservations")]
    [ApiController]
    [Authorize]
    public class TripReservationController : ControllerBase
    {
        private readonly ITripReservationService _tripReservationService;
        private readonly IUserTokenService _userTokenService;

        public TripReservationController(ITripReservationService tripReservationService, IUserTokenService userTokenService)
        {
            _tripReservationService = tripReservationService;
            _userTokenService = userTokenService;
        }

        [HttpPost]
        public async Task<IActionResult> ReserveSeats(
            [FromBody] TripReservationSaveDto tripReservationSaveDto
        )
        {
            TripReservation tripReservation =
                tripReservationSaveDto.Id != null
                    ? new TripReservation(tripReservationSaveDto.Id.Value)
                    {
                        DestinationCity = tripReservationSaveDto.DestinationCity,
                        OriginCity = tripReservationSaveDto.OriginCity,
                        Seats = tripReservationSaveDto.Seats,
                    }
                    : new TripReservation(
                        tripReservationSaveDto.TripId,
                        tripReservationSaveDto.Seats
                    )
                    {
                        DestinationCity = tripReservationSaveDto.DestinationCity,
                        OriginCity = tripReservationSaveDto.OriginCity,
                    };

            tripReservation.WillPickUpUser = tripReservationSaveDto.WillPickUpUser;
            tripReservation.WillDropOffUser = tripReservationSaveDto.WillDropOffUser;
            tripReservation.UserOriginAddress = tripReservationSaveDto.UserOrigin.Address;
            tripReservation.UserOriginLatitude = tripReservationSaveDto.UserOrigin.LatLng.Latitude;
            tripReservation.UserOriginLongitude = tripReservationSaveDto
                .UserOrigin
                .LatLng
                .Longitude;
            tripReservation.UserDestinationAddress = tripReservationSaveDto.UserDestination.Address;
            tripReservation.UserDestinationLatitude = tripReservationSaveDto
                .UserDestination
                .LatLng
                .Latitude;
            tripReservation.UserDestinationLongitude = tripReservationSaveDto
                .UserDestination
                .LatLng
                .Longitude;

            var result = await _tripReservationService.AddTripReservation(tripReservation);

            if (result.ErrorCode != null)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode.Value));
            }

            TripReservationDto tripReservationDto = new()
            {
                Id = result.Result!.Id,
                OriginCity = tripReservation.OriginCity,
                DestinationCity = tripReservation.DestinationCity,
            };

            return Ok(tripReservationDto);
        }

        [HttpGet]
        public async Task<ActionResult<List<TripListItemDto>>> List(
            [FromQuery] TripSearchDto tripSearchDto
        )
        {
            IEnumerable<TripReservation> fetchedItems = await _tripReservationService.SearchAsync(
                new TripReservationFilter() { TripId = tripSearchDto.TripId }
            );

            List<TripReservationListItemDto> list = fetchedItems
                .Select(q => new TripReservationListItemDto()
                {
                    Id = q.Id,
                    OriginCity = q.OriginCity,
                    DestinationCity = q.DestinationCity,
                })
                .ToList();

            return Ok(list);
        }

        [HttpPost("status-update")]
        public async Task<IActionResult> UpdateReservationStatus(
            [FromBody] ReservationStatusUpdateDto reservationStatusUpdateDto
        )
        {
            TripReservationStatueUpdate statusUpdate = new()
            {
                ReservationStatus = reservationStatusUpdateDto.Status,
                TripReservationId = reservationStatusUpdateDto.Id,
            };

            await _tripReservationService.UpdateStatus(statusUpdate, _userTokenService.UserId);

            return Ok();
        }
    }
}
