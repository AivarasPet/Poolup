using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

// Simulate what FluentValidation puts in ModelState
var modelState = new ModelStateDictionary();

// This is what FluentValidation typically adds to ModelState
modelState.AddModelError("Description", "Description cannot exceed 500 characters.");
modelState.AddModelError("DepartureDate", "Departure date must be in the future.");
modelState.AddModelError("Price", "Price must be non-negative.");
modelState.AddModelError("CarId", "CarId must be greater than 0.");
modelState.AddModelError("TotalSeats", "Total seats must be between 1 and 7.");
modelState.AddModelError("AmenityValueIds", "At least one amenity value must be specified.");
modelState.AddModelError("Locations", "At least two locations must be specified.");

// Test our extraction logic
var errors = modelState
    .Where(x => x.Value?.Errors.Count > 0)
    .SelectMany(x => x.Value?.Errors.Select(e => e.ErrorMessage) ?? Enumerable.Empty<string>())
    .Where(msg => !string.IsNullOrEmpty(msg))
    .ToList();

var errorMessage = errors.Any() 
    ? string.Join(". ", errors)
    : "Invalid request data";

Console.WriteLine("Error message:");
Console.WriteLine(errorMessage);

// Expected output:
// "Description cannot exceed 500 characters. Departure date must be in the future. Price must be non-negative. CarId must be greater than 0. Total seats must be between 1 and 7. At least one amenity value must be specified. At least two locations must be specified."