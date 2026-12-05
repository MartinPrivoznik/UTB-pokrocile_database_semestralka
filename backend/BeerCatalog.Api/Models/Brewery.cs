using System.Text.Json.Serialization;
using MongoDB.Bson.Serialization.Attributes;

namespace BeerCatalog.Api.Models;

// A document of the breweries collection.
[BsonIgnoreExtraElements]
public class Brewery
{
    [BsonElement("brewery_id")]
    [JsonPropertyName("brewery_id")]
    public string BreweryId { get; set; } = "";

    [BsonElement("name")]
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [BsonElement("city")]
    [JsonPropertyName("city")]
    public string City { get; set; } = "";

    [BsonElement("founded_year")]
    [JsonPropertyName("founded_year")]
    public int FoundedYear { get; set; }
}
