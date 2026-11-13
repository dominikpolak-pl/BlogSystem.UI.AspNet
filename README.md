# BlogSystem.UI.AspNet

Aplikacja internetowa umożliwiająca tworzenie i przeglądanie wpisów blogowych. Projekt został przygotowany w technologii ASP.NET Core oraz Entity Framework Core i wykorzystuje system uwierzytelniania ASP.NET Core Identity.

## Technologie

- .NET 10
- ASP.NET Core (MVC & Razor Pages)
- Entity Framework Core
- ASP.NET Core Identity
- SQL Server LocalDB
- C#

## Funkcjonalności

- rejestracja i logowanie użytkowników,
- obsługa ról użytkowników,
- zarządzanie autorami,
- tworzenie i przeglądanie postów,
- powiązanie użytkownika z autorem,
- seedowanie ról i konta administratora,
- obsługa bazy danych SQL Server LocalDB,
- osobna aplikacja konsolowa do wypełniania bazy przykładowymi danymi.

## Struktura rozwiązania

Rozwiązanie składa się z następujących projektów:

### `BlogSystem.UI.AspNet`
Główna aplikacja internetowa. Zawiera:
- konfigurację aplikacji ASP.NET Core,
- kontrolery MVC i strony Razor,
- konfigurację ASP.NET Core Identity (logowanie i autoryzacja),
- seedowanie ról i konta administratora.

### `BlogSystem.Model`
Biblioteka zawierająca modele domenowe:
- `ApplicationUser` – rozszerzony użytkownik Identity,
- `Author` – autor wpisów,
- `Post` – wpis blogowy.

### `BlogSystem.Database`
Biblioteka odpowiedzialna za dostęp do danych. Zawiera:
- kontekst Entity Framework Core `Db`,
- konfigurację relacji pomiędzy użytkownikami i autorami,
- encje `Authors` i `Posts`,
- konfigurację SQL Server LocalDB,
- klasy inicjalizujące dane i role.

### `BlogSystem.UI.ConsoleApp`
Aplikacja konsolowa służąca do przygotowania przykładowych danych (autorów, użytkownika oraz wpisów blogowych).

> [!WARNING]
> Uruchomienie aplikacji konsolowej usuwa istniejące wpisy i autorów przed ponownym dodaniem danych przykładowych.

## Wymagania

Przed uruchomieniem projektu należy zainstalować:
- Visual Studio 2026 lub nowsze (z komponentem *ASP.NET i tworzenie aplikacji internetowych*),
- .NET SDK 10,
- SQL Server LocalDB.

## Uruchomienie projektu

1. Sklonuj repozytorium i przejdź do katalogu projektu:
   ```bash
   git clone https://github.com/dominikpolak-pl/BlogSystem.UI.AspNet.git
   cd BlogSystem.UI.AspNet
   ```

2. Otwórz plik rozwiązania `BlogSystem.UI.AspNet.slnx` w Visual Studio i ustaw `BlogSystem.UI.AspNet` jako projekt startowy.

3. Upewnij się, że baza danych jest zainicjowana (zobacz sekcję *Konfiguracja bazy danych* oraz *Entity Framework Core*).

4. Uruchom aplikację z poziomu Visual Studio lub w terminalu:
   ```bash
   dotnet run --project .\BlogSystem.UI.AspNet\BlogSystem.UI.AspNet.csproj
   ```

5. Otwórz w przeglądarce adres wyświetlony w terminalu (np. `https://localhost:5001`).

## Konfiguracja bazy danych

Aplikacja korzysta z SQL Server LocalDB. Domyślne połączenia znajdują się w pliku `BlogSystem.UI.AspNet/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=aspnet-BlogSystem.UI.AspNet;Trusted_Connection=True;MultipleActiveResultSets=true",
    "DbConnection": "Server=(localdb)\\mssqllocaldb;Database=BlogSystem.UI.AspNet;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

Kontekst `Db` korzysta z pliku bazy danych `Database.mdf`, który powinien znajdować się w projekcie `BlogSystem.Database` albo w katalogu wynikowym aplikacji. Jeżeli plik `Database.mdf` nie zostanie znaleziony, aplikacja zgłosi wyjątek `FileNotFoundException`.

## Dane przykładowe

Dane przykładowe można wygenerować, uruchamiając aplikację konsolową:

```bash
dotnet run --project .\BlogSystem.UI.ConsoleApp\BlogSystem.UI.ConsoleApp.csproj
```

Działanie aplikacji konsolowej:
1. Usuwa istniejących autorów i posty.
2. Wyszukuje konto administratora.
3. Tworzy użytkownika `anna@wp.pl` (jeżeli nie istnieje) i przypisuje mu rolę `Author`.
4. Dodaje przykładowych autorów oraz wpisy blogowe.

> [!IMPORTANT]
> Przed uruchomieniem aplikacji konsolowej uruchom przynajmniej raz główną aplikację webową, aby zainicjować role oraz konto administratora w bazie danych.

## Role użytkowników

W aplikacji wykorzystywany jest system ASP.NET Core Identity oraz role inicjalizowane podczas uruchamiania aplikacji internetowej. Służą one do ograniczania dostępu do:
- zarządzania użytkownikami i autorami,
- tworzenia i edycji postów,
- funkcji administracyjnych.

## Entity Framework Core

Przydatne polecenia do zarządzania migracjami z poziomu głównego katalogu rozwiązania:

* Instalacja narzędzia `dotnet-ef` (jeśli nie jest zainstalowane):
  ```bash
  dotnet tool install --global dotnet-ef
  ```

* Dodanie nowej migracji:
  ```bash
  dotnet ef migrations add InitialCreate --project .\BlogSystem.Database\BlogSystem.Database.csproj --startup-project .\BlogSystem.UI.AspNet\BlogSystem.UI.AspNet.csproj
  ```

* Aktualizacja bazy danych:
  ```bash
  dotnet ef database update --project .\BlogSystem.Database\BlogSystem.Database.csproj --startup-project .\BlogSystem.UI.AspNet\BlogSystem.UI.AspNet.csproj
  ```

## Budowanie rozwiązania

Budowanie całego rozwiązania:
```bash
dotnet build .\BlogSystem.UI.AspNet.slnx
```

Uruchomienie w środowisku deweloperskim:
```bash
dotnet run --project .\BlogSystem.UI.AspNet\BlogSystem.UI.AspNet.csproj --environment Development
```

## Uwagi dotyczące bezpieczeństwa

- Nie należy przechowywać haseł i danych dostępowych bezpośrednio w repozytorium.
- Hasła oraz dane wrażliwe powinny być przechowywane za pomocą *User Secrets* lub zmiennych środowiskowych.
- Przed wdrożeniem produkcyjnym należy zmienić domyślne dane dostępowe.
- Aplikacji konsolowej nie należy uruchamiać na produkcyjnej bazie danych, ponieważ usuwa istniejące posty i autorów.

## Licencja

Projekt edukacyjny przygotowany w ramach zajęć laboratoryjnych.
