FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["OnGaki_Server.csproj", "./"]
RUN dotnet restore "OnGaki_Server.csproj"

COPY . .
RUN dotnet publish "OnGaki_Server.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# The checked-in appsettings.json binds to a host-specific address. Override it
# so Kestrel listens on the container interface; publish the host port with -p.
ENV Kestrel__Endpoints__Https__Url=http://0.0.0.0:8080

EXPOSE 8080
COPY --from=build /app/publish/ ./
ENTRYPOINT ["dotnet", "OnGaki_Server.dll"]
