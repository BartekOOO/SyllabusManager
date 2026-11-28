# System Sylabusów — dokumentacja projektu

## 1. Technologie i architektura

- **Backend:** .NET / ASP.NET Core Web API — obsługa żądań, walidacja, logika biznesowa i komunikacja z bazą.
- **Frontend:** oddzielna aplikacja internetowa — technologia do wyboru przez zespół frontendowy.
- **Baza danych:** Microsoft SQL Server.
- **Komunikacja:** REST API przez HTTP, dane w formacie JSON. Frontend nie łączy się bezpośrednio z bazą danych.

```mermaid
flowchart LR
    A[Frontend] -->|HTTP / JSON| B[ASP.NET Core Web API]
    B --> C[(SQL Server)]
```

## 2. Model bazy danych — 6 tabel

| Tabela | Co przechowuje? |
|---|---|
| `Users` | Konta użytkowników systemu. |
| `Subjects` | Podstawowe dane przedmiotów. |
| `Syllabuses` | Sylabus przedmiotu, kierunek i rok akademicki oraz sekcje opisowe. |
| `LearningOutcomes` | Efekty uczenia się i metody ich weryfikacji. |
| `SyllabusClasses` | Formy zajęć, godziny i program zajęć dla różnych trybów studiów. |
| `SyllabusWorkloads` | Bilans godzin pracy studenta dla każdego trybu studiów. |

**Jak czytać tabele:** `PK` to *klucz główny* (unikalny identyfikator wiersza), a `FK` to *klucz obcy* (identyfikator wiersza z innej tabeli). `NVARCHAR` oznacza tekst, `INT`/`BIGINT` — liczbę całkowitą, `BIT` — wartość 0 lub 1, a `DATETIME2` — datę i godzinę.

### 2.1. `Users` — użytkownicy

| Kolumna | Typ SQL Server | Znaczenie |
|---|---|---|
| `Id` | `BIGINT` PK | Identyfikator konta. |
| `FirstName` | `NVARCHAR(100)` | Imię. |
| `LastName` | `NVARCHAR(100)` | Nazwisko. |
| `Email` | `NVARCHAR(255)` | Unikalny adres używany przy logowaniu. |
| `PasswordHash` | `NVARCHAR(500)` | Bezpieczny hash hasła, **nie hasło wprost**. |
| `Role` | `NVARCHAR(30)` | Rola w aplikacji: `Admin` lub `Teacher`. |

**Przykładowe konta demonstracyjne** (wykorzystano nazwiska członków zespołu; nie są to informacje o ich rzeczywistych rolach na uczelni):

| Id | FirstName | LastName | Email | Role |
|---|---|---|---|---|
| 1 | Bartłomiej | Władimiruk | bartek@example.com | Admin |
| 2 | Justyna | Krasnodębska | justyna@example.com | Teacher |

Kolumna `PasswordHash` została pominięta w przykładowym widoku. Adresy `example.com` są testowe.

### 2.2. `Subjects` — przedmioty

| Kolumna | Typ SQL Server | Znaczenie |
|---|---|---|
| `Id` | `BIGINT` PK | Identyfikator przedmiotu. |
| `Name` | `NVARCHAR(200)` | Nazwa polska. |
| `EnglishName` | `NVARCHAR(200)` | Nazwa angielska. |
| `Code` | `NVARCHAR(30)` | Unikalny, wewnętrzny kod przedmiotu. |

| Id | Name | EnglishName | Code |
|---|---|---|---|
| 1 | Projekt zespołowy | Team project | PROJ-ZESP |
| 2 | Seminarium dyplomowe II | Diploma seminar II | SEM-DYP-2 |
| 3 | Zaawansowane systemy grafiki komputerowej | Advanced Computer Graphics Systems | GRAF-ZAAW |

Kody `Code` są przykładowymi kodami **naszego systemu**, nie oficjalnymi kodami uczelni. Jeden przedmiot może mieć kilka sylabusów, np. w różnych latach akademickich.

### 2.3. `Syllabuses` — główne informacje o sylabusie

