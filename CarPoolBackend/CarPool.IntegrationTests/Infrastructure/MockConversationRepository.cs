using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Queries;
using Carpool.Application.DTOs;

namespace CarPool.IntegrationTests.Infrastructure;

public class MockConversationRepository : IConversationRepository
{
    private static int _nextConversationId = 1;
    private readonly Dictionary<int, HashSet<int>> _conversationParticipants = new();
    
    public Task<int> GetOrCreateConversationForTripReservationAsync(int userId, int tripId)
    {
        // Mock implementation - simply return a conversation ID
        var conversationId = _nextConversationId++;
        
        // Store conversation participants
        _conversationParticipants[conversationId] = new HashSet<int> { userId };
        
        return Task.FromResult(conversationId);
    }

    public Task<int> GetOrCreateConversationAsync(int userId, int driverId)
    {
        // Check if conversation already exists between these users
        var existingConversation = _conversationParticipants
            .FirstOrDefault(kvp => kvp.Value.Contains(userId) && kvp.Value.Contains(driverId));
        
        if (existingConversation.Key != 0)
        {
            return Task.FromResult(existingConversation.Key);
        }
        
        // Create new conversation
        var conversationId = _nextConversationId++;
        _conversationParticipants[conversationId] = new HashSet<int> { userId, driverId };
        
        return Task.FromResult(conversationId);
    }

    public Task<PagedListDto<ConversationListItemServiceDto>> GetConversationsAsync(GetConversationsQuery conversationFilter)
    {
        // Mock implementation - return empty paged result
        var result = new PagedListDto<ConversationListItemServiceDto>
        {
            CurrentPage = conversationFilter.CurrentPage,
            PageSize = 0,
            TotalCount = 0,
            TotalPages = 0,
            Items = new List<ConversationListItemServiceDto>()
        };
        
        return Task.FromResult(result);
    }

    public Task<Dictionary<int, HashSet<int>>> GetConversationParticipants()
    {
        return Task.FromResult(_conversationParticipants);
    }
}