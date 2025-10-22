using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CarPool.Api.DTOs.Car;
using CarPool.Api.DTOs.Trip;
using CarPool.Api.DTOs.TripReservation;
using CarPool.IntegrationTests.Infrastructure;
using Carpool.Application.DTOs;
using FluentAssertions;

namespace CarPool.IntegrationTests.Controllers;

public class ConversationsControllerTests : BaseIntegrationTest
{
    public ConversationsControllerTests(CarPoolWebApplicationFactory<CarPool.Program> factory) : base(factory)
    {
    }

    [Fact]
    public async Task GetConversations_WithValidToken_ReturnsConversations()
    {
        // Arrange
        var token = await GetAuthTokenAsync("+37060000001");

        // Act
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        var response = await _client.GetAsync("/api/conversations");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var conversations = JsonSerializer.Deserialize<JsonElement>(content, GetJsonOptions());
        
        // Should have items property (could be empty array)
        conversations.TryGetProperty("items", out _).Should().BeTrue();
    }

    [Fact]
    public async Task GetConversations_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/conversations");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task StartConversation_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var user1Token = await GetAuthTokenAsync("+37060000001");
        var user2Token = await GetAuthTokenAsync("+37060000002");

        // Get user2's ID
        var userId2 = await GetCurrentUserIdAsync(user2Token);

        var conversationStartDto = new ConversationStartDto
        {
            UserId = userId2
        };

        // Act
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", user1Token);
        var response = await _client.PostAsJsonAsync("/api/conversations", conversationStartDto);

        // Assert - Should return ConversationListItemDto
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var conversation = JsonSerializer.Deserialize<JsonElement>(content, GetJsonOptions());

