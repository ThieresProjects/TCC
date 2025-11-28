FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/Common/RestaurantOrderSystem.Common/RestaurantOrderSystem.Common.csproj", "Common/"]
COPY ["src/Shared/RestaurantOrderSystem.Shared/RestaurantOrderSystem.Shared.csproj", "Shared/"]
COPY ["src/Services/ProductService/RestaurantOrderSystem.ProductService/RestaurantOrderSystem.ProductService.csproj", "ProductService/"]

RUN dotnet restore "ProductService/RestaurantOrderSystem.ProductService.csproj"

COPY src/Common/ Common/
COPY src/Shared/ Shared/
COPY src/Services/ProductService/ ProductService/

WORKDIR "/src/ProductService"
RUN dotnet build "RestaurantOrderSystem.ProductService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "RestaurantOrderSystem.ProductService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RestaurantOrderSystem.ProductService.dll"]

# ============================================================
# src/Services/OrderService/Dockerfile
# ============================================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/Common/RestaurantOrderSystem.Common/RestaurantOrderSystem.Common.csproj", "Common/"]
COPY ["src/Shared/RestaurantOrderSystem.Shared/RestaurantOrderSystem.Shared.csproj", "Shared/"]
COPY ["src/Services/OrderService/RestaurantOrderSystem.OrderService/RestaurantOrderSystem.OrderService.csproj", "OrderService/"]

RUN dotnet restore "OrderService/RestaurantOrderSystem.OrderService.csproj"

COPY src/Common/ Common/
COPY src/Shared/ Shared/
COPY src/Services/OrderService/ OrderService/

WORKDIR "/src/OrderService"
RUN dotnet build "RestaurantOrderSystem.OrderService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "RestaurantOrderSystem.OrderService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RestaurantOrderSystem.OrderService.dll"]
