FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /app
EXPOSE 80
COPY . ./

RUN dotnet publish -c Release -o out
# Use the ASP.NET runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

WORKDIR /app

COPY --from=build /app/out .
EXPOSE 80

#dotnet ef database update &&
ENTRYPOINT ["dotnet","MeTube.HistoryService.dll"]
