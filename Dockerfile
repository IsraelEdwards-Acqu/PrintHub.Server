# ==========================================
# PRINTHUB SERVER - BUILD STAGE
# ==========================================

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Copy project file first
COPY PrintHub.Api/PrintHub.Api.csproj PrintHub.Api/

# Restore dependencies
RUN dotnet restore PrintHub.Api/PrintHub.Api.csproj

# Copy API source files
COPY PrintHub.Api/ PrintHub.Api/

# Publish the API
RUN dotnet publish PrintHub.Api/PrintHub.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false


# ==========================================
# PRINTHUB SERVER - RUNTIME STAGE
# ==========================================

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "PrintHub.Api.dll"]
