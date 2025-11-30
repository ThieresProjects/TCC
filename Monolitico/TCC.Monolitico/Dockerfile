# ---------------- BUILD STAGE ----------------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia csproj e restaura dependências
COPY *.csproj ./
RUN dotnet restore

# Copia todo o projeto e compila
COPY . .
RUN dotnet publish -c Debug -o /app/publish

# ---------------- RUNTIME STAGE ----------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

#EXPOSE 8080

ENTRYPOINT ["dotnet", "TCC.Monolitico.dll"]
