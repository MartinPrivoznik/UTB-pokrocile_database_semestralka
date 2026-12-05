using BeerCatalog.Api.Models;
using MongoDB.Driver;

namespace BeerCatalog.Api.Data;

// One place that knows the collection names.
public class MongoContext(IMongoDatabase database)
{
    public IMongoCollection<Beer> Beers { get; } = database.GetCollection<Beer>("beers");

    public IMongoCollection<Brewery> Breweries { get; } = database.GetCollection<Brewery>("breweries");
}
