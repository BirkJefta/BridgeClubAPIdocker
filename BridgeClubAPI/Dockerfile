FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Vi kopierer projektfilerne fra deres dybe stier
# 'context' i docker-compose er C:\Bridge, så vi starter derfra:
COPY ["BridgeClubAPI/BridgeClubAPI/BridgeClubAPI.csproj", "BridgeClubAPI/BridgeClubAPI/"]
COPY ["BridgeClubLib/BridgeClubLib/BridgeClubLib.csproj", "BridgeClubLib/BridgeClubLib/"]

# Kør restore på den præcise sti
RUN dotnet restore "BridgeClubAPI/BridgeClubAPI/BridgeClubAPI.csproj"

# Kopier resten af kildekoden (alle .cs filer)
COPY ["BridgeClubAPI/BridgeClubAPI/", "BridgeClubAPI/BridgeClubAPI/"]
COPY ["BridgeClubLib/BridgeClubLib/", "BridgeClubLib/BridgeClubLib/"]

# Skift mappe til hvor API-projektet bor indeni Docker
WORKDIR "/src/BridgeClubAPI/BridgeClubAPI"
RUN dotnet build "BridgeClubAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "BridgeClubAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BridgeClubAPI.dll"]