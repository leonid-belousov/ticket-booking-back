FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/TicketBooking.API/TicketBooking.API.csproj", "src/TicketBooking.API/"]
COPY ["src/TicketBooking.Domain/TicketBooking.Domain.csproj", "src/TicketBooking.Domain/"]
COPY ["src/TicketBooking.Infrastructure/TicketBooking.Infrastructure.csproj", "src/TicketBooking.Infrastructure/"]
RUN dotnet restore "src/TicketBooking.API/TicketBooking.API.csproj"
COPY . .
WORKDIR "/src/src/TicketBooking.API"
RUN dotnet build "./TicketBooking.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TicketBooking.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TicketBooking.API.dll"]
