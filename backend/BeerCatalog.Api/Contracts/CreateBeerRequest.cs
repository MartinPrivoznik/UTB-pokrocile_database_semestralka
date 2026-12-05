using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BeerCatalog.Api.Validation;

namespace BeerCatalog.Api.Contracts;

// Body of POST /api/beers. Properties are nullable so that [Required] can report a missing field.
public class CreateBeerRequest
{
    [JsonPropertyName("beer_id")]
    [Required(ErrorMessage = "beer_id is required")]
    [GuidText(ErrorMessage = "beer_id must be a GUID")]
    public string? BeerId { get; set; }

    [JsonPropertyName("name")]
    [Required(ErrorMessage = "name is required")]
    public string? Name { get; set; }

    [JsonPropertyName("style")]
    public string? Style { get; set; }

    [JsonPropertyName("abv")]
    [Required(ErrorMessage = "abv is required")]
    [Range(0.0, 70.0, ErrorMessage = "abv must be a number from 0 to 70")]
    public double? Abv { get; set; }

    [JsonPropertyName("brewery_id")]
    [Required(ErrorMessage = "brewery_id is required")]
    [GuidText(ErrorMessage = "brewery_id must be a GUID")]
    public string? BreweryId { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
