# Build stage: the SDK image compiles and publishes the API.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Packages are restored first, so they stay cached while only the code changes.
COPY global.json ./
COPY BeerCatalog.Api/BeerCatalog.Api.csproj BeerCatalog.Api/
RUN dotnet restore BeerCatalog.Api/BeerCatalog.Api.csproj

COPY BeerCatalog.Api/ BeerCatalog.Api/
RUN dotnet publish BeerCatalog.Api/BeerCatalog.Api.csproj --configuration Release --no-restore --output /app

# Runtime stage: only the ASP.NET Core runtime and the published application.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

# The address comes from API_HOST and PORT (see Program.cs), so the default port of the image is cleared.
ENV ASPNETCORE_HTTP_PORTS=
# Run as the unprivileged user that the image provides.
USER $APP_UID

ENTRYPOINT ["dotnet", "BeerCatalog.Api.dll"]
