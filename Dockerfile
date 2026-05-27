# Use the official image as a parent image
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80

# Use the SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build-env
WORKDIR /src

# Copy csproj and restore as distinct layers
COPY AlfaMP.Server/*.csproj ./AlfaMP.Server/
COPY libs/*.dll ./libs/

# Assuming AlfaMP.Core is a dependency, if not, you can comment out the next line
COPY AlfaMP.Core/*.csproj ./AlfaMP.Core/

RUN dotnet restore AlfaMP.Server/AlfaMP.Server.csproj

# Copy everything else and build
COPY . .
WORKDIR /src/AlfaMP.Server
RUN dotnet publish -c Release -o /app

# Build runtime image
FROM base AS final
WORKDIR /app
COPY --from=build-env /app .
ENTRYPOINT ["dotnet", "AlfaMP.Server.dll"]
