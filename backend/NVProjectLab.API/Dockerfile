FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY NVProjectLab.API/NVProjectLab.API.csproj NVProjectLab.API/
COPY NVProjectLab.Application/*.csproj NVProjectLab.Application/
COPY NVProjectLab.Domain/*.csproj NVProjectLab.Domain/
COPY NVProjectLab.Infrastructure/*.csproj NVProjectLab.Infrastructure/
RUN dotnet restore NVProjectLab.API/NVProjectLab.API.csproj
COPY NVProjectLab.API/ NVProjectLab.API/
COPY NVProjectLab.Application/ NVProjectLab.Application/
COPY NVProjectLab.Domain/ NVProjectLab.Domain/
COPY NVProjectLab.Infrastructure/ NVProjectLab.Infrastructure/
RUN dotnet publish NVProjectLab.API/NVProjectLab.API.csproj -c Release --no-restore -o /out -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "NVProjectLab.API.dll"]
