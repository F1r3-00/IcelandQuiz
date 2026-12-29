# FASE 1: COMPILAZIONE
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copia il progetto e ripristina i pacchetti
COPY ["IcelandQ.csproj", "./"]

RUN dotnet restore "IcelandQ.csproj"

# Copia il resto dei file
COPY . .

# Compila l'applicazione
RUN dotnet publish "IcelandQ.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false


# FASE 2: ESECUZIONE
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

# Ambiente di produzione
ENV ASPNETCORE_ENVIRONMENT=Production

# Porta utilizzata da Render
EXPOSE 10000

# Avvio dell'applicazione sulla porta assegnata da Render
ENTRYPOINT ["sh", "-c", "dotnet IcelandQ.dll --urls http://0.0.0.0:${PORT:-10000}"]

Add Dockerfile for .NET 10 deployment
