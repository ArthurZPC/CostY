FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5050

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY CostY.AIService/*.sln ./aiservice/

COPY ../CostY.Messaging.Contracts ./CostY.Messaging.Contracts/
COPY CostY.AIService/CostY.AIService.Messaging/*.csproj ./aiservice/CostY.AIService.Messaging/

COPY CostY.AIService/CostY.AIService.API/*.sln ./aiservice/CostY.AIService.API/
COPY CostY.AIService/CostY.AIService.API/*.csproj ./aiservice/CostY.AIService.API/

RUN dotnet restore ./aiservice/CostY.AIService.sln


COPY ./CostY.AIService/ ./aiservice/

RUN dotnet publish ./aiservice/CostY.AIService.sln -c Release -o /app/publish

FROM base AS final
WORKDIR /app

RUN apt-get update && apt-get install -y \
    libc6 \
    libstdc++6 \
    libgomp1 \
    libopenblas-dev \
 && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CostY.AIService.API.dll"]