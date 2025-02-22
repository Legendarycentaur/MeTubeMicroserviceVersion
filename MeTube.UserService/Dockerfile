# Use the official .NET SDK image as a build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

# Set the working directory
WORKDIR /app

# Copy the csproj file and restore dependencies
COPY MeTube.UserService/*.csproj ./ 
RUN dotnet restore

# Copy the rest of the application code
COPY MeTube.UserService ./ 

# Build the application
RUN dotnet publish -c Release -o out

# Use the official ASP.NET runtime image for the final stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

# Set the working directory
WORKDIR /app

# Copy the built application from the build stage
COPY --from=build /app/out .

# Expose port 5000
EXPOSE 5000
RUN apt-get update && apt-get install -y curl
# Set the entry point for the application
ENTRYPOINT ["dotnet", "MeTube.UserService.dll"]