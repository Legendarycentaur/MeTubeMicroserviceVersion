# Use the official .NET SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /app

COPY Metube.UserService/UserService ./

# Run migrations at runtime, not build time
RUN dotnet publish -c Release -o out
# Use the ASP.NET runtime image
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS final

WORKDIR /app

COPY --from=build /app/out . 
COPY Metube.UserService/UserService ./ 

RUN dotnet tool install --global dotnet-ef
ENV PATH="${PATH}:/root/.dotnet/tools"
ENTRYPOINT [ "./entrypoint.sh" ]
