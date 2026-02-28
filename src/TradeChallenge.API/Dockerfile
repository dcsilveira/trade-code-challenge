# BUILD
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ./src ./src

RUN dotnet restore ./src/TradeChallenge.API/TradeChallenge.API.csproj

RUN dotnet publish ./src/TradeChallenge.API/TradeChallenge.API.csproj -c Release -o /app/publish

# RUN
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 80

ENTRYPOINT ["dotnet", "TradeChallenge.API.dll"]