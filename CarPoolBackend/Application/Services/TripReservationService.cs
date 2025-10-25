using Carpool.Application.Factories;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Application.DTOs;
using Carpool.Domain.Enum;
using Carpool.Application.Queries;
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
                    new GetTripReservationsQuery()
                    {
                        TripId = domainObject.TripId,
                        UserId = domainObject.UserId,
                    }
                )
            ).ToList();

            // Only block if there's an active reservation (not revoked, declined, or expired)
            var activeReservation = reservations.FirstOrDefault(r => 
                r.Status != ReservationStatus.Revoked && 
                r.Status != ReservationStatus.Declined && 
                r.Status != ReservationStatus.Expired);

            if (activeReservation != null && domainObject.Id != activeReservation.Id)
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
                long messageId = _bigIntIdGenerator.CreateId();
                domainObject.MessageId = messageId;
                domainObject = await _activeTripReservationRepository.SaveAsync(domainObject);

                int conversationId = await _conversationRepository.GetOrCreateConversationForTripReservationAsync(_userTokenService.UserId, domainObject.TripId);

                Message message = new()
                {
                    Id = messageId,
                    ConversationId = conversationId,
                    Content = ReservationStatus.Pending.ToString(),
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
            
            // Authorization check: Only system should set Expired status, block manual setting
            if (tripStatusUpdate.ReservationStatus == ReservationStatus.Expired)
            {
                return ServiceResult<TripReservation>.Error(SystemErrorCodes.TripReservationUnauthorized);
            }
            
            // Authorization check: Only reservation owner can set back to Pending
            if (tripStatusUpdate.ReservationStatus == ReservationStatus.Pending)
            {
                if (tripReservation.UserId != userId)
                {
                    return ServiceResult<TripReservation>.Error(SystemErrorCodes.TripReservationUnauthorized);
                }
            }

            tripReservation.Status = tripStatusUpdate.ReservationStatus;

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                await _activeTripReservationRepository.SaveAsync(tripReservation);

                // Send status update message to conversation
                int conversationId = await _conversationRepository.GetOrCreateConversationForTripReservationAsync(userId, tripReservation.TripId);

                long messageId = _bigIntIdGenerator.CreateId();
                Message message = new()
                {
                    Id = messageId,
                    ConversationId = conversationId,
                    Content = tripStatusUpdate.ReservationStatus.ToString(),
                    MessageType = MessageType.TripReservation,
                    SenderId = userId,
                    Timestamp = DateTime.UtcNow,
                };

                await _externalEventProducer.ProduceEventAsync(ExternalEvent.UserMessage, message);

                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to update reservation status");
                return ServiceResult<TripReservation>.Error(SystemErrorCodes.FailedToAddTripReservation);
            }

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
                if ((trip.DepartureDate - DateTime.UtcNow).TotalMinutes <= _minutesBeforeRevokeIsDisallowed)
                {
                    await _userReviewRepository.SaveAsync(UserReviewFactory.CreateAutoRevokeTooLateReview(userId, tripReservation.TripId));
                }

                await _activeTripReservationRepository.SaveAsync(tripReservation);

                // Send revoke message to conversation
                int conversationId = await _conversationRepository.GetOrCreateConversationForTripReservationAsync(userId, tripReservation.TripId);

                long messageId = _bigIntIdGenerator.CreateId();
                Message message = new()
                {
                    Id = messageId,
                    ConversationId = conversationId,
                    Content = ReservationStatus.Revoked.ToString(),
                    MessageType = MessageType.TripReservation,
                    SenderId = userId,
                    Timestamp = DateTime.UtcNow,
                };

                await _externalEventProducer.ProduceEventAsync(ExternalEvent.UserMessage, message);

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


        public async Task<TripReservation?> GetMostRecentValidReservationForConversationAsync(int conversationId, int userId)
            => await _activeTripReservationRepository.GetMostRecentValidReservationForConversationAsync(conversationId, userId);


        public async Task<TripReservation?> GetUserReservationForTripAsync(int tripId, int userId)
        {
            var reservations = await _activeTripReservationRepository.SearchAsync(new GetTripReservationsQuery
            {
                TripId = tripId,
                UserId = userId
            });

            // Return only active reservations (not revoked, declined, or expired)
            return reservations.FirstOrDefault(r => 
                r.Status != ReservationStatus.Revoked && 
                r.Status != ReservationStatus.Declined && 
                r.Status != ReservationStatus.Expired);
        }


        public async Task ExpireReservationsForUserAsync(int userId)
        {
            _logger.LogInformation("Expiring reservations for user {UserId}", userId);

            // Expire reservations and get the expired ones for Kafka messages
            var expiredReservations = (await _activeTripReservationRepository.ExpireReservationsByUserIdAsync(userId)).ToList();

            _logger.LogInformation("Found {Count} reservations to expire for user {UserId}", expiredReservations.Count, userId);

            if (!expiredReservations.Any())
                return;

            // Send Kafka messages after DB updates (fire-and-forget, no transaction needed)
            foreach (var reservation in expiredReservations)
            {
                await SendExpirationMessageAsync(reservation);
            }

            _logger.LogInformation("Expired {Count} reservations for user {UserId}", expiredReservations.Count, userId);
        }

        public async Task ExpireReservationsForTripAsync(int tripId)
        {
            // Expire reservations and get the expired ones for Kafka messages
            var expiredReservations = (await _activeTripReservationRepository.ExpireReservationsByTripIdAsync(tripId)).ToList();
            
            if (!expiredReservations.Any())
                return;

            // Send Kafka messages after DB updates (fire-and-forget, no transaction needed)
            foreach (var reservation in expiredReservations)
            {
                await SendExpirationMessageAsync(reservation);
            }
        }

        private async Task SendExpirationMessageAsync(TripReservation reservation)
        {
            try
            {
                int conversationId = await _conversationRepository.GetOrCreateConversationForTripReservationAsync(
                    reservation.UserId,
                    reservation.TripId
                );

                long messageId = _bigIntIdGenerator.CreateId();
                Message message = new()
                {
                    Id = messageId,
                    ConversationId = conversationId,
                    Content = ReservationStatus.Expired.ToString(),
                    MessageType = MessageType.TripReservation,
                    SenderId = reservation.UserId,
                    Timestamp = DateTime.UtcNow,
                };

                await _externalEventProducer.ProduceEventAsync(ExternalEvent.UserMessage, message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send expiration message for reservation {ReservationId}", reservation.Id);
                // Don't throw - Kafka message sending shouldn't block the operation
            }
        }
    }
}
