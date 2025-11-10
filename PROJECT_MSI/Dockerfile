# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["PROJECT_MSI.csproj", "./"]
RUN dotnet restore "PROJECT_MSI.csproj"

# Copy everything else and build
COPY . .
RUN dotnet build "PROJECT_MSI.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "PROJECT_MSI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Create directory for uploads
RUN mkdir -p /app/wwwroot/uploads

# Copy published app
COPY --from=publish /app/publish .

# Copy entrypoint script
COPY entrypoint.sh /app/entrypoint.sh
RUN chmod +x /app/entrypoint.sh

# Set environment variable
ENV ASPNETCORE_ENVIRONMENT=Production

# Expose port (Render sẽ tự động set PORT env variable)
EXPOSE 8080

# Use entrypoint script to read PORT from environment
ENTRYPOINT ["/app/entrypoint.sh"]

