FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/SpaceMonitor.Core/SpaceMonitor.Core.csproj", "SpaceMonitor.Core/"]
COPY ["src/SpaceMonitor.Application/SpaceMonitor.Application.csproj", "SpaceMonitor.Application/"]
COPY ["src/SpaceMonitor.Infrastructure/SpaceMonitor.Infrastructure.csproj", "SpaceMonitor.Infrastructure/"]
COPY ["src/SpaceMonitor.WebApi/SpaceMonitor.WebApi.csproj", "SpaceMonitor.WebApi/"]
RUN dotnet restore "SpaceMonitor.WebApi/SpaceMonitor.WebApi.csproj"
COPY src/ .
WORKDIR "/src/SpaceMonitor.WebApi"
RUN dotnet build "SpaceMonitor.WebApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SpaceMonitor.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SpaceMonitor.WebApi.dll"]
