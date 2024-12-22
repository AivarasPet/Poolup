using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum.Exceptions;
using Carpool.Domain.Exceptions;
using Carpool.Domain.SearchPredicates;
using IdGen;

namespace Carpool.Application.Services
{
    public class TripReservationService : ITripReservationService
    {
        private readonly ITripReservationRepository _tripReservationRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IConversationRepository _conversationRepository;
        private readonly IMessageService _messageService;
        private readonly IUserTokenService _userTokenService;
        private readonly IdGenerator _idGenerator;

        public TripReservationService(
            ITripReservationRepository tripReservationRepository,
            ITripRepository tripRepository,
            IUserTokenService userTokenService,
            IConversationRepository conversationRepository,
            IMessageService messageService,
            IdGenerator idGenerator)
        {
            _tripReservationRepository = tripReservationRepository;
            _tripRepository = tripRepository;
            _userTokenService = userTokenService;
            _conversationRepository = conversationRepository;
            _messageService = messageService;
            _idGenerator = idGenerator;
        }

        public async Task<TripReservation> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<TripReservation> SaveAsync(TripReservation domainObject)
        {
            List<TripReservation> reservations = (
                await _tripReservationRepository.SearchAsync(
                    new TripReservationSearchPredicate()
                    {
                        TripId = domainObject.TripId,
                        UserId = domainObject.UserId,
                    }
                )
            ).ToList();

            if (reservations.Count > 0 && domainObject.Id != reservations[0].TripId)
            {
                throw new TripReservationException(
                    TripReservationExceptionType.OneReservationPerTripOnly
                );
            }

            if (!domainObject.IsNew)
            {
                TripReservation tripReservation = await _tripReservationRepository.GetByIdAsync(
                    domainObject.Id
                );
                if (tripReservation.UserId != _userTokenService.UserId)
                {
                    throw new TripReservationException(TripReservationExceptionType.Unauthorized);
                }
            }
            else
            {
                domainObject.UserId = _userTokenService.UserId;
            }

            Trip trip = await _tripRepository.GetByIdAsync(domainObject.TripId);
            domainObject.TripId = trip.Id;
            domainObject.DriverId = trip.DriverId;
            var savedReservation = await _tripReservationRepository.SaveAsync(domainObject);

            int conversationId = await _conversationRepository.GetOrCreateTripReservationConversationAsync(_userTokenService.UserId, domainObject.DriverId);
            Message message = new(_idGenerator.CreateId())
            {
                ConversationId = conversationId,
                Content = "",
                MessageType = Carpool.Domain.Enum.MessageType.TripReservation,
                SenderId = _userTokenService.UserId,
                Timestamp = DateTime.UtcNow,
            };

            await _messageService.SendMessageAsync(message);

            return savedReservation;
        }

        public async Task<IEnumerable<TripReservation>> SearchAsync(
            TripReservationSearchPredicate predicate
        )
        {
            return await _tripReservationRepository.SearchAsync(predicate);
        }

        public async Task UpdateStatus(TripReservationStatueUpdate tripStatusUpdate)
        {
            TripReservation tripReservation = await _tripReservationRepository.GetByIdAsync(
                tripStatusUpdate.TripReservationId
            );
            if (tripReservation.DriverId != _userTokenService.UserId)
            {
                throw new TripReservationException(TripReservationExceptionType.Unauthorized);
            }

            // TODO: Status verification
            tripReservation.Status = tripStatusUpdate.ReservationStatus;
            await _tripReservationRepository.SaveAsync(tripReservation);
        }
    }
}
