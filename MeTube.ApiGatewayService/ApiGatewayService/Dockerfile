# Use the official .NET SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /app
EXPOSE 80
COPY MeTube.ApiGatewayService/ApiGatewayService ./

RUN dotnet publish -c Release -o out
# Use the official .NET SDKs runtime image
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS final

WORKDIR /app

COPY --from=build /app/out . 
COPY MeTube.ApiGatewayService/ApiGatewayService ./ 
EXPOSE 80
RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"

ENTRYPOINT ["/bin/bash", "-c", "dotnet ApiGatewayService.dll"]
