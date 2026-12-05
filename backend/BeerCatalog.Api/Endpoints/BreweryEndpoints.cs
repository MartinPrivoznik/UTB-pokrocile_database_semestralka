using BeerCatalog.Api.Services;
using BeerCatalog.Api.Validation;

namespace BeerCatalog.Api.Endpoints;

public static class BreweryEndpoints
{
    public static void MapBreweryEndpoints(this WebApplication app)
    {
        var breweries = app.MapGroup("/api/breweries");

        breweries.MapGet("/", GetAll);
        breweries.MapGet("/{id}", GetById);
    }

    private static async Task<IResult> GetAll(BreweryService service)
    {
        return Results.Ok(await service.GetAllAsync());
    }

    private static async Task<IResult> GetById(
        [GuidText(ErrorMessage = "id must be a GUID")] string id,
        BreweryService service)
    {
        var brewery = await service.GetByIdAsync(Guid.Parse(id).ToString());

        return brewery is null
            ? Results.Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Brewery {id} not found")
            : Results.Ok(brewery);
    }
}
