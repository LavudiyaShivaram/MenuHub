FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY MenuHub.slnx ./
COPY src/MenuHub.Api/MenuHub.Api.csproj src/MenuHub.Api/
COPY src/MenuHub.Application/MenuHub.Application.csproj src/MenuHub.Application/
COPY src/MenuHub.Domain/MenuHub.Domain.csproj src/MenuHub.Domain/
COPY src/MenuHub.Infrastructure/MenuHub.Infrastructure.csproj src/MenuHub.Infrastructure/
COPY src/MenuHub.Persistence/MenuHub.Persistence.csproj src/MenuHub.Persistence/
RUN dotnet restore src/MenuHub.Api/MenuHub.Api.csproj
COPY . .
RUN dotnet publish src/MenuHub.Api/MenuHub.Api.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MenuHub.Api.dll"]
