FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS base
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src

COPY Golazo.Backend.sln .
COPY ["Golazo.Backend.Application/Golazo.Backend.Application.csproj", "Golazo.Backend.Application/"]
COPY ["Golazo.Backend.Domain/Golazo.Backend.Domain.csproj", "Golazo.Backend.Domain/"]
COPY ["Golazo.Backend.Infrastructure/Golazo.Backend.Infrastructure.csproj", "Golazo.Backend.Infrastructure/"]
COPY ["Golazo.Backend.Presentation/Golazo.Backend.Presentation.csproj", "Golazo.Backend.Presentation/"]
COPY ["Golazo.Backend.Runtime/Golazo.Backend.Runtime.csproj", "Golazo.Backend.Runtime/"]

RUN dotnet restore "Golazo.Backend.sln"

COPY . .

RUN dotnet build "Golazo.Backend.sln" -c Release -o /app/build
RUN dotnet publish "Golazo.Backend.Runtime/Golazo.Backend.Runtime.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT [ "dotnet" , "Golazo.Backend.Runtime.dll" ]

