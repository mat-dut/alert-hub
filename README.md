# Alert Hub

Fullstackowa aplikacja webowa do zarządzania zgłoszeniami (ticketami), stworzona w technologiach **C#**, **Entity Framework Core**, **Blazor** oraz **PostgreSQL**. Projekt powstał w styczniu 2026 roku.


## O projekcie

Alert Hub to system umożliwiający rejestrowanie, śledzenie i rozwiązywanie zgłoszeń wewnątrz organizacji. Aplikacja obsługuje trzech typów użytkowników z różnymi poziomami uprawnień, posiada system powiadomień oraz panel statystyk oparty na danych z bazy.


## Funkcjonalności

### Rejestracja i logowanie
Aplikacja posiada pełny system uwierzytelniania — użytkownicy mogą zakładać konta oraz logować się do systemu. Każdemu użytkownikowi przypisywana jest rola, która określa jego uprawnienia w aplikacji.

### System ról i zarządzanie zgłoszeniami
W aplikacji wyróżniamy trzy role:

- **Admin** — ma pełną kontrolę nad systemem. Może tworzyć zgłoszenia, przypisywać je do dowolnych użytkowników, przypisywać je sobie oraz je rozwiązywać.
- **Operator** — może przypisywać tickety innym użytkownikom oraz samodzielnie je rozwiązywać.
- **Użytkownik** — może zgłaszać nowe tickety oraz sprawdzać ich aktualny stan.

### Powiadomienia
Każdy użytkownik otrzymuje powiadomienie w aplikacji w momencie, gdy ticket przypisany do jego konta zostanie dodany lub zmodyfikowany. Dzięki temu zawsze jest na bieżąco ze zmianami dotyczącymi jego zgłoszeń.

### Statystyki
Panel statystyk prezentuje dane zebrane z bazy w formie wykresów. Można tam sprawdzić ile ticketów znajduje się w poszczególnych stanach realizacji oraz ile zgłoszeń pochodzi z każdego departamentu.

### Baza danych
Aplikacja połączona jest z lokalną bazą danych **PostgreSQL**. Wszystkie informacje o użytkownikach i ticketach są tam przechowywane i zarządzane za pomocą **Entity Framework Core**.


## Technologie

Projekt został zbudowany w oparciu o następujący stack technologiczny:
- **Blazor** — warstwa frontendowa, interfejs użytkownika
- **C# / ASP.NET** — logika backendowa i obsługa API
- **Entity Framework Core** — ORM do komunikacji z bazą danych
- **PostgreSQL** — relacyjna baza danych


## Uruchomienie projektu

### Wymagania
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/)

### Kroki

1. Sklonuj repozytorium i wejdź do folderu projektu.
2. Skonfiguruj połączenie z bazą danych w pliku `appsettings.json`, podając host, nazwę bazy, użytkownika i hasło.
3. Zastosuj migracje: `dotnet ef database update`
4. Uruchom aplikację: `dotnet run`
5. Otwórz przeglądarkę pod adresem `https://localhost:5001`
