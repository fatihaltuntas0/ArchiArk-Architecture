# Build context is the repository root: docker build -f ArchiArk.API/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Project files first so the restore layer is cached until a package changes
COPY ArchiArk.API/ArchiArk.API.csproj ArchiArk.API/
COPY ArchiArk.Business/ArchiArk.Business.csproj ArchiArk.Business/
COPY ArchiArk.DataAccess/ArchiArk.DataAccess.csproj ArchiArk.DataAccess/
COPY ArchiArk.Entity/ArchiArk.Entity.csproj ArchiArk.Entity/
RUN dotnet restore ArchiArk.API/ArchiArk.API.csproj

COPY ArchiArk.API/ ArchiArk.API/
COPY ArchiArk.Business/ ArchiArk.Business/
COPY ArchiArk.DataAccess/ ArchiArk.DataAccess/
COPY ArchiArk.Entity/ ArchiArk.Entity/
RUN dotnet publish ArchiArk.API/ArchiArk.API.csproj -c Release -o /app --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .

# Plain HTTP inside the container (the reverse proxy terminates TLS); Istanbul time because the code uses DateTime.Now
ENV ASPNETCORE_URLS=http://+:8080 \
    TZ=Europe/Istanbul
EXPOSE 8080

# Never run as root
USER $APP_UID
ENTRYPOINT ["dotnet", "ArchiArk.API.dll"]