| Kolumna | Typ SQL Server | Znaczenie |
|---|---|---|
| `Id` | `BIGINT` PK | Identyfikator sylabusa. |
| `SubjectId` | `BIGINT` FK | Odwołanie do `Subjects.Id`. |
| `CreatedByUserId` | `BIGINT` FK | Autor wpisu: `Users.Id`. |
| `FieldOfStudy` | `NVARCHAR(150)` | Kierunek, np. Informatyka. |
| `DegreeLevel` | `NVARCHAR(30)` | Poziom: `FirstCycle` lub `SecondCycle`. |
| `StudyProfile` | `NVARCHAR(30)` | Profil: `Practical` lub `Academic`. |
| `AcademicYear` | `NVARCHAR(9)` | Rok obowiązywania, np. `2025/2026`. |
| `Semester` | `INT` | Semestr, np. 7. |
| `Ects` | `DECIMAL(4,1)` | Punkty ECTS, np. 4.0. |
| `IsElective` | `BIT` | `0` = obowiązkowy; `1` = fakultatywny. |
| `TeachingLanguage` | `NVARCHAR(50)` | Język zajęć. |
| `OrganizationalUnit` | `NVARCHAR(200)` | Jednostka realizująca zajęcia. |
| `CoordinatorName` | `NVARCHAR(200)` | Koordynator podany tekstowo; konto w systemie nie jest wymagane. |
| `TeachersDescription` | `NVARCHAR(MAX)` | Informacja o prowadzących (również opisowa). |
| `Goals` | `NVARCHAR(MAX)` | Założenia i cele przedmiotu. |
| `Prerequisites` | `NVARCHAR(MAX)` | Wymagania wstępne i dodatkowe. |
| `TeachingMethods` | `NVARCHAR(MAX)` | Metody dydaktyczne, np. praca w grupach. |
| `AssessmentRules` | `NVARCHAR(MAX)` | Warunki zaliczenia, sposób oceniania, poprawy. |
| `BasicLiterature` | `NVARCHAR(MAX)` | Literatura podstawowa — lista zapisana w tekście. |
| `AdditionalLiterature` | `NVARCHAR(MAX)` | Literatura dodatkowa — lista zapisana w tekście. |
| `Status` | `NVARCHAR(20)` | `Draft` (roboczy) lub `Published` (opublikowany). |
| `CreatedAt` | `DATETIME2` | Data i godzina utworzenia rekordu. |

**Przykład — podstawowe kolumny:**

| Id | SubjectId | CreatedByUserId | FieldOfStudy | DegreeLevel | StudyProfile | AcademicYear | Semester | Ects | IsElective | Status |
|---|---|---|---|---|---|---|---:|---:|---:|---|
| 1 | 1 | 1 | Informatyka | FirstCycle | Practical | 2025/2026 | 7 | 4.0 | 0 | Published |

**Pozostałe przykładowe wartości dla `Id = 1`:**

| Kolumna | Wartość |
|---|---|
| `TeachingLanguage` | polski |
| `OrganizationalUnit` | Instytut Informatyki |
| `CoordinatorName` | dr Piotr Świtalski |
| `TeachersDescription` | Nauczyciele akademiccy wyznaczeni przez dyrektora instytutu |
| `Goals` | Poznanie zasad pracy w zespole projektowym (skrót) |
| `Prerequisites` | Znajomość programowania, baz danych i inżynierii oprogramowania (skrót) |
| `TeachingMethods` | Zajęcia projektowo-programistyczne w zespołach |
| `AssessmentRules` | Ocena zrealizowanego projektu i jego obrony; kryteria punktowe (skrót) |
| `BasicLiterature` | Zintegrowane systemy informatyczne w praktyce; Cykl projektowania zabezpieczeń; Inżynieria systemów informacyjnych |
| `AdditionalLiterature` | Projektowanie i praktyczne implementacje sieci VPN |
| `CreatedAt` | 2025-10-01 10:00:00 (data demonstracyjna) |

Dane przedmiotu i koordynatora zaczerpnięto z udostępnionego sylabusa, a opisy skrócono. **Nie ma tabeli `StudyCohorts`**: kierunek i poziom studiów zapisujemy bezpośrednio w sylabusie. Tryb studiów (`FullTime`/`PartTime`) znajduje się w tabelach szczegółowych, ponieważ jeden sylabus może jednocześnie opisywać oba tryby.

### 2.4. `LearningOutcomes` — efekty uczenia się

