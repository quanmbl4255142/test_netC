# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["NetBackend.csproj", "./"]
RUN dotnet restore "NetBackend.csproj"

# Copy everything else and build
COPY . .
RUN dotnet build "NetBackend.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "NetBackend.csproj" -c Release -o /app/publish

# Final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 5000

# Copy published app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "NetBackend.dll"]
