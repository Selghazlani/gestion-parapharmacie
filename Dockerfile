# Étape 1 : compilation
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/Parapharmacie.Web/Parapharmacie.Web.csproj src/Parapharmacie.Web/
RUN dotnet restore src/Parapharmacie.Web/Parapharmacie.Web.csproj
COPY src/ src/
RUN dotnet publish src/Parapharmacie.Web/Parapharmacie.Web.csproj -c Release -o /app/publish --no-restore

# Étape 2 : exécution
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys && chown -R $APP_UID /home/app/.aspnet
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Parapharmacie.Web.dll"]
