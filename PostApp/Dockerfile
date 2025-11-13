# Stage 1: runtime base
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# Stage 2: build & publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["PostApp.csproj", "./"]
RUN dotnet restore "PostApp.csproj"

COPY . .
RUN dotnet publish "PostApp.csproj" -c Release -o /app/publish

# Stage 3: final
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PostApp.dll"]
