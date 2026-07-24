FROM mcr.microsoft.com/dotnet/sdk:10.0 AS restore
WORKDIR /src

COPY global.json Directory.Build.props ./
COPY src/backend/Pokedex.Api/Pokedex.Api.csproj src/backend/Pokedex.Api/
COPY src/backend/Pokedex.Application/Pokedex.Application.csproj src/backend/Pokedex.Application/
COPY src/backend/Pokedex.Domain/Pokedex.Domain.csproj src/backend/Pokedex.Domain/
COPY src/backend/Pokedex.Infrastructure/Pokedex.Infrastructure.csproj src/backend/Pokedex.Infrastructure/

RUN dotnet restore src/backend/Pokedex.Api/Pokedex.Api.csproj

FROM restore AS publish
COPY src/backend/ src/backend/
RUN dotnet publish src/backend/Pokedex.Api/Pokedex.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN apt-get update \
    && apt-get install --yes --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && mkdir --parents /app/data \
    && chown "${APP_UID}:${APP_UID}" /app/data

COPY --from=publish --chown=${APP_UID}:${APP_UID} /app/publish ./

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

USER ${APP_UID}

HEALTHCHECK --interval=10s --timeout=3s --start-period=10s --retries=5 \
    CMD ["curl", "--fail", "--silent", "--show-error", "http://localhost:8080/health"]

ENTRYPOINT ["dotnet", "Pokedex.Api.dll"]
