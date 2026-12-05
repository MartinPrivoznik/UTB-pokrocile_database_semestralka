using BeerCatalog.Api.Contracts;
using BeerCatalog.Api.Data;
using BeerCatalog.Api.Models;
using MongoDB.Driver;

namespace BeerCatalog.Api.Services;

public class BeerService(MongoContext context, BreweryService breweryService)
{
    public async Task<List<Beer>> GetAllAsync()
    {
        return await context.Beers
            .Find(Builders<Beer>.Filter.Empty)
            .SortBy(beer => beer.Name)
            .ToListAsync();
    }

    // Uses the text index on name and description; the most relevant beers come first.
    public async Task<List<Beer>> SearchAsync(string query)
    {
        var filter = Builders<Beer>.Filter.Text(query);
        var projection = Builders<Beer>.Projection.MetaTextScore("score");
        var sort = Builders<Beer>.Sort.MetaTextScore("score");

        return await context.Beers
            .Find(filter)
            .Project<Beer>(projection)
            .Sort(sort)
            .ToListAsync();
    }

    // Returns null when there is no beer with this id.
    public async Task<Beer?> GetByIdAsync(string beerId)
    {
        return await context.Beers
            .Find(beer => beer.BeerId == beerId)
            .FirstOrDefaultAsync();
    }

    // Joins the beer with its brewery in the database ($match, $lookup, $unwind).
    public async Task<BeerWithBrewery?> GetWithBreweryAsync(string beerId)
    {
        return await context.Beers
            .Aggregate()
            .Match(beer => beer.BeerId == beerId)
            .Lookup<Beer, Brewery, BeerWithBrewery>(
                context.Breweries,
                beer => beer.BreweryId,
                brewery => brewery.BreweryId,
                result => result.Brewery)
            // $lookup returns an array; $unwind turns it into a single object.
            .Unwind<BeerWithBrewery, BeerWithBrewery>(
                result => result.Brewery,
                new AggregateUnwindOptions<BeerWithBrewery> { PreserveNullAndEmptyArrays = true })
            .FirstOrDefaultAsync();
    }

    public async Task<(CreateBeerResult Result, Beer? Beer)> CreateAsync(CreateBeerRequest request)
    {
        // The request is already validated. Guid.ToString() gives the lowercase form used in the database.
        var breweryId = Guid.Parse(request.BreweryId!).ToString();
        if (!await breweryService.ExistsAsync(breweryId))
        {
            return (CreateBeerResult.BreweryNotFound, null);
        }

        var beer = new Beer
        {
            BeerId = Guid.Parse(request.BeerId!).ToString(),
            Name = request.Name!,
            Style = request.Style ?? "",
            Abv = request.Abv!.Value,
            BreweryId = breweryId,
            Description = request.Description ?? ""
        };

        try
        {
            await context.Beers.InsertOneAsync(beer);
        }
        catch (MongoWriteException exception)
            when (exception.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            // The unique index on beer_id rejected the insert.
            return (CreateBeerResult.DuplicateId, null);
        }

        return (CreateBeerResult.Created, beer);
    }

    public async Task<(UpdateBeerResult Result, Beer? Beer)> UpdateAsync(string beerId, UpdateBeerRequest request)
    {
        // Collect one $set for every field that was sent.
        var update = Builders<Beer>.Update;
        var changes = new List<UpdateDefinition<Beer>>();

        if (request.Name is not null)
        {
            changes.Add(update.Set(beer => beer.Name, request.Name));
        }

        if (request.Style is not null)
        {
            changes.Add(update.Set(beer => beer.Style, request.Style));
        }

        if (request.Abv is not null)
        {
            changes.Add(update.Set(beer => beer.Abv, request.Abv.Value));
        }

        if (request.BreweryId is not null)
        {
            var breweryId = Guid.Parse(request.BreweryId).ToString();
            if (!await breweryService.ExistsAsync(breweryId))
            {
                return (UpdateBeerResult.BreweryNotFound, null);
            }

            changes.Add(update.Set(beer => beer.BreweryId, breweryId));
        }

        if (request.Description is not null)
        {
            changes.Add(update.Set(beer => beer.Description, request.Description));
        }

        if (changes.Count == 0)
        {
            return (UpdateBeerResult.NothingToChange, null);
        }

        // Updates the document and returns its new version in one operation.
        var updated = await context.Beers.FindOneAndUpdateAsync<Beer>(
            beer => beer.BeerId == beerId,
            update.Combine(changes),
            new FindOneAndUpdateOptions<Beer> { ReturnDocument = ReturnDocument.After });

        return updated is null
            ? (UpdateBeerResult.BeerNotFound, null)
            : (UpdateBeerResult.Updated, updated);
    }

    // Returns false when there was no beer to delete.
    public async Task<bool> DeleteAsync(string beerId)
    {
        var result = await context.Beers.DeleteOneAsync(beer => beer.BeerId == beerId);
        return result.DeletedCount > 0;
    }
}
