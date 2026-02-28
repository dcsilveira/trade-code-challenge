# MIGRATION RUN DOCKERFILE
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS migrate

WORKDIR /src

COPY ./src ./src

RUN dotnet restore ./src/TradeChallenge.API/TradeChallenge.API.csproj && \
    dotnet tool install --global dotnet-ef --version 10.0.0

ENV PATH="$PATH:/root/.dotnet/tools"

# RUN
CMD ["dotnet", "ef", "database", "update", "--project", "src/TradeChallenge.Infrastructure/TradeChallenge.Infrastructure.csproj", "--startup-project", "src/TradeChallenge.API/TradeChallenge.API.csproj"]

