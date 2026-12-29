
# FASE 1: COMPILAZIONE
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["IcelandQ.csproj", "./"]

RUN dotnet restore "IcelandQ.csproj"

COPY . .

RUN dotnet publish "IcelandQ.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# FASE 2: ESECUZIONE
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 10000

ENTRYPOINT ["sh", "-c", "dotnet IcelandQ.dll --urls http://0.0.0.0:${PORT:-10000}"]
