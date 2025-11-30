# ============================================================
# src/Services/PagamentoService/Dockerfile
# ============================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Common/TCC.EventDriven.Common/TCC.EventDriven.Common.csproj", "./Common/TCC.EventDriven.Common/"]
COPY ["src/Shared/TCC.EventDriven.Shared/TCC.EventDriven.Shared.csproj", "./Shared/TCC.EventDriven.Shared/"]
COPY ["src/Services/TCC.EventDriven.PagamentoService/TCC.EventDriven.PagamentoService.csproj", "./Services/TCC.EventDriven.PagamentoService/"]
RUN dotnet restore "Services/TCC.EventDriven.PagamentoService/TCC.EventDriven.PagamentoService.csproj"
COPY . .
WORKDIR "/src/src/Services/TCC.EventDriven.PagamentoService"
RUN dotnet build "TCC.EventDriven.PagamentoService.csproj" -c Release -o /app/build

FROM build AS publish
WORKDIR /src
RUN dotnet publish "src/Services/TCC.EventDriven.PagamentoService/TCC.EventDriven.PagamentoService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TCC.EventDriven.PagamentoService.dll"]


