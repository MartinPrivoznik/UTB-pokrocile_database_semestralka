using BeerCatalog.Api.Data;
using BeerCatalog.Api.Models;
using MongoDB.Driver;

namespace BeerCatalog.Api.Services;

public class BreweryService(MongoContext context)
{
    public async Task<List<Brewery>> GetAllAsync()
    {
        return await context.Breweries
            .Find(Builders<Brewery>.Filter.Empty)
            .SortBy(brewery => brewery.Name)
            .ToListAsync();
    }

    // Returns null when there is no brewery with this id.
    public async Task<Brewery?> GetByIdAsync(string breweryId)
    {
        return await context.Breweries
            .Find(brewery => brewery.BreweryId == breweryId)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsAsync(string breweryId)
    {
        return await context.Breweries
            .Find(brewery => brewery.BreweryId == breweryId)
            .AnyAsync();
    }
}
