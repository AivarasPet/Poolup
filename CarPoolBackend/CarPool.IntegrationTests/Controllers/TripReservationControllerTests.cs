using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CarPool.Api.DTOs.Trip;
using CarPool.Api.DTOs.TripReservation;
using CarPool.Api.DTOs.Car;
using Carpool.Domain.Enum;
using CarPool.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace CarPool.IntegrationTests.Controllers;

public class TripReservationControllerTests : BaseIntegrationTest
{
    public TripReservationControllerTests(CarPoolWebApplicationFactory<CarPool.Program> factory) : base(factory)
    {
    }

    [Fact]
    public async Task CreateReservation_WithValidData_ShouldSucceed()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);

        var reservationRequest = new TripReservationSaveDto
        {
            TripId = tripId,
            Seats = 2,
            Message = "Hello, I would like to join your trip!"
        };

        // Act
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", passengerToken);
        var response = await _client.PostAsJsonAsync("/api/trip-reservations", reservationRequest);

        // Debug output
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            System.Console.WriteLine($"Reservation creation failed with {response.StatusCode}: {errorContent}");
        }

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var reservation = JsonSerializer.Deserialize<JsonElement>(content, GetJsonOptions());
        
        reservation.GetProperty("id").GetInt32().Should().BeGreaterThan(0);
        reservation.GetProperty("seats").GetInt32().Should().Be(2);
        reservation.GetProperty("status").GetString().Should().Be("Pending");
    }

    [Fact]
    public async Task CreateReservation_WithInvalidTripId_ShouldReturnBadRequest()
    {
        // Arrange
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var reservationRequest = new TripReservationSaveDto
        {
            TripId = 99999, // Non-existent trip
            Seats = 2,
            Message = "Test message"
        };

        // Act
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", passengerToken);
        var response = await _client.PostAsJsonAsync("/api/trip-reservations", reservationRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateReservation_WithInvalidSeats_ShouldReturnBadRequest()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);

        var reservationRequest = new TripReservationSaveDto
        {
            TripId = tripId,
            Seats = 0, // Invalid seat count
            Message = "Test message"
        };

        // Act
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", passengerToken);
        var response = await _client.PostAsJsonAsync("/api/trip-reservations", reservationRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ApproveReservation_ByDriver_ShouldSucceed()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);
        var reservationId = await CreateTestReservationAsync(passengerToken, tripId);

        var statusUpdate = new ReservationStatusUpdateDto
        {
            Status = ReservationStatus.Approved
        };

        // Act
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", driverToken);
        var response = await _client.PatchAsJsonAsync($"/api/trip-reservations/{reservationId}/status", statusUpdate);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var updatedReservation = JsonSerializer.Deserialize<JsonElement>(content, GetJsonOptions());
        
        updatedReservation.GetProperty("status").GetString().Should().Be("Approved");
    }

    [Fact]
    public async Task ApproveReservation_ByPassenger_ShouldReturnForbidden()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);
        var reservationId = await CreateTestReservationAsync(passengerToken, tripId);

        var statusUpdate = new ReservationStatusUpdateDto
        {
            Status = ReservationStatus.Approved
        };

        // Act - Passenger tries to approve their own reservation
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", passengerToken);
        var response = await _client.PatchAsJsonAsync($"/api/trip-reservations/{reservationId}/status", statusUpdate);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var content = await response.Content.ReadAsStringAsync();
        var errorResponse = JsonSerializer.Deserialize<JsonElement>(content, GetJsonOptions());
        errorResponse.GetProperty("errorCode").GetString().Should().Be("TripReservationUnauthorized");
    }

    [Fact]
    public async Task DeclineReservation_ByDriver_ShouldSucceed()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);
        var reservationId = await CreateTestReservationAsync(passengerToken, tripId);

        var statusUpdate = new ReservationStatusUpdateDto
        {
            Status = ReservationStatus.Declined
        };

        // Act
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", driverToken);
        var response = await _client.PatchAsJsonAsync($"/api/trip-reservations/{reservationId}/status", statusUpdate);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var updatedReservation = JsonSerializer.Deserialize<JsonElement>(content, GetJsonOptions());
        
        updatedReservation.GetProperty("status").GetString().Should().Be("Declined");
    }

    [Fact]
    public async Task DeclineReservation_ByPassenger_ShouldReturnForbidden()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);
        var reservationId = await CreateTestReservationAsync(passengerToken, tripId);

        var statusUpdate = new ReservationStatusUpdateDto
        {
            Status = ReservationStatus.Declined
        };

        // Act - Passenger tries to decline their own reservation
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", passengerToken);
        var response = await _client.PatchAsJsonAsync($"/api/trip-reservations/{reservationId}/status", statusUpdate);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task RevokeReservation_ByPassenger_ShouldSucceed()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);
        var reservationId = await CreateTestReservationAsync(passengerToken, tripId);

        // First approve the reservation
        await ApproveReservationAsync(driverToken, reservationId);

        var statusUpdate = new ReservationStatusUpdateDto
        {
            Status = ReservationStatus.Revoked
        };

        // Act - Passenger revokes their own approved reservation
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", passengerToken);
        var response = await _client.PatchAsJsonAsync($"/api/trip-reservations/{reservationId}/status", statusUpdate);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var updatedReservation = JsonSerializer.Deserialize<JsonElement>(content, GetJsonOptions());
        
        updatedReservation.GetProperty("status").GetString().Should().Be("Revoked");
    }

    [Fact]
    public async Task RevokeReservation_ByDriver_ShouldReturnForbidden()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);
        var reservationId = await CreateTestReservationAsync(passengerToken, tripId);

        var statusUpdate = new ReservationStatusUpdateDto
        {
            Status = ReservationStatus.Revoked
        };

        // Act - Driver tries to revoke passenger's reservation
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", driverToken);
        var response = await _client.PatchAsJsonAsync($"/api/trip-reservations/{reservationId}/status", statusUpdate);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateReservationStatus_WithInvalidStatus_ShouldReturnBadRequest()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);
        var reservationId = await CreateTestReservationAsync(passengerToken, tripId);

        // Act - Try to set invalid status (99)
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", driverToken);
        var json = """{"status": 99}""";
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await _client.PatchAsync($"/api/trip-reservations/{reservationId}/status", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("InvalidReservationStatus");
    }

    [Fact]
    public async Task UpdateReservationStatus_ToExpired_ShouldReturnForbidden()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);
        var reservationId = await CreateTestReservationAsync(passengerToken, tripId);

        var statusUpdate = new ReservationStatusUpdateDto
        {
            Status = ReservationStatus.Expired
        };

        // Act - Try to manually set status to Expired (should be system-only)
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", driverToken);
        var response = await _client.PatchAsJsonAsync($"/api/trip-reservations/{reservationId}/status", statusUpdate);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var content = await response.Content.ReadAsStringAsync();
        var errorResponse = JsonSerializer.Deserialize<JsonElement>(content, GetJsonOptions());
        errorResponse.GetProperty("errorCode").GetString().Should().Be("TripReservationUnauthorized");
    }

    [Fact]
    public async Task CreateDuplicateReservation_ShouldReturnBadRequest()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);
        await CreateTestReservationAsync(passengerToken, tripId); // First reservation

        var duplicateReservationRequest = new TripReservationSaveDto
        {
            TripId = tripId,
            Seats = 1,
            Message = "Duplicate reservation attempt"
        };

        // Act - Try to create second reservation for same trip
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", passengerToken);
        var response = await _client.PostAsJsonAsync("/api/trip-reservations", duplicateReservationRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("OneReservationPerTripOnly");
    }

    [Fact]
    public async Task UpdateReservationStatus_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);
        var reservationId = await CreateTestReservationAsync(passengerToken, tripId);

        var statusUpdate = new ReservationStatusUpdateDto
        {
            Status = ReservationStatus.Approved
        };

        // Act - Try to update without authentication
        _client.DefaultRequestHeaders.Authorization = null;
        var response = await _client.PatchAsJsonAsync($"/api/trip-reservations/{reservationId}/status", statusUpdate);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ApproveReservation_ThenTryToApproveAgain_ShouldReturnBadRequest()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        
        var tripId = await CreateTestTripAsync(driverToken);
        var reservationId = await CreateTestReservationAsync(passengerToken, tripId);

        // First approval
        await ApproveReservationAsync(driverToken, reservationId);

        var statusUpdate = new ReservationStatusUpdateDto
        {
            Status = ReservationStatus.Approved
        };

        // Act - Try to approve again
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", driverToken);
        var response = await _client.PatchAsJsonAsync($"/api/trip-reservations/{reservationId}/status", statusUpdate);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("CannotUpdateTheSameStatusCode");
    }

    // Helper methods
    private async Task<int> CreateTestTripAsync(string driverToken)
    {
        // First create a car for the driver
        var carRequest = new CarSaveDto
        {
            Maker = "Toyota",
            Model = "Test Car",
            Year = 2023,
            Color = 1, // Red color code
            LicenseNumber = "TEST001"
        };

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", driverToken);
        var carResponse = await _client.PostAsJsonAsync("/api/cars", carRequest);
        carResponse.EnsureSuccessStatusCode();

        var carContent = await carResponse.Content.ReadAsStringAsync();
        var car = JsonSerializer.Deserialize<JsonElement>(carContent, GetJsonOptions());
        var carId = car.GetProperty("id").GetInt32();

        // Create trip
        var tripRequest = new TripSaveDto
        {
            DepartureDate = DateTime.UtcNow.AddDays(1), // Tomorrow
            Locations = new List<int> { 1, 2 },
            CarId = carId,
            Price = 25.0,
            TotalSeats = 4,
            Amenities = new List<Amenities> { Amenities.Music },
            Description = "Integration Test Trip"
        };

        var tripResponse = await _client.PostAsJsonAsync("/api/trips", tripRequest);
        tripResponse.EnsureSuccessStatusCode();

        var tripContent = await tripResponse.Content.ReadAsStringAsync();
        var trip = JsonSerializer.Deserialize<JsonElement>(tripContent, GetJsonOptions());
        
        return trip.GetProperty("id").GetInt32();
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
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var reservation = JsonSerializer.Deserialize<JsonElement>(content, GetJsonOptions());
        
        return reservation.GetProperty("id").GetInt32();
    }

    private async Task ApproveReservationAsync(string driverToken, int reservationId)
    {
        var statusUpdate = new ReservationStatusUpdateDto
        {
            Status = ReservationStatus.Approved
        };

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", driverToken);
        var response = await _client.PatchAsJsonAsync($"/api/trip-reservations/{reservationId}/status", statusUpdate);
        response.EnsureSuccessStatusCode();
    }

    private static JsonSerializerOptions GetJsonOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }
}