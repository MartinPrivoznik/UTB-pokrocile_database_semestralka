namespace BeerCatalog.Api.Services;

public enum CreateBeerResult
{
    Created,
    DuplicateId,
    BreweryNotFound
}

public enum UpdateBeerResult
{
    Updated,
    NothingToChange,
    BreweryNotFound,
    BeerNotFound
}
