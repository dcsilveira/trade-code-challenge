# BUILD
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ./src ./src

RUN dotnet restore ./src/TradeChallenge.Worker/TradeChallenge.Worker.csproj

RUN dotnet publish ./src/TradeChallenge.Worker/TradeChallenge.Worker.csproj -c Release -o /app/publish

# RUN
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 80

ENTRYPOINT ["dotnet", "TradeChallenge.Worker.dll"]