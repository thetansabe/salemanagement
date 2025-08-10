#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["WebApp/ERP.Counter.Api/ERP.Counter.Api.csproj", "WebApp/ERP.Counter.Api/"]
COPY ["WebApp/ERP.Counter.Service/ERP.Counter.Service.csproj", "WebApp/ERP.Counter.Service/"]
COPY ["WebApp/ERP.Counter.Helper/ERP.Counter.Helper.csproj", "WebApp/ERP.Counter.Helper/"]
COPY ["WebApp/ERP.Counter.Repo/ERP.Counter.Repo.csproj", "WebApp/ERP.Counter.Repo/"]
COPY ["WebApp/ERP.Base/ERP.Base.csproj", "WebApp/ERP.Base/"]
COPY ["WebApp/ERP.DataModel/ERP.DataModel.csproj", "WebApp/ERP.DataModel/"]
COPY ["WebApp/ERP.Counter.DataConnect/ERP.Counter.DataConnect.csproj", "WebApp/ERP.Counter.DataConnect/"]
RUN dotnet restore "WebApp/ERP.Counter.Api/ERP.Counter.Api.csproj"
COPY . .
WORKDIR "/src/WebApp/ERP.Counter.Api"
RUN dotnet build "ERP.Counter.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ERP.Counter.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ERP.Counter.Api.dll"]