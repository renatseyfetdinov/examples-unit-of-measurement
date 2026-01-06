# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["UomApi/UomApi.csproj", "UomApi/"]
COPY ["UomApi.Services/UomApi.Services.csproj", "UomApi.Services/"]
COPY ["UomApi.Data/UomApi.Data.csproj", "UomApi.Data/"]

# Restore dependencies
RUN dotnet restore "UomApi/UomApi.csproj"

# Copy all source files
COPY . .

# Build the application
WORKDIR "/src/UomApi"
RUN dotnet build "UomApi.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "UomApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Create a non-root user
RUN groupadd -r appuser && useradd -r -g appuser appuser

# Copy published application
COPY --from=publish /app/publish .

# Change ownership to non-root user
RUN chown -R appuser:appuser /app

# Switch to non-root user
USER appuser

# Expose port
EXPOSE 8080

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Entry point
ENTRYPOINT ["dotnet", "UomApi.dll"]

