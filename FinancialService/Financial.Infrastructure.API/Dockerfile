FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .

RUN dotnet restore "FinancialService/Financial.Infrastructure.API/Financial.Infrastructure.API.csproj"
RUN dotnet publish "FinancialService/Financial.Infrastructure.API/Financial.Infrastructure.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Financial.Infrastructure.API.dll"]
