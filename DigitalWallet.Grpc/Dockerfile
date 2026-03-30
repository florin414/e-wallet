FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DigitalWallet.Grpc/DigitalWallet.Grpc.csproj", "DigitalWallet.Grpc/"]
COPY ["DigitalWallet.Infrastructure/DigitalWallet.Infrastructure.csproj", "DigitalWallet.Infrastructure/"]
COPY ["DigitalWallet.Application/DigitalWallet.Application.csproj", "DigitalWallet.Application/"]
COPY ["DigitalWallet.Domain/DigitalWallet.Domain.csproj", "DigitalWallet.Domain/"]
RUN dotnet restore "DigitalWallet.Grpc/DigitalWallet.Grpc.csproj"
COPY . .
WORKDIR "/src/DigitalWallet.Grpc"
RUN dotnet build "./DigitalWallet.Grpc.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DigitalWallet.Grpc.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DigitalWallet.Grpc.dll"]
