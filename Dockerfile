# Railway builds the site from this file (its auto-builder doesn't do .NET).

# 1. Build: the SDK image compiles the site
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
# Packages first, in their own layer: an essay edit doesn't download them again
COPY Hello_Eliza/Hello_Eliza.csproj Hello_Eliza/
RUN dotnet restore Hello_Eliza/Hello_Eliza.csproj
COPY Hello_Eliza/ Hello_Eliza/
RUN dotnet publish Hello_Eliza/Hello_Eliza.csproj -c Release -o /app --no-restore

# 2. Run: a smaller image with only the runtime and the published site
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

# Railway's proxy handles https and talks plain http to the app. This tells the app
# to believe the proxy's X-Forwarded-Proto header, so it knows visitors are on https.
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true

# Not root
USER $APP_UID

# Railway picks the port and passes it in $PORT; 8080 is for running this image yourself
CMD ["sh", "-c", "ASPNETCORE_HTTP_PORTS=${PORT:-8080} exec dotnet Hello_Eliza.dll"]
