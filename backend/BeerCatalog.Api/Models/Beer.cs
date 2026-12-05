using System.Text.Json.Serialization;
using MongoDB.Bson.Serialization.Attributes;

namespace BeerCatalog.Api.Models;

// A document of the beers collection. MongoDB's _id is ignored; beers are addressed by beer_id.
[BsonIgnoreExtraElements]
public class Beer
{
    [BsonElement("beer_id")]
    [JsonPropertyName("beer_id")]
    public string BeerId { get; set; } = "";

    [BsonElement("name")]
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [BsonElement("style")]
    [JsonPropertyName("style")]
    public string Style { get; set; } = "";

    [BsonElement("abv")]
    [JsonPropertyName("abv")]
    public double Abv { get; set; }

    [BsonElement("brewery_id")]
    [JsonPropertyName("brewery_id")]
    public string BreweryId { get; set; } = "";

    [BsonElement("description")]
    [JsonPropertyName("description")]
    public string Description { get; set; } = "";

    // Filled only by the text search; left out of JSON and of stored documents otherwise.
    [BsonElement("score")]
    [BsonIgnoreIfNull]
    [JsonPropertyName("score")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Score { get; set; }
}
