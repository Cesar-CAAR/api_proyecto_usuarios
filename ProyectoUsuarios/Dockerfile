# 1. Etapa de construcción
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o /app

# 2. Etapa de ejecución
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

# Render usa el puerto 8080 por defecto para servicios web
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# ¡IMPORTANTE! Cambia "NombreDeTuAPI.dll" por el nombre real de tu proyecto
ENTRYPOINT ["dotnet", "ProyectoUsuarios.dll"]