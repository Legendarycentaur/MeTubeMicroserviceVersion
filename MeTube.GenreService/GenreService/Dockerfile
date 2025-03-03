# Use the official .NET SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /app

COPY MeTube.GenreService/GenreService ./

RUN dotnet publish -c Release -o out
# Use the ASP.NET runtime image
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS final

WORKDIR /app

COPY --from=build /app/out . 
COPY MeTube.GenreService/GenreService ./ 

RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"

EXPOSE 5002

ENTRYPOINT ["/bin/bash", "-c", "dotnet ef database update && dotnet MeTube.GenreService.dll"]