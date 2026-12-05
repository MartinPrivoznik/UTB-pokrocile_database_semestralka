using System.Text.Json.Serialization;
using BeerCatalog.Api.Data;
using BeerCatalog.Api.Endpoints;
using BeerCatalog.Api.Services;
using DotNetEnv;
using MongoDB.Bson;
using MongoDB.Driver;

// ---------- Configuration ----------

// Loads backend/.env; the file is searched from the current folder upwards.
Env.TraversePath().Load();

var mongoUri = Environment.GetEnvironmentVariable("MONGODB_URI");
var databaseName = Environment.GetEnvironmentVariable("DB_NAME") ?? "beer_catalog";
var port = Environment.GetEnvironmentVariable("PORT") ?? "3000";
// Only this computer by default; in Docker it is 0.0.0.0, so that the published port reaches the API.
var host = Environment.GetEnvironmentVariable("API_HOST") ?? "localhost";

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
builder.WebHost.UseUrls($"http://{host}:{port}");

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

// ---------- Endpoints ----------

app.MapBeerEndpoints();
app.MapBreweryEndpoints();

app.Run();
return 0;
