using Carpool.Application.Factories;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Carpool.Domain.SearchPredicates;
using IdGen;
using Microsoft.Extensions.Logging;

namespace Carpool.Application.Services
{
    public class TripReservationService : ITripReservationService
    {
        private readonly ITripReservationRepository _tripReservationRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IConversationRepository _conversationRepository;
        private readonly IUserTokenService _userTokenService;
        private readonly IUserReviewRepository _userReviewRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IExternalEventProducer<Message> _externalEventProducer;
        private readonly ILogger<TripReservationService> _logger;
        private readonly IdGenerator _idGenerator; // TODO: Probably should be in Infrastructure for clean architecture
        private const int _minutesBeforeRevokeIsDisallowed = 10;

        public TripReservationService(
            ITripReservationRepository tripReservationRepository,
            ITripRepository tripRepository,
            IUserTokenService userTokenService,
            IConversationRepository conversationRepository,
            IExternalEventProducer<Message> externalEventProducer,
            IdGenerator idGenerator,
            IUnitOfWork unitOfWork,
            IUserReviewRepository userReviewRepository,
            ILogger<TripReservationService> logger)
        {
            _tripReservationRepository = tripReservationRepository;
            _tripRepository = tripRepository;
            _userTokenService = userTokenService;
            _conversationRepository = conversationRepository;
            _externalEventProducer = externalEventProducer;
            _idGenerator = idGenerator;
            _unitOfWork = unitOfWork;
            _userReviewRepository = userReviewRepository;
            _logger = logger;
        }

        public async Task<TripReservation?> GetByIdAsync(int id)
        {
            return null;
        }

        public async Task<ServiceResult<TripReservation>> AddTripReservation(TripReservation domainObject)
        {
            List<TripReservation> reservations = (
                await _tripReservationRepository.SearchAsync(
                    new TripReservationFilter()
                    {
                        TripId = domainObject.TripId,
                        UserId = domainObject.UserId,
                    }
                )
            ).ToList();

            if (reservations.Count > 0 && domainObject.Id != reservations[0].TripId)
            {
                return new ServiceResult<TripReservation>
                {
                    ErrorCode = SystemErrorCodes.OneReservationPerTripOnly
                };
            }

            if (!domainObject.IsNew)
            {
                TripReservation tripReservation = await _tripReservationRepository.GetByIdAsync(
                    domainObject.Id
                );
                if (tripReservation.UserId != _userTokenService.UserId)
                {
                    return new ServiceResult<TripReservation>
                    {
                        ErrorCode = SystemErrorCodes.TripReservationUnauthorized
                    };
                }
            }
            else
            {
                domainObject.UserId = _userTokenService.UserId;
            }

            Trip trip = await _tripRepository.GetByIdAsync(domainObject.TripId);
            domainObject.TripId = trip.Id;
            domainObject.DriverId = trip.DriverId;

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                domainObject = await _tripReservationRepository.SaveAsync(domainObject);

                int conversationId = await _conversationRepository.GetOrCreateTripReservationConversationAsync(_userTokenService.UserId, domainObject.DriverId);

                Message message = new(_idGenerator.CreateId())
                {
                    ConversationId = conversationId,
                    Content = "",
                    MessageType = MessageType.TripReservation,
                    SenderId = _userTokenService.UserId,
                    Timestamp = DateTime.UtcNow,
                };

                await _externalEventProducer.ProduceEventAsync(ExternalEvent.TripReservationNotification, message);

                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to save trip reservation");
                return ServiceResult<TripReservation>.Error(SystemErrorCodes.FailedToAddTripReservation);
            }

            return ServiceResult<TripReservation>.Success(domainObject);
        }

        public async Task<IEnumerable<TripReservation>> SearchAsync(
            TripReservationFilter predicate
        )
        {
            return await _tripReservationRepository.SearchAsync(predicate);
        }

        public async Task<ServiceResult<bool>> UpdateStatus(TripReservationStatueUpdate tripStatusUpdate, int userId)
        {
            if (tripStatusUpdate.ReservationStatus == ReservationStatus.Revoked)
            {
                return await Revoke(tripStatusUpdate.TripReservationId, userId);
            }

            TripReservation tripReservation = await _tripReservationRepository.GetByIdAsync(
                tripStatusUpdate.TripReservationId
            );

            if (tripReservation.Status == tripStatusUpdate.ReservationStatus)
            {
                ServiceResult<bool>.Error(SystemErrorCodes.CannotUpdateTheSameStatusCode);
            }

            if (tripReservation.DriverId != _userTokenService.UserId)
            {
                return ServiceResult<bool>.Error(SystemErrorCodes.TripReservationUnauthorized);
            }

            // TODO: Status verification
            tripReservation.Status = tripStatusUpdate.ReservationStatus;
            await _tripReservationRepository.SaveAsync(tripReservation);
            return ServiceResult<bool>.Success(true);
        }

        private async Task<ServiceResult<bool>> Revoke(int tripReservationId, int userId)
        {
            var tripReservation = await _tripReservationRepository.GetByIdAsync(tripReservationId);
            if (tripReservation == null || tripReservation.UserId != userId)
            {
                return ServiceResult<bool>.Error(SystemErrorCodes.TripReservationUnauthorized);
            }


            if (tripReservation.Status == ReservationStatus.Revoked)
            {
                ServiceResult<bool>.Error(SystemErrorCodes.CannotUpdateTheSameStatusCode);
            }

            var trip = await _tripRepository.GetByIdAsync(tripReservation.TripId);
            if(trip == null)
            {
                return ServiceResult<bool>.Error(SystemErrorCodes.TripNotFound);
            }

            tripReservation.Status = ReservationStatus.Revoked;

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                if ((DateTime.UtcNow - trip.DepartureDate).TotalMinutes <= _minutesBeforeRevokeIsDisallowed)
                {
                    await _userReviewRepository.SaveAsync(UserReviewFactory.CreateAutoRevokeTooLateReview(userId, tripReservation.TripId));
                }

                await _tripReservationRepository.SaveAsync(tripReservation);
                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception)
            {
                // TODO: add logging
                await _unitOfWork.RollbackTransactionAsync();
                return ServiceResult<bool>.Error(SystemErrorCodes.FailedToInsertAutoReviewAndRevoke);
            }

            return ServiceResult<bool>.Success(true);
        }
    }
}
