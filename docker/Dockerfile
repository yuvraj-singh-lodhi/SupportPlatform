FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/SupportPlatform.Api/SupportPlatform.Api.csproj", "src/SupportPlatform.Api/"]
COPY ["src/SupportPlatform.Application/SupportPlatform.Application.csproj", "src/SupportPlatform.Application/"]
COPY ["src/SupportPlatform.Domain/SupportPlatform.Domain.csproj", "src/SupportPlatform.Domain/"]
COPY ["src/SupportPlatform.Infrastructure/SupportPlatform.Infrastructure.csproj", "src/SupportPlatform.Infrastructure/"]

RUN dotnet restore "src/SupportPlatform.Api/SupportPlatform.Api.csproj"

COPY . .
WORKDIR "/src/src/SupportPlatform.Api"
RUN dotnet build "SupportPlatform.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SupportPlatform.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "SupportPlatform.Api.dll"]
