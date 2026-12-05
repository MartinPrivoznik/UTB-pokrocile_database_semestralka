using System.ComponentModel.DataAnnotations;
using BeerCatalog.Api.Contracts;
using BeerCatalog.Api.Services;

namespace BeerCatalog.Api.Endpoints;

public static class BeerEndpoints
{
    public static void MapBeerEndpoints(this WebApplication app)
    {
        var beers = app.MapGroup("/api/beers");

        beers.MapGet("/", GetAll);
        beers.MapGet("/search", Search);
        beers.MapGet("/{id}", GetById);
        beers.MapGet("/{id}/full", GetWithBrewery);
        beers.MapPost("/", Create);
        beers.MapPut("/{id}", Update);
        beers.MapDelete("/{id}", Delete);
    }

    private static async Task<IResult> GetAll(BeerService service)
    {
        return Results.Ok(await service.GetAllAsync());
    }

    // The default "" is needed: automatic validation skips a missing (null) value, but checks an empty one.
    private static async Task<IResult> Search(
        BeerService service,
        [Required(ErrorMessage = "query is required")] string query = "")
    {
        // Nothing found is still 200, with an empty array.
        return Results.Ok(await service.SearchAsync(query));
    }

    private static async Task<IResult> GetById(string id, BeerService service)
    {
        var beer = await service.GetByIdAsync(id);
        return beer is null ? BeerNotFound(id) : Results.Ok(beer);
    }

    private static async Task<IResult> GetWithBrewery(string id, BeerService service)
    {
        var beer = await service.GetWithBreweryAsync(id);
        return beer is null ? BeerNotFound(id) : Results.Ok(beer);
    }

    private static async Task<IResult> Create(CreateBeerRequest request, BeerService service)
    {
        var (result, beer) = await service.CreateAsync(request);

        return result switch
        {
            CreateBeerResult.BreweryNotFound => UnknownBrewery(),
            CreateBeerResult.DuplicateId => Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                detail: $"Beer {request.BeerId} already exists"),
            _ => Results.Created($"/api/beers/{beer!.BeerId}", beer)
        };
    }

    private static async Task<IResult> Update(string id, UpdateBeerRequest request, BeerService service)
    {
        var (result, beer) = await service.UpdateAsync(id, request);

        return result switch
        {
            UpdateBeerResult.NothingToChange => ValidationError(
                "body", "Send at least one field to change: name, style, abv, brewery_id, description"),
            UpdateBeerResult.BreweryNotFound => UnknownBrewery(),
            UpdateBeerResult.BeerNotFound => BeerNotFound(id),
            _ => Results.Ok(beer)
        };
    }

    private static async Task<IResult> Delete(string id, BeerService service)
    {
        var deleted = await service.DeleteAsync(id);
        return deleted ? Results.Ok(new { message = $"Beer {id} deleted" }) : BeerNotFound(id);
    }

    // ---------- Error responses used more than once ----------

    private static IResult BeerNotFound(string id) =>
        Results.Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Beer {id} not found");

    private static IResult UnknownBrewery() =>
        ValidationError(nameof(CreateBeerRequest.BreweryId), "brewery_id does not exist");

    // Same shape as the 400 produced by the automatic validation.
    private static IResult ValidationError(string field, string message) =>
        Results.ValidationProblem(new Dictionary<string, string[]> { [field] = [message] });
}
