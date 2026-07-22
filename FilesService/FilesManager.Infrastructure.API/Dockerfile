FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copy entire repo (build context set to repo root in compose)
COPY . .

RUN dotnet restore "FilesService/FilesManager.Infrastructure.API/FilesManager.Infrastructure.API.csproj"
RUN dotnet publish "FilesService/FilesManager.Infrastructure.API/FilesManager.Infrastructure.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FilesManager.Infrastructure.API.dll"]