| Kolumna | Typ SQL Server | Znaczenie |
|---|---|---|
| `Id` | `BIGINT` PK | Identyfikator efektu. |
| `SyllabusId` | `BIGINT` FK | Sylabus, którego dotyczy efekt. |
| `Symbol` | `NVARCHAR(20)` | Kod, np. `W_01`, `U_02`, `K_01`. |
| `Type` | `NVARCHAR(20)` | `Knowledge` (wiedza), `Skills` (umiejętności), `Social` (kompetencje społeczne). |
| `Description` | `NVARCHAR(MAX)` | Opis efektu uczenia się. |
| `FieldOutcomeCodes` | `NVARCHAR(200)` | Kody kierunkowe, np. `K_W05, K_W06`. |
| `VerificationMethod` | `NVARCHAR(MAX)` | Sposób sprawdzenia danego efektu. |

| Id | SyllabusId | Symbol | Type | Description (skrót) | FieldOutcomeCodes | VerificationMethod (skrót) |
|---|---|---|---|---|---|---|
| 1 | 1 | W_01 | Knowledge | Zna fazy rozwoju oprogramowania | K_W05, K_W06 | Kontrola podczas projektu |
| 2 | 1 | U_02 | Skills | Potrafi pracować zespołowo i planować zadania | K_U05 | Ocena pracy nad projektem |
| 3 | 1 | K_01 | Social | Krytycznie ocenia własną wiedzę | K_K01 | Kontrola podczas projektu |

Jeden sylabus może mieć wiele efektów. Ze względu na prostotę metoda weryfikacji jest tekstem przy każdym efekcie, a kilka kodów kierunkowych przechowujemy w jednej kolumnie.

### 2.5. `SyllabusClasses` — formy i treści zajęć

| Kolumna | Typ SQL Server | Znaczenie |
|---|---|---|
| `Id` | `BIGINT` PK | Identyfikator pozycji. |
| `SyllabusId` | `BIGINT` FK | Powiązany sylabus. |
| `StudyMode` | `NVARCHAR(20)` | `FullTime` = stacjonarne, `PartTime` = niestacjonarne. |
| `ClassType` | `NVARCHAR(30)` | `Lecture`, `Laboratory`, `Exercises`, `Seminar`, `Practice`. |
| `Hours` | `INT` | Liczba godzin zajęć. |
| `Topics` | `NVARCHAR(MAX)` | Pełny, numerowany opis treści programowych. |

| Id | SyllabusId | StudyMode | ClassType | Hours | Topics (skrót) |
|---|---|---|---|---:|---|
| 1 | 1 | FullTime | Laboratory | 45 | 1. Omówienie projektu; 2. Wymagania; 3. Realizacja; 4. Prezentacja |
| 2 | 1 | PartTime | Laboratory | 30 | 1. Omówienie projektu; 2. Wymagania; 3. Realizacja; 4. Prezentacja |

To dwie formy realizacji **tego samego sylabusa**. Inny przedmiot może mieć np. cztery rekordy: wykład i laboratorium osobno dla obu trybów. Każdy rekord zawiera listę tematów jako tekst — bez kolejnej tabeli.

### 2.6. `SyllabusWorkloads` — bilans ECTS

| Kolumna | Typ SQL Server | Znaczenie |
|---|---|---|
| `Id` | `BIGINT` PK | Identyfikator pozycji bilansu. |
| `SyllabusId` | `BIGINT` FK | Powiązany sylabus. |
| `StudyMode` | `NVARCHAR(20)` | Tryb studiów. |
| `Activity` | `NVARCHAR(300)` | Rodzaj pracy studenta. |
| `Hours` | `INT` | Czas przeznaczony na aktywność. |

| Id | SyllabusId | StudyMode | Activity | Hours |
|---|---|---|---|---:|
| 1 | 1 | FullTime | Udział w laboratoriach | 45 |
| 2 | 1 | FullTime | Samodzielne przygotowanie do ćwiczeń | 52 |
| 3 | 1 | FullTime | Konsultacje | 3 |
| 4 | 1 | PartTime | Udział w laboratoriach | 30 |
| 5 | 1 | PartTime | Samodzielne przygotowanie do ćwiczeń | 67 |
| 6 | 1 | PartTime | Konsultacje | 3 |

