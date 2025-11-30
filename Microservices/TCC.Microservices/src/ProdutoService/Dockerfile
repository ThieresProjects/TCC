FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/ProdutoService/ProdutoService.csproj", "./ProdutoService/"]
COPY ["src/Shared/Shared.csproj", "./Shared/"]
RUN dotnet restore "ProdutoService/ProdutoService.csproj"
COPY . .
WORKDIR "/src/src/ProdutoService"
RUN dotnet build "ProdutoService.csproj" -c Release -o /app/build

FROM build AS publish
WORKDIR /src
RUN dotnet publish "src/ProdutoService/ProdutoService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProdutoService.dll"]
