# Use the official .NET SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /app

# Copy source code for HistoryService
COPY MeTube.HistoryService/HistoryService ./

# Build and publish the application
RUN dotnet publish -c Release -o out

# Use the official .NET SDK runtime image
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS final

WORKDIR /app

# Copy built application from the build stage
COPY --from=build /app/out . 
COPY MeTube.HistoryService/HistoryService ./ 

# Install dotnet-ef for database migrations
RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"

EXPOSE 5005

# Start service and apply migrations
ENTRYPOINT ["/bin/bash", "-c", "dotnet ef database update && dotnet MeTube.HistoryService.dll"]
