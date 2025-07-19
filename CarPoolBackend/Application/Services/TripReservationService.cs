using Carpool.Application.Factories;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Enum;
using Carpool.Domain.Filters;
using IdGen;
using Microsoft.Extensions.Logging;

namespace Carpool.Application.Services
{
    public class TripReservationService : ITripReservationService
    {
        private readonly IActiveTripReservationRepository _activeTripReservationRepository;
        private readonly IActiveTripRepository _activeTripRepository;
        private readonly IConversationRepository _conversationRepository;
        private readonly IUserTokenService _userTokenService;
        private readonly IUserReviewRepository _userReviewRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IExternalEventProducer<Message> _externalEventProducer;
        private readonly ILogger<TripReservationService> _logger;
        private readonly IBigIntIdGenerator _bigIntIdGenerator;
        private const int _minutesBeforeRevokeIsDisallowed = 10;

        public TripReservationService(
            IActiveTripReservationRepository activeTripReservationRepository,
            IActiveTripRepository activeTripRepository,
            IUserTokenService userTokenService,
            IConversationRepository conversationRepository,
            IExternalEventProducer<Message> externalEventProducer,
            IUnitOfWork unitOfWork,
            IUserReviewRepository userReviewRepository,
            ILogger<TripReservationService> logger,
            IBigIntIdGenerator bigIntIdGenerator)
        {
            _activeTripReservationRepository = activeTripReservationRepository;
            _activeTripRepository = activeTripRepository;
            _userTokenService = userTokenService;
            _conversationRepository = conversationRepository;
            _externalEventProducer = externalEventProducer;
            _unitOfWork = unitOfWork;
            _userReviewRepository = userReviewRepository;
            _logger = logger;
            _bigIntIdGenerator = bigIntIdGenerator;
        }

