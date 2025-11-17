FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# COPY CostY.MainService/*.csproj ./CostY.MainService/
COPY CostY.MainService/*.sln ./mainservice/
COPY CostY.MainService/CostY.MainService.API/*.csproj ./mainservice/CostY.MainService.API/
COPY CostY.MainService/CostY.MainService.Messaging/*.csproj ./mainservice/CostY.MainService.Messaging/
COPY CostY.MainService/CostY.MainService.Domain/*.csproj ./mainservice/CostY.MainService.Domain/
COPY CostY.MainService/CostY.MainService.Database/*.csproj ./mainservice/CostY.MainService.Database/
COPY ../CostY.Messaging.Contracts ./CostY.Messaging.Contracts/

RUN dotnet restore ./mainservice/CostY.MainService.sln

COPY ./CostY.MainService ./mainservice/

RUN dotnet publish ./mainservice/CostY.MainService.sln -c Release -o /app/publish

FROM base AS final
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CostY.MainService.API.dll"]