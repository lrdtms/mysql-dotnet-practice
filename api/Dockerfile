FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["api/mysql-dotnet-practice-api.csproj", "api/"]
COPY ["core/mysql-dotnet-practice-core.csproj", "core/"]
RUN dotnet restore "api/mysql-dotnet-practice-api.csproj"

COPY . .
RUN dotnet publish "api/mysql-dotnet-practice-api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "mysql-dotnet-practice-api.dll"]
