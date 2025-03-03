# Använd en officiell .NET 9.0 SDK image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5005

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["HistoryService/MeTube.HistoryService.csproj", "HistoryService/"]
RUN dotnet restore "HistoryService/MeTube.HistoryService.csproj"

COPY . .
WORKDIR "/src/HistoryService"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MeTube.HistoryService.dll"]

