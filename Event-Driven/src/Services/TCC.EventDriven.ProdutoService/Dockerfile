# ============================================================
# src/Services/ProdutoService/Dockerfile
# ============================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Common/TCC.EventDriven.Common/TCC.EventDriven.Common.csproj", "./Common/TCC.EventDriven.Common/"]
COPY ["src/Shared/TCC.EventDriven.Shared/TCC.EventDriven.Shared.csproj", "./Shared/TCC.EventDriven.Shared/"]
COPY ["src/Services/TCC.EventDriven.ProdutoService/TCC.EventDriven.ProdutoService.csproj", "./Services/TCC.EventDriven.ProdutoService/"]
RUN dotnet restore "Services/TCC.EventDriven.ProdutoService/TCC.EventDriven.ProdutoService.csproj"
COPY . .
WORKDIR "/src/src/Services/TCC.EventDriven.ProdutoService"
RUN dotnet build "TCC.EventDriven.ProdutoService.csproj" -c Release -o /app/build

FROM build AS publish
WORKDIR /src
RUN dotnet publish "src/Services/TCC.EventDriven.ProdutoService/TCC.EventDriven.ProdutoService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TCC.EventDriven.ProdutoService.dll"]


