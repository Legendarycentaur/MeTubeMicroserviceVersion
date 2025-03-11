# Use the official .NET SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /app

COPY . ./

RUN dotnet publish -c Release -o out
# Use the official .NET SDKs runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

WORKDIR /app

COPY --from=build /app/out . 

ENTRYPOINT ["dotnet", "MeTube.UserService.dll"]
