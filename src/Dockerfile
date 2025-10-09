FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

COPY src/GtMotive.Estimate.Microservice.Host/GtMotive.Estimate.Microservice.Host.csproj GtMotive.Estimate.Microservice.Host/
COPY src/GtMotive.Estimate.Microservice.Api/GtMotive.Estimate.Microservice.Api.csproj GtMotive.Estimate.Microservice.Api/
COPY src/GtMotive.Estimate.Microservice.ApplicationCore/GtMotive.Estimate.Microservice.ApplicationCore.csproj GtMotive.Estimate.Microservice.ApplicationCore/
COPY src/GtMotive.Estimate.Microservice.Domain/GtMotive.Estimate.Microservice.Domain.csproj GtMotive.Estimate.Microservice.Domain/
COPY src/GtMotive.Estimate.Microservice.Infrastructure/GtMotive.Estimate.Microservice.Infrastructure.csproj GtMotive.Estimate.Microservice.Infrastructure/

RUN dotnet restore GtMotive.Estimate.Microservice.Host/GtMotive.Estimate.Microservice.Host.csproj

COPY src/GtMotive.Estimate.Microservice.Host/ GtMotive.Estimate.Microservice.Host/
COPY src/GtMotive.Estimate.Microservice.Api/ GtMotive.Estimate.Microservice.Api/
COPY src/GtMotive.Estimate.Microservice.ApplicationCore/ GtMotive.Estimate.Microservice.ApplicationCore/
COPY src/GtMotive.Estimate.Microservice.Domain/ GtMotive.Estimate.Microservice.Domain/
COPY src/GtMotive.Estimate.Microservice.Infrastructure/ GtMotive.Estimate.Microservice.Infrastructure/

WORKDIR /src/GtMotive.Estimate.Microservice.Host

RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Cierro 443 por no montar certificados
EXPOSE 8080
# EXPOSE 443

COPY --from=build /app/publish .

LABEL maintainer="Eduardo Briz"
LABEL version="1.0"
LABEL description="Microservicio Estimate para GtMotive"
ENTRYPOINT ["dotnet", "GtMotive.Estimate.Microservice.Host.dll"]
