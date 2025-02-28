FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /app
EXPOSE 80
COPY MeTube.AzureService/AzureService ./

RUN dotnet publish -c Release -o out
# Use the ASP.NET runtime image
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS final

WORKDIR /app

COPY --from=build /app/out . 
COPY MeTube.AzureService/AzureService ./
EXPOSE 80

RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"

ENTRYPOINT ["/bin/bash", "-c", "ls && dotnet dev-certs https --trust && dotnet AzureService.dll"]