**Sumy:** stacjonarne `45 + 52 + 3 = 100 h`, niestacjonarne `30 + 67 + 3 = 100 h`. Sylabus ma **4 ECTS**. Aplikacja sama sumuje godziny dla wskazanego trybu — nie przechowujemy sumy w dodatkowej kolumnie.

## 3. Diagram relacji

```mermaid
erDiagram
    Users ||--o{ Syllabuses : creates
    Subjects ||--o{ Syllabuses : describes
    Syllabuses ||--o{ LearningOutcomes : defines
    Syllabuses ||--o{ SyllabusClasses : organizes
    Syllabuses ||--o{ SyllabusWorkloads : contains
```

**Jak to czytać?** `Subjects.Id = 1` to przedmiot „Projekt zespołowy”. `Syllabuses.SubjectId = 1` wskazuje na ten przedmiot. Następnie `LearningOutcomes.SyllabusId = 1`, `SyllabusClasses.SyllabusId = 1` i `SyllabusWorkloads.SyllabusId = 1` oznaczają dane tego samego sylabusa. Nie ma powiązania z rocznikiem.

## 4. Przykładowy podgląd sylabusa

> ### Projekt zespołowy — Team project
>
> **Kierunek:** Informatyka · **Poziom:** I stopień, profil praktyczny  
> **Rok akademicki:** 2025/2026 · **Semestr:** 7 · **ECTS:** 4  
> **Jednostka:** Instytut Informatyki  
> **Koordynator:** dr Piotr Świtalski  
> **Język:** polski · **Przedmiot:** obowiązkowy
>
> **Cel:** Praktyczne poznanie zasad pracy zespołowej, podziału ról i wspólnej realizacji projektu informatycznego.
>
> **Wymagania wstępne:** Znajomość podstaw programowania, baz danych i inżynierii oprogramowania.
>
> **Wybrane efekty uczenia się:**  
> `W_01` — zna fazy rozwoju oprogramowania (`K_W05`, `K_W06`).  
> `U_02` — potrafi pracować w zespole i opracować harmonogram (`K_U05`).  
> `K_01` — krytycznie ocenia posiadaną wiedzę (`K_K01`).
>
> **Zajęcia:** laboratorium 45 h stacjonarnie / 30 h niestacjonarnie.
>
> **Treści programowe:** ustalenie wymagań, organizacja zespołu, realizacja projektu i prezentacja wyników.
>
> **Zaliczenie:** wykonanie projektu, dokumentacja oraz prezentacja i obrona. Ocena oparta na kryteriach punktowych.
>
> **Literatura:** osobny wykaz podstawowy i dodatkowy.
>
> **Bilans pracy:** 100 godzin w każdym trybie, 4 ECTS.

To **skrócony przykład podglądu**, oparty na sylabusie „Projekt zespołowy” z przesłanego dokumentu Uniwersytetu w Siedlcach (strony 2–5). System będzie mógł zapisywać pełne opisy, a frontend wyświetlać je w jednej karcie przedmiotu.

## 5. Wymagania funkcjonalne

1. Logowanie i wylogowanie użytkowników.
2. Zarządzanie kontami użytkowników przez administratora.
3. Dodawanie, edycja, usuwanie i przeglądanie przedmiotów.
4. Tworzenie sylabusa dla wybranego przedmiotu; wpisanie kierunku, poziomu, profilu, semestru i roku akademickiego.
5. Edytowanie celów, wymagań, metod dydaktycznych, zasad zaliczenia i literatury.
6. Dodawanie, edytowanie i usuwanie efektów uczenia się wraz z kodami kierunkowymi i metodami weryfikacji.
7. Dodawanie i edycja form zajęć z godzinami i treściami programowymi dla każdego trybu studiów.
8. Wprowadzanie bilansu pracy studenta oddzielnie dla studiów stacjonarnych i niestacjonarnych.
9. Automatyczne sumowanie godzin bilansu w poszczególnych trybach.
10. Zapisywanie sylabusa jako roboczego (`Draft`) i publikowanie (`Published`).
11. Wyświetlanie pełnego sylabusa w czytelnym podglądzie.
12. Wyszukiwanie i filtrowanie sylabusów według nazwy przedmiotu, kierunku, semestru i roku akademickiego.
13. Usuwanie sylabusów przez uprawnionego użytkownika wraz z prawidłową obsługą powiązanych danych.

