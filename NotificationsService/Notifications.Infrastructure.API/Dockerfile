FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .

RUN dotnet restore "NotificationsService/Notifications.Infrastructure.API/Notifications.Infrastructure.API.csproj"
RUN dotnet publish "NotificationsService/Notifications.Infrastructure.API/Notifications.Infrastructure.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Notifications.Infrastructure.API.dll"]
