FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY API/FgvVendas.Api.csproj API/
COPY Application/FgvVendas.Application.csproj Application/
COPY Domain/FgvVendas.Domain.csproj Domain/
COPY Infrastructure/FgvVendas.Infrastructure.csproj Infrastructure/

RUN dotnet restore API/FgvVendas.Api.csproj

COPY . .

RUN dotnet publish API/FgvVendas.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "FgvVendas.Api.dll"]