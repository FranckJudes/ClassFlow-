# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

# Copier les fichiers du projet
COPY *.csproj ./
RUN dotnet restore

# Copier le reste des fichiers
COPY . ./

# Construire l'application
RUN dotnet build -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app

# Copier les fichiers publiés
COPY --from=publish /app/publish .

# Exposer les ports HTTP et HTTPS
EXPOSE 5269
EXPOSE 7288

# Définir les variables d'environnement
ENV ASPNETCORE_URLS=http://+:5269
ENV ASPNETCORE_ENVIRONMENT=Production

# Point d'entrée
ENTRYPOINT ["dotnet", "ClassFlow.dll"]

