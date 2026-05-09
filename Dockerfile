# === STAGE 1: BUILD ===
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копируем csproj и восстанавливаем зависимости
COPY NetworkThreats.csproj .
RUN dotnet restore

# Копируем весь код и публикуем в Release
COPY . .
RUN dotnet publish -c Release -o /app/publish

# === STAGE 2: RUNTIME ===
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Устанавливаем ICU для корректной работы культур
RUN apt-get update && apt-get install -y --no-install-recommends \
    libicu72 \
    && rm -rf /var/lib/apt/lists/*

# Копируем опубликованное приложение из стадии build
COPY --from=build /app/publish .

# Явно указываем порт внутри контейнера
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Запуск приложения
ENTRYPOINT ["dotnet", "NetworkThreats.dll"]