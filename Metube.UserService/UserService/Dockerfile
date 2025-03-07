# Use the official .NET SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /app

COPY ./UserService ./
# COPY Metube.UserService/UserService ./

RUN dotnet publish -c Release -o out
# Use the official .NET SDKs runtime image
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS final

WORKDIR /app

COPY --from=build /app/out . 
RUN ls
COPY ./UserService ./ 
# COPY Metube.UserService/UserService ./ 

RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"

ENTRYPOINT ["/bin/bash", "-c", "dotnet ef database update && dotnet MeTube.UserService.dll"]
