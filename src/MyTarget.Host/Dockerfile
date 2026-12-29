# Build from the solution root:
#   docker build -f src/MyTarget.Host/Dockerfile -t mytarget-scim-bridge .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/MyTarget.Host/MyTarget.Host.csproj -c Release -o /app

# Chiseled image: no shell, no package manager, runs as non-root.
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "MyTarget.Host.dll"]
