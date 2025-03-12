# Use the official .NET SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /app

COPY ApiGatewayService/ApiGatewayService.csproj ./ApiGatewayService/
WORKDIR /app/ApiGatewayService
RUN dotnet restore

WORKDIR /app
COPY . .

RUN dotnet publish ApiGatewayService/ApiGatewayService.csproj -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

WORKDIR /app

COPY --from=build /app/out . 

ENTRYPOINT ["dotnet", "ApiGatewayService.dll"]
