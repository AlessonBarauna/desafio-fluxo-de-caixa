FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

COPY . .

RUN dotnet restore src/CashFlow.Transactions.Api/CashFlow.Transactions.Api.csproj

RUN dotnet publish \
    src/CashFlow.Transactions.Api/CashFlow.Transactions.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "CashFlow.Transactions.Api.dll"]