        public async Task<ServiceResult<TripReservation>> AddTripReservation(TripReservation domainObject)
        {
            List<TripReservation> reservations = (
                await _activeTripReservationRepository.SearchAsync(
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

            if (!domainObject.IsNew && domainObject.Id > 0)
            {
                TripReservation? tripReservation = await _activeTripReservationRepository.GetByIdAsync(
                    domainObject.Id
                );
                if (tripReservation == null)
                {
                    return new ServiceResult<TripReservation>
                    {
                        ErrorCode = SystemErrorCodes.TripReservationUnauthorized
                    };
                }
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
                domainObject.Status = ReservationStatus.Pending;
            }

            Trip? trip = await _activeTripRepository.GetByIdAsync(domainObject.TripId);
            if (trip == null)
            {
                return new ServiceResult<TripReservation>
                {
                    ErrorCode = SystemErrorCodes.TripNotFound
                };
            }
            domainObject.TripId = trip.Id;

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                domainObject = await _activeTripReservationRepository.SaveAsync(domainObject);

                int conversationId = await _conversationRepository.GetOrCreateConversationForTripReservationAsync(_userTokenService.UserId, domainObject.TripId);

                Message message = new(_bigIntIdGenerator.CreateId())
                {
                    ConversationId = conversationId,
                    Content = "",
                    MessageType = MessageType.TripReservation,
                    SenderId = _userTokenService.UserId,
                    Timestamp = DateTime.UtcNow,
                };

                await _externalEventProducer.ProduceEventAsync(ExternalEvent.UserMessage, message);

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

        public async Task<ServiceResult<TripReservation>> AddTripReservationWithMessage(TripReservation domainObject, string message)
        {
            List<TripReservation> reservations = (
                await _activeTripReservationRepository.SearchAsync(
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

            if (!domainObject.IsNew && domainObject.Id > 0)
            {
                TripReservation? tripReservation = await _activeTripReservationRepository.GetByIdAsync(
                    domainObject.Id
                );
                if (tripReservation == null)
                {
                    return new ServiceResult<TripReservation>
                    {
                        ErrorCode = SystemErrorCodes.TripReservationUnauthorized
                    };
                }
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
                domainObject.Status = ReservationStatus.Pending;
            }

            Trip? trip = await _activeTripRepository.GetByIdAsync(domainObject.TripId);
            if (trip == null)
            {
                return new ServiceResult<TripReservation>
                {
                    ErrorCode = SystemErrorCodes.TripNotFound
                };
            }
            domainObject.TripId = trip.Id;

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                int conversationId = await _conversationRepository.GetOrCreateConversationForTripReservationAsync(_userTokenService.UserId, domainObject.TripId);

                // Create message with proper content and assign ID to reservation
                long messageId = _bigIntIdGenerator.CreateId();
                domainObject.MessageId = messageId;

                Message reservationMessage = new(messageId)
                {
                    ConversationId = conversationId,
                    Content = message, // Use the actual message content
                    MessageType = MessageType.TripReservation,
                    SenderId = _userTokenService.UserId,
                    Timestamp = DateTime.UtcNow,
                };

                // Save the reservation with the message ID
                domainObject = await _activeTripReservationRepository.SaveAsync(domainObject);

                // Produce the message to Kafka for insertion
                await _externalEventProducer.ProduceEventAsync(ExternalEvent.UserMessage, reservationMessage);

                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to save trip reservation with message");
                return ServiceResult<TripReservation>.Error(SystemErrorCodes.FailedToAddTripReservation);
            }

            return ServiceResult<TripReservation>.Success(domainObject);
        }

        public async Task<IEnumerable<TripReservation>> SearchAsync(
            TripReservationFilter predicate
        )
        {
            return await _activeTripReservationRepository.SearchAsync(predicate);
        }

        public async Task<ServiceResult<TripReservation>> UpdateStatus(TripReservationStatueUpdate tripStatusUpdate, int userId)
        {
            if (tripStatusUpdate.ReservationStatus == ReservationStatus.Revoked)
            {
                return await Revoke(tripStatusUpdate.TripReservationId, userId);
            }

            TripReservation? tripReservation = await _activeTripReservationRepository.GetByIdAsync(
                tripStatusUpdate.TripReservationId
            );

            if (tripReservation == null)
            {
                return ServiceResult<TripReservation>.Error(SystemErrorCodes.TripReservationUnauthorized);
            }

            if (tripReservation.Status == tripStatusUpdate.ReservationStatus)
            {
                return ServiceResult<TripReservation>.Error(SystemErrorCodes.CannotUpdateTheSameStatusCode);
            }

            Trip? trip = await _activeTripRepository.GetByIdAsync(tripReservation.TripId);
            if (trip == null)
            {
                return ServiceResult<TripReservation>.Error(SystemErrorCodes.TripNotFound);
            }

            // Authorization check: Only trip owner can approve/decline reservations
            if (tripStatusUpdate.ReservationStatus == ReservationStatus.Approved || 
                tripStatusUpdate.ReservationStatus == ReservationStatus.Declined)
            {
                if (trip.DriverId != userId)
                {
                    return ServiceResult<TripReservation>.Error(SystemErrorCodes.TripReservationUnauthorized);
                }
            }

            tripReservation.Status = tripStatusUpdate.ReservationStatus;
            await _activeTripReservationRepository.SaveAsync(tripReservation);
            return ServiceResult<TripReservation>.Success(tripReservation);
        }

        private async Task<ServiceResult<TripReservation>> Revoke(int tripReservationId, int userId)
        {
            var tripReservation = await _activeTripReservationRepository.GetByIdAsync(tripReservationId);
            if (tripReservation == null || tripReservation.UserId != userId)
            {
                return ServiceResult<TripReservation>.Error(SystemErrorCodes.TripReservationUnauthorized);
            }


            if (tripReservation.Status == ReservationStatus.Revoked)
            {
                return ServiceResult<TripReservation>.Error(SystemErrorCodes.CannotUpdateTheSameStatusCode);
            }

            var trip = await _activeTripRepository.GetByIdAsync(tripReservation.TripId);
            if(trip == null)
            {
                return ServiceResult<TripReservation>.Error(SystemErrorCodes.TripNotFound);
            }

            tripReservation.Status = ReservationStatus.Revoked;

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                if ((DateTime.UtcNow - trip.DepartureDate).TotalMinutes <= _minutesBeforeRevokeIsDisallowed)
                {
                    await _userReviewRepository.SaveAsync(UserReviewFactory.CreateAutoRevokeTooLateReview(userId, tripReservation.TripId));
                }

                await _activeTripReservationRepository.SaveAsync(tripReservation);
                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured when revoking reservation");
                await _unitOfWork.RollbackTransactionAsync();
                return ServiceResult<TripReservation>.Error(SystemErrorCodes.FailedToInsertAutoReviewAndRevoke);
            }

            return ServiceResult<TripReservation>.Success(tripReservation);
        }

        public async Task<TripReservationViewDto?> GetViewByIdAsync(int id)
            => await _activeTripReservationRepository.GetViewByIdAsync(id);

        public async Task<TripReservation?> GetMostRecentValidReservationForConversationAsync(int conversationId, int userId)
            => await _activeTripReservationRepository.GetMostRecentValidReservationForConversationAsync(conversationId, userId);
    }
}
