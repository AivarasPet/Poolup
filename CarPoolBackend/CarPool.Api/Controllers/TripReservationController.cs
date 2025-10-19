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
using CarPool.Api.Enum;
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
        private readonly ILogger<TripReservationController> _logger;

        public TripReservationController(ITripReservationService tripReservationService, IUserTokenService userTokenService, ILogger<TripReservationController> logger)
        {
            _tripReservationService = tripReservationService;
            _userTokenService = userTokenService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] TripReservationSaveDto tripReservationSaveDto
        )
        {
            try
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

                if (result.Result!.Status != ReservationStatus.Pending)
                {
                    _logger.LogWarning("Trip reservation created with unexpected status {Status} for user {UserId}, trip {TripId}", 
                        result.Result.Status, _userTokenService.UserId, tripReservationSaveDto.TripId);
                    return BadRequest(ErrorResponseFactory.Get(CarpoolApiErrorCodes.FailedToAddTripReservation));
                }

                // Return the reservation data that matches test expectations
                return Ok(new { 
                    id = result.Result.Id,
                    seats = result.Result.Seats,
                    status = result.Result.Status.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create trip reservation for user {UserId}, trip {TripId}", 
                    _userTokenService.UserId, tripReservationSaveDto.TripId);
                
                return BadRequest(ErrorResponseFactory.Get(CarpoolApiErrorCodes.FailedToAddTripReservation));
            }
        }


        [HttpGet("by-trip/{tripId}")]
        public async Task<IActionResult> GetByTripId(int tripId)
        {
            var reservation = await _tripReservationService.GetUserReservationForTripAsync(tripId, _userTokenService.UserId);

            if (reservation == null)
            {
                return NotFound();
            }

            return Ok(new
            {
                id = reservation.Id,
                tripId = reservation.TripId,
                seats = reservation.Seats,
                status = reservation.Status.ToString(),
                reservationDate = reservation.ReservationDate,
                userId = reservation.UserId
            });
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
