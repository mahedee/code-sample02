# Build and publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/InventoryManagement.Api/InventoryManagement.Api.csproj", "src/InventoryManagement.Api/"]
RUN dotnet restore "src/InventoryManagement.Api/InventoryManagement.Api.csproj"

COPY . .
WORKDIR /src/src/InventoryManagement.Api
RUN dotnet publish "InventoryManagement.Api.csproj" -c Release -o /app/publish --no-restore

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "InventoryManagement.Api.dll"]
