using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BeerCatalog.Api.Validation;

namespace BeerCatalog.Api.Contracts;

// Body of PUT /api/beers/{id}. Only the fields that are sent get changed; beer_id cannot be changed.
public class UpdateBeerRequest
{
    [JsonPropertyName("name")]
    [NotBlank(ErrorMessage = "name must not be empty")]
    public string? Name { get; set; }

    [JsonPropertyName("style")]
    public string? Style { get; set; }

    [JsonPropertyName("abv")]
    [Range(0.0, 70.0, ErrorMessage = "abv must be a number from 0 to 70")]
    public double? Abv { get; set; }

    [JsonPropertyName("brewery_id")]
    [GuidText(ErrorMessage = "brewery_id must be a GUID")]
    public string? BreweryId { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
