# syntax=docker/dockerfile:1

# --- Etapa de build ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiamos primero solo los .csproj para aprovechar la cache de capas de Docker en `dotnet restore`.
COPY MesaSitec.sln ./
COPY src/MesaSitec.Dominio/MesaSitec.Dominio.csproj src/MesaSitec.Dominio/
COPY src/MesaSitec.Aplicacion/MesaSitec.Aplicacion.csproj src/MesaSitec.Aplicacion/
COPY src/MesaSitec.Infraestructura/MesaSitec.Infraestructura.csproj src/MesaSitec.Infraestructura/
COPY src/MesaSitec.Api/MesaSitec.Api.csproj src/MesaSitec.Api/
COPY tests/MesaSitec.Tests/MesaSitec.Tests.csproj tests/MesaSitec.Tests/
RUN dotnet restore MesaSitec.sln

COPY . .
RUN dotnet publish src/MesaSitec.Api/MesaSitec.Api.csproj -c Release -o /app --no-restore

# --- Etapa de runtime ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .

EXPOSE 5080
ENTRYPOINT ["dotnet", "MesaSitec.Api.dll"]
