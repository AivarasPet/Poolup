using AutoMapper;
using AutoMapper.QueryableExtensions;
using Carpool.Application.DTOs;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Queries;
using Carpool.Infrastructure.Entities;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Carpool.Infrastructure.Repositories
{
    public class ConversationRepository : IConversationRepository
    {
        private readonly CarPoolDbContext _context;
        private readonly ILogger<ConversationRepository> _logger;
        private readonly IMapper _mapper;

        public ConversationRepository(
            CarPoolDbContext context,
            ILogger<ConversationRepository> logger,
            IMapper mapper
        )
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<PagedListDto<ConversationListItemServiceDto>> GetConversationsAsync(
            GetConversationsQuery conversationFilter
        )
        {
            try
            {
                // Step 1: Get user's conversation IDs first
                var userConversationIds = await _context
                    .ConversationParticipant
                    .Where(cp => cp.UserId == conversationFilter.UserId)
                    .Select(cp => cp.ConversationId)
                    .ToListAsync();

                if (!userConversationIds.Any())
                {
                    return new PagedListDto<ConversationListItemServiceDto>
                    {
                        CurrentPage = conversationFilter.CurrentPage,
                        PageSize = 0,
                        TotalCount = 0,
                        TotalPages = 0,
                        Items = new List<ConversationListItemServiceDto>()
                    };
                }

                // Step 2: Get other participants for these conversations
                var conversationParticipants = await _context
                    .ConversationParticipant
                    .Where(cp => userConversationIds.Contains(cp.ConversationId) && cp.UserId != conversationFilter.UserId)
                    .Select(cp => new { cp.ConversationId, cp.UserId })
                    .ToListAsync();

                // Step 3: Get user's participant info for LastReadMessageId
                var userParticipantInfo = await _context
                    .ConversationParticipant
                    .Where(cp => cp.UserId == conversationFilter.UserId && userConversationIds.Contains(cp.ConversationId))
                    .ToDictionaryAsync(cp => cp.ConversationId, cp => cp.LastReadMessageId);

                // Step 4: Get latest messages for each conversation
                var latestMessages = new Dictionary<int, MessageServiceDto>();
                foreach (var conversationId in userConversationIds)
                {
                    var latestMessage = await _context.Message
                        .Where(m => m.ConversationId == conversationId)
                        .OrderByDescending(m => m.Timestamp)
                        .FirstOrDefaultAsync();

                    if (latestMessage != null)
                    {
                        latestMessages[conversationId] = new MessageServiceDto
                        {
                            Id = latestMessage.Id,
                            Content = latestMessage.Content ?? string.Empty,
                            SenderId = latestMessage.SenderId,
                            MessageType = latestMessage.MessageType,
                            Timestamp = latestMessage.Timestamp,
                            ConversationId = latestMessage.ConversationId
                        };
                    }
                }

                // Step 5: Build conversation list items
                var conversationItems = new List<ConversationListItemServiceDto>();
                
                foreach (var participant in conversationParticipants)
                {
                    var lastMessage = latestMessages.ContainsKey(participant.ConversationId) 
                        ? latestMessages[participant.ConversationId] 
                        : null;

                    var lastReadMessageId = userParticipantInfo.ContainsKey(participant.ConversationId)
                        ? userParticipantInfo[participant.ConversationId]
                        : 0L;

                    var isSeen = lastMessage != null && lastReadMessageId >= lastMessage.Id;

                    conversationItems.Add(new ConversationListItemServiceDto
                    {
                        ConversationId = participant.ConversationId,
                        LastMessage = lastMessage,
                        IsSeen = isSeen,
                        UserPreview = null! // Will be populated below
                    });
                }

                // Step 6: Get user previews - Use manual mapping instead of ProjectTo
                var otherUserIds = conversationParticipants.Select(cp => cp.UserId).Distinct().ToList();
                var userEntities = await _context
                    .User
                    .Include(u => u.Info)
                    .Where(u => otherUserIds.Contains(u.Id))
                    .ToListAsync();

                var userPreviews = userEntities.ToDictionary(u => u.Id, u => new UserPreviewServiceDto(
                    u.Id,
                    u.Info != null ? new UserInfoServiceDto
                    {
                        Id = 0,
                        UserId = u.Info.UserId,
                        FirstName = u.Info.FirstName,
                        LastName = u.Info.LastName,
                        ProfileUrl = u.Info.ProfileUrl,
                        BirthDate = u.Info.BirthDate,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    } : new UserInfoServiceDto
                    {
                        Id = 0,
                        UserId = u.Id,
                        FirstName = "Unknown",
                        LastName = "User",
                        ProfileUrl = null,
                        BirthDate = DateTime.UtcNow.AddYears(-25),
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new UserRatingServiceDto
                    {
                        Average = u.Rating,
                        Count = u.RatingCount
                    }));

                // Step 7: Populate user previews
                foreach (var item in conversationItems)
                {
                    var otherUserId = conversationParticipants.First(cp => cp.ConversationId == item.ConversationId).UserId;
                    if (userPreviews.ContainsKey(otherUserId))
                    {
                        item.UserPreview = userPreviews[otherUserId];
                    }
                }

                // Step 8: Apply pagination
                var totalCount = conversationItems.Count;
                var totalPages = (int)Math.Ceiling((double)totalCount / conversationFilter.PageSize);
                var paginatedData = conversationItems
                    .Skip((conversationFilter.CurrentPage - 1) * conversationFilter.PageSize)
                    .Take(conversationFilter.PageSize)
                    .ToList();

                return new PagedListDto<ConversationListItemServiceDto>
                {
                    CurrentPage = conversationFilter.CurrentPage,
                    PageSize = paginatedData.Count,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    Items = paginatedData
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversations for user {UserId}", conversationFilter.UserId);
                
                // Return empty result on error
                return new PagedListDto<ConversationListItemServiceDto>
                {
                    CurrentPage = conversationFilter.CurrentPage,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                    Items = new List<ConversationListItemServiceDto>()
                };
            }
        }

        public async Task<int> GetOrCreateConversationAsync(int userId, int recipientId)
        {
            // Check if a conversation already exists involving both the user and driver
            int existingConversation = await _context
                .ConversationParticipant.Where(cp => cp.UserId == userId)
                .Join(
                    _context.ConversationParticipant,
                    userParticipant => userParticipant.ConversationId,
                    driverParticipant => driverParticipant.ConversationId,
                    (userParticipant, driverParticipant) =>
                        new { userParticipant, driverParticipant }
                )
                .Where(joined => joined.driverParticipant.UserId == recipientId)
                .Select(joined => joined.userParticipant.ConversationId)
                .FirstOrDefaultAsync();

            // If a conversation exists, return its details
            if (existingConversation != default)
            {
                return existingConversation;
            }

            // If no conversation exists, create a new one
            var newConversation = new ConversationEntity();
            _context.Conversation.Add(newConversation);
            await _context.SaveChangesAsync();

            // Add participants to the new conversation
            var participants = new List<ConversationParticipantEntity>
            {
                new ConversationParticipantEntity
                {
                    ConversationId = newConversation.Id,
                    UserId = userId,
                    LastReadMessageId = 0,
                },
                new ConversationParticipantEntity
                {
                    ConversationId = newConversation.Id,
                    UserId = recipientId,
                    LastReadMessageId = 0,
                },
            };

            _context.ConversationParticipant.AddRange(participants);
            await _context.SaveChangesAsync();

            // Return the new conversation details
            return newConversation.Id;
        }

        public async Task<int> GetOrCreateConversationForTripReservationAsync(
            int userId,
            int tripId
        )
        {
            int driverId = await _context
                .ActiveTrip.Where(t => t.Id == tripId)
                .Select(t => t.DriverId)
                .FirstOrDefaultAsync();

            // Check if a conversation already exists involving both the user and driver
            int existingConversation = await _context
                .ConversationParticipant.Where(cp => cp.UserId == userId)
                .Join(
                    _context.ConversationParticipant,
                    userParticipant => userParticipant.ConversationId,
                    driverParticipant => driverParticipant.ConversationId,
                    (userParticipant, driverParticipant) =>
                        new { userParticipant, driverParticipant }
                )
                .Where(joined => joined.driverParticipant.UserId == driverId)
                .Select(joined => joined.userParticipant.ConversationId)
                .FirstOrDefaultAsync();

            // If a conversation exists, return its details
            if (existingConversation != default)
            {
                return existingConversation;
            }

            // If no conversation exists, create a new one
            var newConversation = new ConversationEntity();
            _context.Conversation.Add(newConversation);
            await _context.SaveChangesAsync();

            // Add participants to the new conversation
            var participants = new List<ConversationParticipantEntity>
            {
                new ConversationParticipantEntity
                {
                    ConversationId = newConversation.Id,
                    UserId = userId,
                    LastReadMessageId = 0,
                },
                new ConversationParticipantEntity
                {
                    ConversationId = newConversation.Id,
                    UserId = driverId,
                    LastReadMessageId = 0,
                },
            };

            _context.ConversationParticipant.AddRange(participants);
            await _context.SaveChangesAsync();

            // Return the new conversation details
            return newConversation.Id;
        }

        public async Task<Dictionary<int, HashSet<int>>> GetConversationParticipants()
        {
            var conversationParticipants = await _context
                .ConversationParticipant.GroupBy(cp => cp.ConversationId)
                .ToDictionaryAsync(
                    group => group.Key,
                    group => group.Select(cp => cp.UserId).ToHashSet()
                );

            return conversationParticipants;
        }
    }
}
