FROM mcr.microsoft.com/dotnet/sdk:9.0-noble AS build
WORKDIR /source

COPY Directory.Build.props Directory.Build.targets global.json NuGet.config .editorconfig ./
COPY src/GtMotive.Estimate.Microservice.Domain/*.csproj src/GtMotive.Estimate.Microservice.Domain/
COPY src/GtMotive.Estimate.Microservice.ApplicationCore/*.csproj src/GtMotive.Estimate.Microservice.ApplicationCore/
COPY src/GtMotive.Estimate.Microservice.Infrastructure/*.csproj src/GtMotive.Estimate.Microservice.Infrastructure/
COPY src/GtMotive.Estimate.Microservice.Api/*.csproj src/GtMotive.Estimate.Microservice.Api/
COPY src/GtMotive.Estimate.Microservice.Host/*.csproj src/GtMotive.Estimate.Microservice.Host/

RUN dotnet restore src/GtMotive.Estimate.Microservice.Host/GtMotive.Estimate.Microservice.Host.csproj

COPY src/ src/

RUN dotnet publish \
    src/GtMotive.Estimate.Microservice.Host/GtMotive.Estimate.Microservice.Host.csproj \
    --configuration Release \
    --no-restore \
    --output /app

FROM mcr.microsoft.com/dotnet/aspnet:9.0-noble AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app .

ENTRYPOINT ["dotnet", "GtMotive.Estimate.Microservice.Host.dll"]
