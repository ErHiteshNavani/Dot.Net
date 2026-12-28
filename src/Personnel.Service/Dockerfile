# Build context is the solution root.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/Personnel.Contracts/Personnel.Contracts.csproj src/Personnel.Contracts/
COPY src/Personnel.Service/Personnel.Service.csproj src/Personnel.Service/
RUN dotnet restore src/Personnel.Service/Personnel.Service.csproj
COPY src/Personnel.Contracts/ src/Personnel.Contracts/
COPY src/Personnel.Service/ src/Personnel.Service/
RUN dotnet publish src/Personnel.Service/Personnel.Service.csproj -c Release -o /app --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN mkdir -p /data && chown $APP_UID /data
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Personnel.Service.dll"]
