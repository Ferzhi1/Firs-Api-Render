# Etapa 1: Compilación
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# Copiamos el csproj y restauramos dependencias
COPY ["FirstApi/FirstApi.csproj", "FirstApi/"]
RUN dotnet restore "FirstApi/FirstApi.csproj"

# Copiamos el resto del código y publicamos
COPY . .
WORKDIR "/src/FirstApi"
RUN dotnet publish "FirstApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Ejecución (imagen ligera)
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Configuramos el puerto estándar para contenedores y Render
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "FirstApi.dll"]