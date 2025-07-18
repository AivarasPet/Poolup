using Carpool.Application.Interfaces;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Dto.Trips;
using Carpool.Domain.Enum;
using Carpool.Domain.Filters;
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

        [HttpPost("reserve-seats")]
        public async Task<IActionResult> ReserveSeats(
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
                })
                .ToList();

            return Ok(list);
        }

        [HttpPost("{id}/revoke")]
        public async Task<IActionResult> RevokeReservation(int id)
        {
            TripReservationStatueUpdate statusUpdate = new()
            {
                ReservationStatus = ReservationStatus.Revoked,
                TripReservationId = id,
            };

            var result = await _tripReservationService.UpdateStatus(statusUpdate, _userTokenService.UserId);

            if (!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            return Ok(result.Result);
        }

        [HttpPost("{id}/accept")]
        public async Task<IActionResult> AcceptReservation(int id)
        {
            TripReservationStatueUpdate statusUpdate = new()
            {
                ReservationStatus = ReservationStatus.Approved,
                TripReservationId = id,
            };

            var result = await _tripReservationService.UpdateStatus(statusUpdate, _userTokenService.UserId);

            if (!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            return Ok(result.Result);
        }

        [HttpPost("{id}/reject")]
        public async Task<IActionResult> RejectReservation(int id)
        {
            TripReservationStatueUpdate statusUpdate = new()
            {
                ReservationStatus = ReservationStatus.Declined,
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
