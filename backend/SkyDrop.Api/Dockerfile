FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /App

COPY Skydrop.Api/Skydrop.Api.csproj Skydrop.Api/
COPY Skydrop.Events/Skydrop.Events.csproj Skydrop.Events/
RUN dotnet restore Skydrop.Api/Skydrop.Api.csproj

COPY Skydrop.Api/ Skydrop.Api/
COPY Skydrop.Events/ Skydrop.Events/
RUN dotnet publish Skydrop.Api/Skydrop.Api.csproj -c Release -o out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /App
COPY --from=build /App/out .
USER $APP_UID
ENTRYPOINT ["dotnet", "Skydrop.Api.dll"]