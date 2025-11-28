# ============================================================
# src/Services/PaymentService/Dockerfile
# ============================================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/Common/RestaurantOrderSystem.Common/RestaurantOrderSystem.Common.csproj", "Common/"]
COPY ["src/Shared/RestaurantOrderSystem.Shared/RestaurantOrderSystem.Shared.csproj", "Shared/"]
COPY ["src/Services/PaymentService/RestaurantOrderSystem.PaymentService/RestaurantOrderSystem.PaymentService.csproj", "PaymentService/"]

RUN dotnet restore "PaymentService/RestaurantOrderSystem.PaymentService.csproj"

COPY src/Common/ Common/
COPY src/Shared/ Shared/
COPY src/Services/PaymentService/ PaymentService/

WORKDIR "/src/PaymentService"
RUN dotnet build "RestaurantOrderSystem.PaymentService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "RestaurantOrderSystem.PaymentService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RestaurantOrderSystem.PaymentService.dll"]