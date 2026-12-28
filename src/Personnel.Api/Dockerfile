# Build context is the solution root.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/Personnel.Contracts/Personnel.Contracts.csproj src/Personnel.Contracts/
COPY src/Personnel.Api/Personnel.Api.csproj src/Personnel.Api/
RUN dotnet restore src/Personnel.Api/Personnel.Api.csproj
COPY src/Personnel.Contracts/ src/Personnel.Contracts/
COPY src/Personnel.Api/ src/Personnel.Api/
RUN dotnet publish src/Personnel.Api/Personnel.Api.csproj -c Release -o /app --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Personnel.Api.dll"]
