FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["MiniCommerce.sln", "."]
COPY ["Gateway/Gateway.csproj", "Gateway/"]
COPY ["Services/AuthService/AuthService.csproj", "Services/AuthService/"]
COPY ["Services/ProductService/ProductService.csproj", "Services/ProductService/"]
COPY ["Services/CartService/CartService.csproj", "Services/CartService/"]
COPY ["Services/OrderService/OrderService.csproj", "Services/OrderService/"]
COPY ["Services/NotificationService/NotificationService.csproj", "Services/NotificationService/"]
COPY ["BuildingBlocks/Contracts/Contracts.csproj", "BuildingBlocks/Contracts/"]
COPY ["BuildingBlocks/Shared/Shared.csproj", "BuildingBlocks/Shared/"]

RUN dotnet restore
COPY . .
WORKDIR "/src/."
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AuthService.dll"] # This will be overridden in docker-compose
