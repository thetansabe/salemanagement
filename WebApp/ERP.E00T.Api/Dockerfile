#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["WebApp/ERP.E00T.Api/ERP.E00T.Api.csproj", "WebApp/ERP.E00T.Api/"]
COPY ["WebApp/ERP.E00T.Service/ERP.E00T.Service.csproj", "WebApp/ERP.E00T.Service/"]
COPY ["WebApp/ERP.E00T.Repo/ERP.E00T.Repo.csproj", "WebApp/ERP.E00T.Repo/"]
COPY ["WebApp/ERP.E00T.DataConnect/ERP.E00T.DataConnect.csproj", "WebApp/ERP.E00T.DataConnect/"]
COPY ["WebApp/ERP.Base/ERP.Base.csproj", "WebApp/ERP.Base/"]
COPY ["WebApp/ERP.DataModel/ERP.DataModel.csproj", "WebApp/ERP.DataModel/"]
RUN dotnet restore "WebApp/ERP.E00T.Api/ERP.E00T.Api.csproj"
COPY . .
WORKDIR "/src/WebApp/ERP.E00T.Api"
RUN dotnet build "ERP.E00T.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ERP.E00T.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ERP.E00T.Api.dll"]