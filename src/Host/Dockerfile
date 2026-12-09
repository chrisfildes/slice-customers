# syntax=docker/dockerfile:1
# Build from the repo root so the shared build props, global.json and nuget.config are available.
# Restoring Sharpwork.Common needs a GitHub token with read:packages, passed as a build secret so it never lands in a layer:
#   GITHUB_PACKAGES_TOKEN=$(gh auth token) docker build --secret id=github_packages_token,env=GITHUB_PACKAGES_TOKEN -f src/Host/Dockerfile .
# The image holds no settings for an environment: give them as environment variables when the container runs.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY global.json Directory.Build.props Directory.Packages.props nuget.config ./
COPY src/ src/
RUN --mount=type=secret,id=github_packages_token,env=GITHUB_PACKAGES_TOKEN \
    dotnet restore src/Host/Host.csproj
RUN dotnet publish src/Host/Host.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "ApiHost.dll"]
