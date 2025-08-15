using Carpool.Application.Interfaces;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;
using Carpool.Domain.Enum;
using Carpool.Application.Queries;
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
        public async Task<IActionResult> Create(
            [FromBody] TripReservationSaveDto tripReservationSaveDto
        )
        {
            TripReservation tripReservation =
                tripReservationSaveDto.Id > 0
                    ? new TripReservation(tripReservationSaveDto.Id)
                    {
                        Seats = tripReservationSaveDto.Seats,
                    }
                    : new TripReservation(
                        tripReservationSaveDto.TripId,
                        tripReservationSaveDto.Seats
                    );

            tripReservation.UserId = _userTokenService.UserId;
            var result = await _tripReservationService.AddTripReservation(tripReservation);

            if (result.ErrorCode != null)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode.Value));
            }

            // TODO: return properly
            if (result.Result!.Status != ReservationStatus.Pending)
            {
                return StatusCode(500, "Reservation status should be Pending after creation");
            }

            TripReservationDto tripReservationDto = new()
            {
                Id = result.Result!.Id,
                Status = result.Result.Status,
                Seats = result.Result.Seats,
            };

            return Ok(tripReservationDto);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] ReservationStatusUpdateDto statusUpdateDto)
        {
            // Validate that the status is a valid enum value (excluding None)
            if (!System.Enum.IsDefined(typeof(ReservationStatus), statusUpdateDto.Status) || statusUpdateDto.Status == ReservationStatus.None)
            {
                return BadRequest(new { 
                    errorCode = "InvalidReservationStatus", 
                    errorMessage = "Invalid reservation status. Valid values are: Pending (1), Approved (2), Declined (3), Revoked (4), Expired (5)" 
                });
            }

            TripReservationStatueUpdate statusUpdate = new()
            {
                ReservationStatus = statusUpdateDto.Status,
                TripReservationId = id,
            };

            var result = await _tripReservationService.UpdateStatus(statusUpdate, _userTokenService.UserId);

            if (!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            return Ok(result.Result);
        }
    }
}
