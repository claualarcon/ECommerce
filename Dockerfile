# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar todo el repo
COPY . .

# Restaurar solución del Host
RUN dotnet restore ECommerce/ECommerce.sln

# Publicar Host
RUN dotnet publish ECommerce/ECommerce.Host.csproj -c Release -o /out --no-restore

# Etapa 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Development
ENV ASPNETCORE_URLS=http://+:5024

EXPOSE 5024

COPY --from=build /out .

ENTRYPOINT ["dotnet", "ECommerce.Host.dll"]
