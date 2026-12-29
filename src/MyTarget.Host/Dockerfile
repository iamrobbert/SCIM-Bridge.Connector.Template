# syntax=docker/dockerfile:1
# Build from the solution root, with a token for the package feed in SCIMBRIDGE_FEED_TOKEN:
#   docker build --secret id=feed_token,env=SCIMBRIDGE_FEED_TOKEN -f src/MyTarget.Host/Dockerfile -t mytarget-scim-bridge .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
# The token is only there during this step; it does not end up in the image.
RUN --mount=type=secret,id=feed_token,env=SCIMBRIDGE_FEED_TOKEN \
    dotnet publish src/MyTarget.Host/MyTarget.Host.csproj -c Release -o /app

# Chiseled image: no shell, no package manager, runs as non-root.
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "MyTarget.Host.dll"]