**Poza zakresem pierwszej wersji:** generowanie plików PDF, import istniejących sylabusów, wieloetapowe zatwierdzanie, historia wersji i zarządzanie rocznikami.

## 6. Wymagania niefunkcjonalne

| Obszar | Wymaganie |
|---|---|
| Rozdzielenie aplikacji | Frontend i backend to osobne projekty, komunikujące się wyłącznie przez HTTP/JSON. |
| Technologie | Backend .NET / ASP.NET Core Web API, baza Microsoft SQL Server. |
| Bezpieczeństwo | Hasła przechowywane jako bezpieczne hashe; operacje edycji wymagają odpowiednich uprawnień. |
| Walidacja | Backend odrzuca brakujące wymagane pola, ujemne godziny, niepoprawne ECTS i nieistniejące identyfikatory. |
| Integralność | Klucze obce zapewniają prawidłowe powiązania rekordów. |
| Interfejs | Prosty i czytelny interfejs z komunikatami walidacji w języku polskim. |
| API | Ustandaryzowane endpointy REST, JSON, kody HTTP i dokumentacja OpenAPI/Swagger. |
| Jakość kodu | Oddzielone kontrolery API, serwisy biznesowe i dostęp do bazy. |
| Testowanie | Testy jednostkowe serwisów oraz podstawowe testy API i interfejsu użytkownika. |
| Praca zespołowa | Repozytorium Git, odrębne gałęzie i instrukcja uruchamiania projektu. |

## 7. Podział pracy w zespole

| Osoba | Zakres pracy |
|---|---|
| **Bartłomiej Władimiruk** | Założenia systemu, model bazy danych, wymagania i kontrakty serwisów/API. |
| **Justyna Krasnodębska** | Implementacja backendu: serwisy, dostęp do danych, walidacja i endpointy API. |
| **Przemek Szczęsny** | Frontend: lista i wyszukiwanie sylabusów, nawigacja, podgląd. |
| **Mateusz Romańczuk** | Frontend: formularze tworzenia i edycji sylabusów. |
| **Karol Piotrowski** | Scenariusze testowe, testy jednostkowe, testy manualne. |
| **Mateusz Kalisiak** | Testy API/integracyjne, testy manualne, raportowanie błędów. |

Przydział konkretnych ekranów i rodzajów testów jest propozycją do uzgodnienia.

## 8. Uproszczenia modelu i reguły

- **Tylko 6 tabel** — bez `StudyCohorts`, osobnych tabel literatury, tematów zajęć czy słowników efektów.
- Kierunek, poziom i profil studiów są polami `Syllabuses`. Nie prowadzimy osobnego katalogu kierunków i roczników.
- Jeden sylabus może obejmować **oba tryby studiów**; rozróżnia je `StudyMode` w `SyllabusClasses` i `SyllabusWorkloads`.
- Literatura i treści zajęć są zapisywane jako rozbudowane pola tekstowe; nie wyszukujemy pojedynczych pozycji literatury czy tematów.
- W obrębie jednego sylabusa `LearningOutcomes.Symbol` powinien być unikalny.
- W obrębie sylabusa powinna występować maksymalnie jedna pozycja `SyllabusClasses` dla tej samej pary `StudyMode` + `ClassType`.
- Przy publikacji warto sprawdzić wymagane sekcje, efekty, formy zajęć i bilans. Formularz roboczy może być niekompletny.
- Backend sprawdza prawa użytkownika i poprawność wartości, niezależnie od walidacji formularza na frontendzie.
- Model dopuszcza sylabusy o tym samym przedmiocie w różnych latach akademickich lub na różnych kierunkach. Dla identycznej kombinacji `SubjectId`, `FieldOfStudy`, `DegreeLevel`, `StudyProfile`, `AcademicYear` i `Semester` warto zablokować duplikaty.

**Materiał referencyjny:** „Sylabusy — Informatyka, studia I stopnia, 2025/2026, semestr 7”, Uniwersytet w Siedlcach (zwłaszcza „Projekt zespołowy”, s. 2–5). Projekt bazy jest uproszczonym modelem informatycznym tego rodzaju dokumentów, a nie odwzorowaniem pełnego systemu uczelnianego.