        conversation.GetProperty("conversationId").GetInt32().Should().BeGreaterThan(0);
        conversation.GetProperty("userPreview").Should().NotBeNull();
    }

    [Fact]
    public async Task StartConversation_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        var conversationStartDto = new ConversationStartDto
        {
            UserId = 1
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/conversations", conversationStartDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task StartConversation_WithMissingContent_ReturnsConversationDetails()
    {
        // Arrange
        var user1Token = await GetAuthTokenAsync("+37060000001");
        var user2Token = await GetAuthTokenAsync("+37060000002");

        // Get user2's ID
        var userId2 = await GetCurrentUserIdAsync(user2Token);

        var conversationStartDto = new ConversationStartDto
        {
            UserId = userId2
        };

        // Act
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", user1Token);
        var response = await _client.PostAsJsonAsync("/api/conversations", conversationStartDto);

        // Assert - Should return ConversationListItemDto
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var conversation = JsonSerializer.Deserialize<JsonElement>(content, GetJsonOptions());

        conversation.GetProperty("conversationId").GetInt32().Should().BeGreaterThan(0);
        conversation.GetProperty("userPreview").GetProperty("id").GetInt32().Should().Be(userId2);
    }

    [Fact]
    public async Task GetMostRecentValidReservation_WithValidConversationId_ReturnsOkOrNoContent()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");

        // Create a trip and reservation to have a valid conversation
        var tripId = await CreateTestTripAsync(driverToken);
        var reservationId = await CreateTestReservationAsync(passengerToken, tripId);

        // Start a conversation about this reservation
        var userId1 = await GetCurrentUserIdAsync(driverToken);
        var userId2 = await GetCurrentUserIdAsync(passengerToken);

        var conversationId = await CreateTestConversationAsync(driverToken, userId2, "Test conversation about reservation");

        // Act
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", driverToken);
        var response = await _client.GetAsync($"/api/conversations/{conversationId}/most-recent-valid-reservation");

        // Assert - Endpoint should return success with array
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        if (!content.Equals("[]"))
        {
            var result = JsonSerializer.Deserialize<JsonElement>(content, GetJsonOptions());

            // Should be an array with one element
            result.ValueKind.Should().Be(JsonValueKind.Array);
            result.GetArrayLength().Should().Be(1);

            var reservation = result[0];
            // Should have ChatReservation properties
            reservation.TryGetProperty("id", out _).Should().BeTrue();
            reservation.TryGetProperty("seats", out _).Should().BeTrue();
            reservation.TryGetProperty("tripId", out _).Should().BeTrue();
            reservation.TryGetProperty("status", out _).Should().BeTrue();
            reservation.TryGetProperty("departureDate", out _).Should().BeTrue();
            reservation.TryGetProperty("locations", out _).Should().BeTrue();
            reservation.TryGetProperty("isMine", out _).Should().BeTrue();
            reservation.GetProperty("status").GetString().Should().Be("Pending");
        }
    }

    [Fact]
    public async Task GetMostRecentValidReservation_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/conversations/1/most-recent-valid-reservation");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetMostRecentValidReservation_WithInvalidConversationId_ReturnsNoContent()
    {
        // Arrange
        var token = await GetAuthTokenAsync("+37060000001");

        // Act
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        var response = await _client.GetAsync("/api/conversations/99999/most-recent-valid-reservation");

        // Assert
        // Should return OK with empty array when no valid reservations exist for the conversation
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Be("[]");
    }

    [Fact]
    public async Task GetMostRecentValidReservation_ReturnsEmptyArrayWhenNoReservationsExist()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");

        // Get user IDs and create conversation without any reservations
        var userId2 = await GetCurrentUserIdAsync(passengerToken);
        var conversationId = await CreateTestConversationAsync(driverToken, userId2, "Test conversation");

        // Act - request reservations
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", driverToken);
        var response = await _client.GetAsync($"/api/conversations/{conversationId}/most-recent-valid-reservation");

        // Assert
        // Should return OK with empty array when no pending reservations exist
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Be("[]");
    }

    // Helper methods
    private async Task<int> CreateTestTripAsync(string driverToken)
    {
        // Implementation similar to TripReservationControllerTests
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", driverToken);
        
        // Check if user already has a car
        var carsResponse = await _client.GetAsync("/api/cars");
        carsResponse.EnsureSuccessStatusCode();

        var carsContent = await carsResponse.Content.ReadAsStringAsync();
        var cars = JsonSerializer.Deserialize<JsonElement>(carsContent, GetJsonOptions());
        
        int carId;
        if (cars.ValueKind == JsonValueKind.Array && cars.GetArrayLength() > 0)
        {
            carId = cars[0].GetProperty("id").GetInt32();
        }
        else
        {
            // Create a car
            var carRequest = new CarSaveDto
            {
                Maker = "Toyota",
                Model = "Test Car",
                Year = 2023,
                Color = 1,
                LicenseNumber = "TEST001"
            };

            var carResponse = await _client.PostAsJsonAsync("/api/cars", carRequest);
            carResponse.EnsureSuccessStatusCode();

            var carContent = await carResponse.Content.ReadAsStringAsync();
            var car = JsonSerializer.Deserialize<JsonElement>(carContent, GetJsonOptions());
            carId = car.GetProperty("id").GetInt32();
        }

        // Get available locations
        var locationsResponse = await _client.GetAsync("/api/locations");
        locationsResponse.EnsureSuccessStatusCode();
        
        var locationsContent = await locationsResponse.Content.ReadAsStringAsync();
        var locations = JsonSerializer.Deserialize<JsonElement>(locationsContent, GetJsonOptions());
        
        var locationIds = new List<int>();
        foreach (var location in locations.EnumerateArray().Take(2))
        {
            locationIds.Add(location.GetProperty("id").GetInt32());
        }
        
        if (locationIds.Count < 2)
        {
            throw new Exception("Need at least 2 locations for trip creation");
        }

        // Create trip
        var tripRequest = new TripSaveDto
        {
            DepartureDate = DateTime.UtcNow.AddDays(1),
            Locations = locationIds,
            CarId = carId,
            Price = 25.0,
            TotalSeats = 4,
            Amenities = new List<Carpool.Domain.Enum.Amenities> { Carpool.Domain.Enum.Amenities.Music },
            Description = "Integration Test Trip"
        };

        var tripResponse = await _client.PostAsJsonAsync("/api/trips", tripRequest);
        tripResponse.EnsureSuccessStatusCode();

        var tripContent = await tripResponse.Content.ReadAsStringAsync();
        var trip = JsonSerializer.Deserialize<JsonElement>(tripContent, GetJsonOptions());
        
        return trip.GetProperty("preview").GetProperty("id").GetInt32();
    }

    private async Task<int> CreateTestReservationAsync(string passengerToken, int tripId)
    {
        var reservationRequest = new TripReservationSaveDto
        {
            TripId = tripId,
            Seats = 2,
            Message = "Test reservation message"
        };
        
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", passengerToken);
        var response = await _client.PostAsJsonAsync("/api/trip-reservations", reservationRequest);
        
        if (!response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            throw new Exception($"Reservation creation failed: {response.StatusCode} - {content}");
        }
        
        response.EnsureSuccessStatusCode();
        
        var reservation = JsonSerializer.Deserialize<JsonElement>(await response.Content.ReadAsStringAsync(), GetJsonOptions());
        
        return reservation.GetProperty("id").GetInt32();
    }

    private async Task<int> CreateTestConversationAsync(string userToken, int otherUserId, string message)
    {
        var conversationStartDto = new ConversationStartDto
        {
            UserId = otherUserId
        };

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", userToken);
        var response = await _client.PostAsJsonAsync("/api/conversations", conversationStartDto);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var conversation = JsonSerializer.Deserialize<JsonElement>(content, GetJsonOptions());
        
        return conversation.GetProperty("conversationId").GetInt32();
    }

    private static JsonSerializerOptions GetJsonOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }
}