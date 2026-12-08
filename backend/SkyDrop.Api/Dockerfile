FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /App

COPY SkyDrop.Api/SkyDrop.Api.csproj SkyDrop.Api/
COPY Skydrop.Events/Skydrop.Events.csproj Skydrop.Events/
RUN dotnet restore SkyDrop.Api/SkyDrop.Api.csproj

COPY SkyDrop.Api/ SkyDrop.Api/
COPY Skydrop.Events/ Skydrop.Events/
RUN dotnet publish SkyDrop.Api/SkyDrop.Api.csproj -c Release -o out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /App
COPY --from=build /App/out .
USER $APP_UID
ENTRYPOINT ["dotnet", "SkyDrop.Api.dll"]