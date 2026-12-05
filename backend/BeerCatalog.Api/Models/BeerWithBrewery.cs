using System.Text.Json.Serialization;
using MongoDB.Bson.Serialization.Attributes;

namespace BeerCatalog.Api.Models;

// Result of the $lookup join: a beer together with its brewery.
[BsonIgnoreExtraElements]
public class BeerWithBrewery : Beer
{
    [BsonElement("brewery")]
    [JsonPropertyName("brewery")]
    public Brewery? Brewery { get; set; }
}
