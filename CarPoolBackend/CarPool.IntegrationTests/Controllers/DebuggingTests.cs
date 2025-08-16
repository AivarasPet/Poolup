using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CarPool.Api.DTOs.Trip;
using CarPool.Api.DTOs.Car;
using Carpool.Domain.Enum;
using CarPool.IntegrationTests.Infrastructure;
using FluentAssertions;

namespace CarPool.IntegrationTests.Controllers;

public class DebuggingTests : BaseIntegrationTest
{
    public DebuggingTests(CarPoolWebApplicationFactory<CarPool.Program> factory) : base(factory) { }

    [Fact]
    public async Task DebugTripCreation()
    {
        // Arrange
        var driverToken = await GetAuthTokenAsync("+37060000001");
        
        // Debug: Check current user info
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", driverToken);
        var userResponse = await _client.GetAsync("/api/users");
        if (userResponse.IsSuccessStatusCode)
        {
            var userData = await userResponse.Content.ReadAsStringAsync();
            System.Console.WriteLine($"Current user data: {userData}");
        }
        else
        {
            System.Console.WriteLine($"Failed to get user data: {userResponse.StatusCode}");
        }
        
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
        
        if (!carResponse.IsSuccessStatusCode)
        {
            var carError = await carResponse.Content.ReadAsStringAsync();
            System.Console.WriteLine($"Car creation failed with {carResponse.StatusCode}: {carError}");
            carResponse.EnsureSuccessStatusCode();
        }

        var carContent = await carResponse.Content.ReadAsStringAsync();
        System.Console.WriteLine($"Car creation response: {carContent}");
        
        var car = JsonSerializer.Deserialize<JsonElement>(carContent, GetJsonOptions());
        var carId = car.GetProperty("id").GetInt32();
        
        // Debug: Check if user can access their cars
        var carsListResponse = await _client.GetAsync("/api/cars");
        if (carsListResponse.IsSuccessStatusCode)
        {
            var carsList = await carsListResponse.Content.ReadAsStringAsync();
            System.Console.WriteLine($"User's cars: {carsList}");
        }
        else
        {
            System.Console.WriteLine($"Failed to get user's cars: {carsListResponse.StatusCode}");
        }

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

        // Act
        var tripResponse = await _client.PostAsJsonAsync("/api/trips", tripRequest);
        
        // Debug output
        System.Console.WriteLine($"Trip response status: {tripResponse.StatusCode}");
        var tripContent = await tripResponse.Content.ReadAsStringAsync();
        System.Console.WriteLine($"Trip response content: {tripContent}");
        
        // Assert
        tripResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        // Parse trip response to get trip ID
        var trip = JsonSerializer.Deserialize<JsonElement>(tripContent, GetJsonOptions());
        var tripId = trip.GetProperty("id").GetInt32();
        
        // Now try to create a reservation for this trip with a different user
        var passengerToken = await GetAuthTokenAsync("+37060000002");
        var reservationRequest = new CarPool.Api.DTOs.TripReservation.TripReservationSaveDto
        {
            TripId = tripId,
            Seats = 1,
            Message = "Test reservation"
        };

        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", passengerToken);
        var reservationResponse = await _client.PostAsJsonAsync("/api/trip-reservations", reservationRequest);
        
        System.Console.WriteLine($"Reservation response status: {reservationResponse.StatusCode}");
        var reservationContent = await reservationResponse.Content.ReadAsStringAsync();
        System.Console.WriteLine($"Reservation response content: {reservationContent}");
        
        reservationResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private static JsonSerializerOptions GetJsonOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }
}