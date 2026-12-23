# Stage 1: Build and publish the API

FROM mcr.microsoft.com/dotnet/sdk:10.0 as build
WORKDIR /src

COPY "TechAdvisorAI.Api/TechAdvisorAI.Api.csproj" "TechAdvisorAI.Api/"
COPY "TechAdvisorAI.Application/TechAdvisorAI.Application.csproj" "TechAdvisorAI.Application/"
COPY "TechAdvisorAI.Domain/TechAdvisorAI.Domain.csproj" "TechAdvisorAI.Domain/"
COPY "TechAdvisorAI.Infrastructure/TechAdvisorAI.Infrastructure.csproj" "TechAdvisorAI.Infrastructure/"
COPY "TechAdvisorAI.Seeder/TechAdvisorAI.Seeder.csproj" "TechAdvisorAI.Seeder/"

RUN dotnet restore "TechAdvisorAI.Api/TechAdvisorAI.Api.csproj"

COPY . .

RUN dotnet publish "TechAdvisorAI.Api/TechAdvisorAI.Api.csproj" -c Release -o /app/publish

# Stage 2: API runtime

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .

EXPOSE 8080
#ENV ASPNETCORE_PORTS=8080
USER $APP_UID

ENTRYPOINT ["dotnet", "TechAdvisorAI.Api.dll"]

# Stage 4: Seeder Build
FROM build as seeder-build

WORKDIR /src/TechAdvisorAI.Seeder

RUN dotnet restore "TechAdvisorAI.Seeder.csproj"
RUN dotnet publish "TechAdvisorAI.Seeder.csproj" \
    -c Release \
    -o /app/seeder \
    --no-restore \
    /p:UseAppHost=false

# Stage 5: Seeder runtime

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS seeder

WORKDIR /app

COPY --from=seeder-build /app/seeder .

USER $APP_UID

ENTRYPOINT ["dotnet", "TechAdvisorAI.Seeder.dll"]

# Stage 6: Generate migration bundle

FROM build as migration-build
RUN dotnet tool install dotnet-ef --tool-path /tools --version 10.0.16

#RUN /tools/dotnet-ef migrations bundle --project TechAdvisorAI.Infrastructure/TechAdvisorAI.Infrastructure.csproj --startup-project TechAdvisorAI.Api/TechAdvisorAI.Api.csproj --output /app/migrations/efbundle
RUN /tools/dotnet-ef migrations bundle --project TechAdvisorAI.Infrastructure/TechAdvisorAI.Infrastructure.csproj --startup-project TechAdvisorAI.Api/TechAdvisorAI.Api.csproj --output /app/migrations/efbundle


# Stage 7: Migration runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS migrator
WORKDIR /app

COPY --from=migration-build /app/migrations/efbundle .
COPY --from=build /app/publish/appsettings.json .
USER $APP_UID

ENTRYPOINT ["./efbundle"]