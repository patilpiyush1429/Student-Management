FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["NuGet.Config", "./"]
COPY ["global.json", "./"]
COPY ["src/StudentManagementSystem.Api/StudentManagementSystem.Api.csproj", "src/StudentManagementSystem.Api/"]
COPY ["src/StudentManagementSystem.Application/StudentManagementSystem.Application.csproj", "src/StudentManagementSystem.Application/"]
COPY ["src/StudentManagementSystem.Domain/StudentManagementSystem.Domain.csproj", "src/StudentManagementSystem.Domain/"]
COPY ["src/StudentManagementSystem.Infrastructure/StudentManagementSystem.Infrastructure.csproj", "src/StudentManagementSystem.Infrastructure/"]

RUN dotnet restore "src/StudentManagementSystem.Api/StudentManagementSystem.Api.csproj" --configfile NuGet.Config

COPY . .

RUN dotnet publish "src/StudentManagementSystem.Api/StudentManagementSystem.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "StudentManagementSystem.Api.dll"]
