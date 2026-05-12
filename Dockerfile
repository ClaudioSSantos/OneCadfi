# Etapa de build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["OneCadfi.API/OneCadfi.API.csproj", "OneCadfi.API/"]
RUN dotnet restore "OneCadfi.API/OneCadfi.API.csproj"

COPY . .
WORKDIR "/src/OneCadfi.API"
RUN dotnet publish "OneCadfi.API.csproj" -c Release -o /app/publish

# Etapa de runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OneCadfi.API.dll"]