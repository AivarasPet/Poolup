using CarPool.Api.DTOs.Trip;
using CarPool.Api.DTOs.TripReservation;
using Carpool.Application.Interfaces;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CarPool.Api.Mappers;
using Carpool.Application.Services;

namespace CarPool.Api.Controllers
{
    [Route("api/trip-reservations")]
    [ApiController]
    [Authorize]
    public class TripReservationsController : ControllerBase
    {
        private readonly ITripReservationService _tripReservationService;

        public TripReservationsController(ITripReservationService tripReservationService)
        {
            _tripReservationService = tripReservationService;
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

            var result = await _tripReservationService.SaveAsync(tripReservation);

            if (result.Error != null)
            {
                return BadRequest(ErrorResponseFactory.Get(result.Error.Value));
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
        public async Task<IActionResult> AcceptReservation(
            [FromBody] ReservationStatusUpdateDto reservationStatusUpdateDto
        )
        {
            TripReservationStatueUpdate statusUpdate = new()
            {
                ReservationStatus = reservationStatusUpdateDto.Status,
                TripReservationId = reservationStatusUpdateDto.Id,
            };

            await _tripReservationService.UpdateStatus(statusUpdate);

            return Ok();
        }
    }
}
