using Carpool.Application.Interfaces;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using CarPool.Api.DTOs.TripReservation;
using CarPool.Api.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("api/trip-reservation")]
    [ApiController]
    [Authorize]
    public class TripReservationApiController : ControllerBase
    {
        private readonly ITripReservationService _tripReservationService;
        private readonly IUserTokenService _userTokenService;

        public TripReservationApiController(ITripReservationService tripReservationService, IUserTokenService userTokenService)
        {
            _tripReservationService = tripReservationService;
            _userTokenService = userTokenService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation([FromBody] TripReservationRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ErrorResponseFactory.Get(Enum.CarpoolApiErrorCodes.InvalidModel, ModelState?.ToString() ?? ""));
            }

            var tripReservation = new TripReservation(request.TripId, request.PassengerCount)
            {
                UserId = _userTokenService.UserId
            };

            var result = await _tripReservationService.AddTripReservationWithMessage(tripReservation, request.Message ?? "");

            if (result.ErrorCode != null)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode.Value));
            }

            var tripReservationDto = new TripReservationDto
            {
                Id = result.Result!.Id,
                Status = result.Result.Status,
                Seats = result.Result.Seats,
            };

            return Ok(tripReservationDto);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateReservationStatus(int id, [FromBody] ReservationStatusUpdateDto statusUpdate)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ErrorResponseFactory.Get(Enum.CarpoolApiErrorCodes.InvalidModel, ModelState?.ToString() ?? ""));
            }

            var tripStatusUpdate = new TripReservationStatueUpdate
            {
                ReservationStatus = statusUpdate.Status,
                TripReservationId = id,
            };

            var result = await _tripReservationService.UpdateStatus(tripStatusUpdate, _userTokenService.UserId);

            if (!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            return Ok(result.Result);
        }

        [HttpGet]
        public async Task<IActionResult> GetReservations()
        {
            var reservations = await _tripReservationService.SearchAsync(
                new Carpool.Domain.Filters.TripReservationFilter { UserId = _userTokenService.UserId }
            );

            var reservationDtos = reservations.Select(r => new TripReservationDto
            {
                Id = r.Id,
                Status = r.Status,
                Seats = r.Seats
            }).ToList();

            return Ok(reservationDtos);
        }
    }
}