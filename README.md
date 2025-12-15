# Notatnik API

Proste API REST do zarządzania notatkami z autoryzacją JWT, zbudowane w ASP.NET Core.

## Wymagania

- .NET 9.0 SDK
- PostgreSQL (lokalnie lub zdalnie)

## Konfiguracja

### 1. Baza danych PostgreSQL

Upewnij się, że PostgreSQL jest uruchomiony i skonfiguruj connection string w pliku `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=notatnik_db;Username=postgres;Password=postgres"
  }
}
```

Dostosuj parametry połączenia do swojej konfiguracji PostgreSQL.

### 2. Konfiguracja JWT

Sekcja `JwtSettings` w `appsettings.json` zawiera konfigurację tokenów JWT:

```json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLong!",
    "Issuer": "notatnik-api",
    "Audience": "notatnik-api",
    "ExpirationMinutes": "60"
  }
}
```

**Uwaga:** W środowisku produkcyjnym zmień `SecretKey` na bezpieczny, losowy klucz.

## Uruchomienie

### 1. Przywróć pakiety NuGet

```bash
dotnet restore
```

### 2. Utwórz migracje (jeśli jeszcze nie istnieją)

```bash
cd notatnik-api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 3. Uruchom aplikację

```bash
dotnet run --project notatnik-api
```

Aplikacja będzie dostępna pod adresami:

- HTTPS: `https://localhost:7201`
- HTTP: `http://localhost:5063`

Porty mogą się różnić w zależności od konfiguracji w `launchSettings.json`.

## Endpointy API

### Autoryzacja

- `POST /register` - Rejestracja użytkownika

  ```json
  {
    "email": "user@example.com",
    "password": "Password123"
  }
  ```

- `POST /login` - Logowanie (zwraca JWT token jako string)
  ```json
  {
    "email": "user@example.com",
    "password": "Password123"
  }
  ```

### Notatki (wymagają autoryzacji JWT)

Wszystkie endpointy wymagają nagłówka `Authorization: Bearer <token>`.

- `GET /notes` - Pobierz wszystkie notatki użytkownika
- `GET /notes/{id}` - Pobierz notatkę po ID
- `POST /notes` - Utwórz nową notatkę
  ```json
  {
    "content": "Treść notatki"
  }
  ```
- `PUT /notes/{id}` - Zaktualizuj notatkę (zwraca 204 No Content)
  ```json
  {
    "content": "Zaktualizowana treść"
  }
  ```
- `DELETE /notes/{id}` - Usuń notatkę (zwraca 204 No Content)

## Testy

Testy jednostkowe API znajdują się w pliku HTML i są dostępne przez przeglądarkę:

**URL testów:** `https://localhost:7201/tests/index.html`

Port może się różnić - sprawdź w konsoli po uruchomieniu aplikacji, na jakim porcie działa serwer HTTPS.

### Wyniki testów

![Wyniki testów API](docs/tests.png)

Wszystkie testy przechodzą pomyślnie! ✅

## Technologie

- **ASP.NET Core 9.0** - Framework webowy
- **Entity Framework Core** - ORM
- **PostgreSQL** - Baza danych
- **ASP.NET Identity** - Zarządzanie użytkownikami
- **JWT Bearer Authentication** - Autoryzacja
