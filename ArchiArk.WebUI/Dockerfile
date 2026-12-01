# Build context is the repository root: docker build -f ArchiArk.WebUI/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# The WebUI references no other project: it only talks to the API over HTTP
COPY ArchiArk.WebUI/ArchiArk.WebUI.csproj ArchiArk.WebUI/
RUN dotnet restore ArchiArk.WebUI/ArchiArk.WebUI.csproj

COPY ArchiArk.WebUI/ ArchiArk.WebUI/
RUN dotnet publish ArchiArk.WebUI/ArchiArk.WebUI.csproj -c Release -o /app --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080 \
    TZ=Europe/Istanbul
EXPOSE 8080

# Data Protection keys (auth cookie, antiforgery) live here; a named volume is mounted over it in production
RUN mkdir /keys && chown $APP_UID /keys

USER $APP_UID
ENTRYPOINT ["dotnet", "ArchiArk.WebUI.dll"]
