# Use the official .NET SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /app

COPY MeTube.UserService/*.csproj ./ 
RUN dotnet restore

COPY MeTube.UserService/ ./ 

RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"

# Ensure that migrations run at runtime, not build time
RUN dotnet publish -c Release -o out

# Use the ASP.NET runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

WORKDIR /app

COPY --from=build /app/out . 

EXPOSE 5000

CMD ["sh", "-c", "dotnet MeTube.UserService.dll"]
