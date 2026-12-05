using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BeerCatalog.Api.Contracts;
using BeerCatalog.Api.Data;
using BeerCatalog.Api.Services;
using BeerCatalog.Api.Validation;
using DotNetEnv;
using MongoDB.Bson;
using MongoDB.Driver;

// ---------- Configuration ----------

// Loads backend/.env; the file is searched from the current folder upwards.
Env.TraversePath().Load();

var mongoUri = Environment.GetEnvironmentVariable("MONGODB_URI");
var databaseName = Environment.GetEnvironmentVariable("DB_NAME") ?? "beer_catalog";
var port = Environment.GetEnvironmentVariable("PORT") ?? "3000";

if (string.IsNullOrWhiteSpace(mongoUri))
{
    Console.Error.WriteLine("MONGODB_URI is missing. Copy backend/.env.example to backend/.env and fill it in.");
    return 1;
}

// ---------- Database connection ----------

MongoClient client;
IMongoDatabase database;
try
{
    client = new MongoClient(mongoUri);
    database = client.GetDatabase(databaseName);
    // Fail at startup, not on the first request, when Atlas cannot be reached.
    await database.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
}
catch (Exception exception)
{
    Console.Error.WriteLine($"Could not connect to MongoDB: {exception.Message}");
    return 1;
}

// ---------- Services ----------

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls($"http://localhost:{port}");

// One MongoClient (inside the context) for the whole application: it is thread-safe and pools connections.
builder.Services.AddSingleton(new MongoContext(database));
// Services keep no state; a new instance is created whenever one is needed.
builder.Services.AddTransient<BreweryService>();
builder.Services.AddTransient<BeerService>();

// Checks the data annotations before an endpoint runs and answers 400 by itself.
builder.Services.AddValidation();
// Errors are returned in the standard Problem Details format.
builder.Services.AddProblemDetails();
// Unreadable requests (for example broken JSON) answer 400 also in Development.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
// Numbers must be sent as JSON numbers: "abv": "5" is rejected.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

var app = builder.Build();

// Unhandled errors (for example a database failure) become 500 without internal details.
app.UseExceptionHandler();
// Gives a Problem Details body to error responses that would otherwise be empty.
app.UseStatusCodePages();

// ---------- Beers ----------

var beers = app.MapGroup("/api/beers");

beers.MapGet("/", async (BeerService service) =>
{
    return Results.Ok(await service.GetAllAsync());
});

// The default "" is needed: automatic validation skips a missing (null) value, but checks an empty one.
beers.MapGet("/search", async (
    BeerService service,
    [Required(ErrorMessage = "query is required")] string query = "") =>
{
    // Nothing found is still 200, with an empty array.
    return Results.Ok(await service.SearchAsync(query));
});

beers.MapGet("/{id}", async (string id, BeerService service) =>
{
    var beer = await service.GetByIdAsync(id);
    return beer is null ? BeerNotFound(id) : Results.Ok(beer);
});

beers.MapGet("/{id}/full", async (string id, BeerService service) =>
{
    var beer = await service.GetWithBreweryAsync(id);
    return beer is null ? BeerNotFound(id) : Results.Ok(beer);
});

beers.MapPost("/", async (CreateBeerRequest request, BeerService service) =>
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
});

beers.MapPut("/{id}", async (string id, UpdateBeerRequest request, BeerService service) =>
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
});

beers.MapDelete("/{id}", async (string id, BeerService service) =>
{
    var deleted = await service.DeleteAsync(id);
    return deleted ? Results.Ok(new { message = $"Beer {id} deleted" }) : BeerNotFound(id);
});

// ---------- Breweries ----------

app.MapGet("/api/breweries/{id}", async (
    [GuidText(ErrorMessage = "id must be a GUID")] string id,
    BreweryService service) =>
{
    var brewery = await service.GetByIdAsync(Guid.Parse(id).ToString());

    return brewery is null
        ? Results.Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Brewery {id} not found")
        : Results.Ok(brewery);
});

app.Run();
return 0;

// ---------- Error responses used more than once ----------

static IResult BeerNotFound(string id) =>
    Results.Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Beer {id} not found");

static IResult UnknownBrewery() => ValidationError(nameof(CreateBeerRequest.BreweryId), "brewery_id does not exist");

// Same shape as the 400 produced by the automatic validation.
static IResult ValidationError(string field, string message) =>
    Results.ValidationProblem(new Dictionary<string, string[]> { [field] = [message] });
