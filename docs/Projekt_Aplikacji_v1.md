# Projekt i implementacja systemu zarządzania sylabusami akademickimi z wykorzystaniem architektury MVC

## Wstępna dokumentacja projektowa

**Członkowie zespołu projektowego:**

| Członek zespołu | Zakres odpowiedzialności |
|---|---|
| B. Władimiruk | Lider zespołu, Backend |
| J. Krasnodębska | Backend |
| M. Romańczuk | Frontend |
| P. Szczęsny | Frontend |
| K. Piotrowski | Testowanie aplikacji |
| M. Kalisiak | Projektowanie aplikacji i dokumentacja |

**Przedmiot:** Projekt zespołowy  
**Semestr:** VII  
**Rok akademicki:** 2026/2027

## Spis treści

- [Cel i opis projektu](#cel-i-opis-projektu)
- [Wymagania funkcjonalne](#wymagania-funkcjonalne)
- [Wymagania niefunkcjonalne](#wymagania-niefunkcjonalne)
- [Technologie i narzędzia programistyczne](#technologie-i-narzędzia-programistyczne)
- [Przepływ działania aplikacji](#przepływ-działania-aplikacji)
- [Wstępny projekt bazy danych](#wstępny-projekt-bazy-danych)
  - [Users](#users)
  - [Roles](#roles)
  - [OrganizationalUnits](#organizationalunits)
  - [FieldsOfStudy](#fieldsofstudy)
  - [Subjects](#subjects)
  - [Syllabuses](#syllabuses)
  - [LearningOutcomes](#learningoutcomes)
  - [SyllabusClasses](#syllabusclasses)
  - [SyllabusWorkloads](#syllabusworkloads)
  - [TeachingLanguages](#teachinglanguages)
    - [Przykładowa zawartość tabeli](#przykładowa-zawartość-tabeli)
  - [ClassTypes](#classtypes)
  - [SyllabusInstructors](#syllabusinstructors)
- [Typy wyliczeniowe](#typy-wyliczeniowe)
  - [DegreeLevel](#degreelevel)
  - [StudyProfile](#studyprofile)
  - [StudyMode](#studymode)
  - [SyllabusStatus](#syllabusstatus)
  - [LearningOutcomeCategory](#learningoutcomecategory)
- [Relacje pomiędzy tabelami](#relacje-pomiędzy-tabelami)
- [Przypadki użycia](#przypadki-użycia)
  - [UC-01 – Logowanie do systemu](#uc-01--logowanie-do-systemu)
  - [UC-02 – Wylogowanie z systemu](#uc-02--wylogowanie-z-systemu)
  - [UC-03 – Zarządzanie własnym kontem](#uc-03--zarządzanie-własnym-kontem)
  - [UC-04 – Personalizowanie interfejsu użytkownika](#uc-04--personalizowanie-interfejsu-użytkownika)
  - [UC-05 – Przeglądanie sylabusów](#uc-05--przeglądanie-sylabusów)
  - [UC-06 – Eksportowanie sylabusa do formatu PDF](#uc-06--eksportowanie-sylabusa-do-formatu-pdf)
  - [UC-07 – Tworzenie sylabusa](#uc-07--tworzenie-sylabusa)
  - [UC-08 – Edytowanie sylabusa](#uc-08--edytowanie-sylabusa)
  - [UC-09 – Zarządzanie przypisaniem nauczycieli akademickich](#uc-09--zarządzanie-przypisaniem-nauczycieli-akademickich)
  - [UC-10 – Publikowanie sylabusa](#uc-10--publikowanie-sylabusa)
  - [UC-11 – Usuwanie sylabusa](#uc-11--usuwanie-sylabusa)
  - [UC-12 – Kopiowanie sylabusa](#uc-12--kopiowanie-sylabusa)
  - [UC-13 – Archiwizowanie sylabusa](#uc-13--archiwizowanie-sylabusa)
  - [UC-14 – Zarządzanie kontami użytkowników](#uc-14--zarządzanie-kontami-użytkowników)
  - [UC-15 – Zarządzanie przedmiotami akademickimi](#uc-15--zarządzanie-przedmiotami-akademickimi)
  - [UC-16 – Zarządzanie danymi słownikowymi](#uc-16--zarządzanie-danymi-słownikowymi)

## Cel i opis projektu

Celem projektu jest zaprojektowanie oraz implementacja aplikacji internetowej wspomagającej proces zarządzania sylabusami akademickimi, przeznaczonej dla studentów, nauczycieli akademickich oraz administratorów systemu.

Projektowany system ma umożliwiać centralizację informacji dotyczących przedmiotów realizowanych w ramach programów studiów, usprawniając proces tworzenia, aktualizowania, przechowywania oraz udostępniania sylabusów.

Istotnym założeniem projektu jest ograniczenie rozproszenia dokumentacji dydaktycznej, ujednolicenie sposobu jej prezentacji oraz usprawnienie przepływu informacji pomiędzy nauczycielami akademickimi a studentami. Aplikacja ma stanowić narzędzie wspomagające nauczycieli akademickich w przygotowywaniu i zarządzaniu dokumentacją dydaktyczną, zapewniając jednocześnie studentom przejrzysty dostęp do aktualnych informacji dotyczących realizowanych przedmiotów, w szczególności ich zakresu tematycznego, efektów uczenia się, wymagań wstępnych oraz warunków zaliczenia.

Aplikacja zostanie zaimplementowana w języku C# z wykorzystaniem architektury MVC (Model–View–Controller). Zastosowanie tego wzorca architektonicznego ma umożliwić rozdzielenie odpowiedzialności poszczególnych komponentów systemu, ułatwiając jego implementację, utrzymanie, testowanie oraz dalszą rozbudowę.

## Wymagania funkcjonalne

System powinien umożliwiać:

- Logowanie i wylogowywanie użytkowników.
- Zarządzanie własnym kontem użytkownika, obejmujące przeglądanie i aktualizowanie danych profilowych oraz zmianę hasła.
- Tworzenie, przeglądanie i edytowanie kont użytkowników przez administratora, w tym przypisywanie oraz modyfikowanie ich ról.
- Dostęp do funkcjonalności i zasobów systemu zgodnie z przypisanymi rolami oraz posiadanymi uprawnieniami.
- Dodawanie, edytowanie, usuwanie oraz przeglądanie przedmiotów akademickich.
- Przeglądanie listy opublikowanych sylabusów.
- Wyświetlanie szczegółowych informacji zawartych w sylabusach.
- Wyszukiwanie sylabusów według nazwy lub kodu przedmiotu.
- Filtrowanie sylabusów według kierunku, poziomu, profilu i formy studiów, semestru oraz roku akademickiego.
- Sortowanie sylabusów według wybranych kryteriów.
- Przeglądanie archiwalnych sylabusów.
- Tworzenie sylabusów na podstawie ujednoliconej struktury dokumentu.
- Edytowanie sylabusów przez przypisanych do nich nauczycieli akademickich, koordynatorów przedmiotów oraz administratorów systemu.
- Dodawanie, edytowanie i usuwanie efektów uczenia się wraz z przypisanymi kodami kierunkowymi oraz metodami ich weryfikacji.
- Definiowanie rodzajów zajęć dydaktycznych wraz z liczbą godzin oraz treściami programowymi, z uwzględnieniem formy studiów.
- Zarządzanie danymi słownikowymi, obejmujące dodawanie, edytowanie, usuwanie oraz przeglądanie kierunków studiów, jednostek organizacyjnych, języków prowadzenia zajęć oraz rodzajów zajęć dydaktycznych.
- Przypisywanie nauczycieli akademickich do poszczególnych sylabusów oraz określanie koordynatorów przedmiotów.
- Wprowadzanie bilansu nakładu pracy studenta z uwzględnieniem formy studiów.
- Automatyczne obliczanie sumarycznej liczby godzin wynikającej z bilansu nakładu pracy studenta.
- Określanie liczby punktów ECTS przypisanych do przedmiotu.
- Zapisywanie sylabusów w postaci wersji roboczych oraz kontynuowanie pracy nad wcześniej zapisanymi wersjami.
- Usuwanie nieopublikowanych sylabusów przez uprawnionych użytkowników z zachowaniem integralności powiązanych danych.
- Wyświetlanie podglądu sylabusa przed jego opublikowaniem.
- Weryfikowanie kompletności danych przed opublikowaniem sylabusa.
- Publikowanie sylabusów i udostępnianie ich studentom.
- Kopiowanie istniejących sylabusów na potrzeby kolejnych lat akademickich.
- Archiwizowanie nieaktualnych sylabusów.
- Eksportowanie sylabusów do formatu PDF.
- Rejestrowanie daty utworzenia oraz ostatniej modyfikacji sylabusa.
- Identyfikowanie autorów sylabusów oraz osób dokonujących ich ostatniej modyfikacji.
- Zapobieganie tworzeniu zduplikowanych sylabusów dla tego samego przedmiotu i kontekstu programu studiów.
- Personalizowanie interfejsu użytkownika w zakresie wyboru języka oraz rozmiaru czcionki.

## Wymagania niefunkcjonalne

System powinien zapewniać:

- Intuicyjny, przejrzysty i spójny wizualnie interfejs użytkownika, zapewniający czytelną i logiczną nawigację pomiędzy poszczególnymi modułami aplikacji.
- Responsywność interfejsu użytkownika, zapewniającą prawidłowe wyświetlanie i funkcjonowanie na ekranach o różnych rozmiarach.
- Czytelność i prawidłowe funkcjonowanie interfejsu niezależnie od wybranego rozmiaru czcionki.
- Odpowiedni kontrast kolorystyczny pomiędzy tekstem a pozostałymi elementami interfejsu.
- Możliwość obsługi podstawowych funkcjonalności aplikacji za pomocą klawiatury.
- Spójność językową interfejsu oraz wyświetlanych komunikatów w ramach wybranego języka aplikacji.
- Kompatybilność z aktualnymi wersjami popularnych przeglądarek internetowych.
- Ochronę danych przed nieautoryzowanym dostępem, modyfikacją oraz usunięciem.
- Szyfrowanie komunikacji pomiędzy przeglądarką internetową a serwerem aplikacji z wykorzystaniem protokołu HTTPS.
- Bezpieczne przechowywanie haseł użytkowników z wykorzystaniem odpowiednich mechanizmów kryptograficznych.
- Walidację danych wejściowych po stronie serwera.
- Spójność, poprawność oraz integralność przechowywanych danych.
- Ochronę przed przypadkową utratą danych podczas wykonywania operacji.
- Prawidłową obsługę błędów oraz sytuacji wyjątkowych.
- Wyświetlanie czytelnych i zrozumiałych komunikatów informacyjnych, walidacyjnych oraz komunikatów o błędach.
- Przejrzystą, uporządkowaną i modularną strukturę kodu źródłowego z zachowaniem separacji odpowiedzialności pomiędzy poszczególnymi komponentami aplikacji.
- Możliwość dalszej rozbudowy i modyfikacji systemu bez konieczności przebudowy całej aplikacji.

## Technologie i narzędzia programistyczne

- **Architektura systemu:** architektura monolityczna wykorzystująca wzorzec MVC (Model–View–Controller).
- **Backend:** platforma .NET oraz framework ASP.NET Core MVC, z wykorzystaniem języka programowania C#.
- **Frontend:** widoki Razor (.cshtml), HTML5, CSS3 oraz JavaScript, z wykorzystaniem frameworka Bootstrap.
- **Baza danych:** Microsoft SQL Server.
- **Warstwa dostępu do danych:** Entity Framework Core.
- **Komunikacja:** protokół HTTP/HTTPS, z obsługą żądań użytkowników przez kontrolery oraz generowaniem widoków po stronie serwera.
- **Uwierzytelnianie i autoryzacja:** ASP.NET Core Identity.
- **System kontroli wersji:** Git.
- **Platforma repozytorium kodu źródłowego:** GitHub.
- **Środowisko programistyczne:** Microsoft Visual Studio.

## Przepływ działania aplikacji

**Schemat przepływu aplikacji** – zostanie uzupełniony na kolejnym etapie prac projektowych.

Aplikacja została zaprojektowana z wykorzystaniem wzorca architektonicznego MVC (Model–View–Controller) oraz frameworka ASP.NET Core MVC. Komunikacja pomiędzy przeglądarką internetową a serwerem aplikacji odbywa się za pośrednictwem protokołu HTTP/HTTPS. Żądania użytkowników są kierowane do odpowiednich kontrolerów, które koordynują wykonywanie operacji oraz przetwarzanie danych zgodnie z przyjętą logiką biznesową. Dane są pobierane z bazy Microsoft SQL Server lub w niej modyfikowane za pośrednictwem Entity Framework Core, w zależności od rodzaju wykonywanej operacji. Kontrolery przekazują przetworzone dane do odpowiednich widoków Razor, na podstawie których po stronie serwera generowany jest kod HTML zwracany do przeglądarki użytkownika. Dostęp do bazy danych oraz realizacja logiki biznesowej odbywają się wyłącznie po stronie serwera.

## Wstępny projekt bazy danych

**Schemat bazy danych** – zostanie uzupełniony na kolejnym etapie prac projektowych.

### Users

Tabela przechowuje dane użytkowników systemu, informacje niezbędne do ich uwierzytelniania oraz identyfikatory przypisanych im ról.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator użytkownika. |
| FirstName | NVARCHAR(100) | NOT NULL | Imię użytkownika. |
| LastName | NVARCHAR(100) | NOT NULL | Nazwisko użytkownika. |
| Email | NVARCHAR(255) | NOT NULL, UNIQUE | Adres e-mail wykorzystywany podczas logowania. |
| PasswordHash | NVARCHAR(500) | NOT NULL | Skrót kryptograficzny hasła użytkownika (hash). |
| RoleId | INT | FK, NOT NULL | Identyfikator roli przypisanej użytkownikowi, odnoszący się do pola Id w tabeli Roles. |

### Roles

Tabela przechowuje informacje dotyczące ról użytkowników dostępnych w systemie, na podstawie których określany jest zakres ich uprawnień.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator roli. |
| Name | NVARCHAR(50) | NOT NULL, UNIQUE | Unikalna nazwa roli użytkownika. |

**Przewidywane role:** Student (student), Teacher (nauczyciel akademicki), Administrator (administrator).

### OrganizationalUnits

Tabela przechowuje informacje dotyczące jednostek organizacyjnych uczelni odpowiedzialnych za realizację przedmiotów akademickich.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator jednostki organizacyjnej. |
| Name | NVARCHAR(200) | NOT NULL, UNIQUE | Unikalna nazwa jednostki organizacyjnej uczelni. |

### FieldsOfStudy

Tabela przechowuje informacje dotyczące kierunków studiów dostępnych w systemie wraz z ich nazwami w języku polskim i angielskim.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator kierunku studiów. |
| NamePl | NVARCHAR(150) | NOT NULL, UNIQUE | Unikalna nazwa kierunku studiów w języku polskim. |
| NameEn | NVARCHAR(150) | NOT NULL | Nazwa kierunku studiów w języku angielskim. |

### Subjects

Tabela przechowuje podstawowe informacje dotyczące przedmiotów akademickich, ich unikalne kody oraz nazwy w języku polskim i angielskim.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator przedmiotu. |
| Code | NVARCHAR(30) | NOT NULL, UNIQUE | Unikalny kod przedmiotu akademickiego. |
| NamePl | NVARCHAR(200) | NOT NULL | Nazwa przedmiotu w języku polskim. |
| NameEn | NVARCHAR(200) | NOT NULL | Nazwa przedmiotu w języku angielskim. |

### Syllabuses

Tabela przechowuje informacje dotyczące sylabusów przedmiotów akademickich, ich kontekstu dydaktycznego, treści merytorycznych, koordynatorów przedmiotów, statusu oraz informacji dotyczących utworzenia i ostatniej modyfikacji.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator sylabusa. |
| SubjectId | INT | FK, NOT NULL | Identyfikator przedmiotu akademickiego, odnoszący się do pola Id w tabeli Subjects. |
| FieldOfStudyId | INT | FK, NOT NULL | Identyfikator kierunku studiów, odnoszący się do pola Id w tabeli FieldsOfStudy. |
| OrganizationalUnitId | INT | FK, NOT NULL | Identyfikator jednostki organizacyjnej odpowiedzialnej za realizację przedmiotu, odnoszący się do pola Id w tabeli OrganizationalUnits. |
| TeachingLanguageId | INT | FK, NOT NULL | Identyfikator języka wykładowego, odnoszący się do pola Id w tabeli TeachingLanguages. |
| DegreeLevel | INT | NOT NULL, CHECK (DegreeLevel IN (0, 1, 2)) | Poziom studiów określony przez enum DegreeLevel. |
| StudyProfile | INT | NOT NULL, CHECK (StudyProfile IN (0, 1)) | Profil studiów określony przez enum StudyProfile. |
| AcademicYear | NVARCHAR(9) | NOT NULL | Rok akademicki, którego dotyczy sylabus, np. 2026/2027. |
| Semester | INT | NOT NULL, CHECK (Semester \> 0) | Numer semestru, w którym realizowany jest przedmiot. |
| EctsCredits | DECIMAL(4,1) | NOT NULL, CHECK (EctsCredits \>= 0) | Liczba punktów ECTS przypisanych do przedmiotu. |
| IsElective | BIT | NOT NULL | Określa, czy przedmiot jest fakultatywny. Wartość 1 oznacza przedmiot fakultatywny, natomiast wartość 0 oznacza przedmiot obowiązkowy. |
| CoordinatorUserId | INT | FK, NULL | Identyfikator koordynatora przedmiotu, odnoszący się do pola Id w tabeli Users. |
| InstructorsDescription | NVARCHAR(MAX) | NULL | Dodatkowe informacje opisowe dotyczące osób prowadzących zajęcia dydaktyczne. |
| Objectives | NVARCHAR(MAX) | NULL | Założenia i cele przedmiotu. |
| Prerequisites | NVARCHAR(MAX) | NULL | Wymagania wstępne dotyczące wiedzy, umiejętności i kompetencji niezbędnych do realizacji przedmiotu. |
| TeachingMethods | NVARCHAR(MAX) | NULL | Opis metod dydaktycznych stosowanych podczas realizacji przedmiotu. |
| AssessmentRules | NVARCHAR(MAX) | NULL | Warunki zaliczenia przedmiotu, kryteria oceniania oraz zasady zaliczeń poprawkowych. |
| BasicLiterature | NVARCHAR(MAX) | NULL | Wykaz literatury podstawowej. |
| AdditionalLiterature | NVARCHAR(MAX) | NULL | Wykaz literatury uzupełniającej. |
| Remarks | NVARCHAR(MAX) | NULL | Dodatkowe uwagi i informacje dotyczące realizacji przedmiotu. |
| Status | INT | NOT NULL, DEFAULT 0, CHECK (Status IN (0, 1, 2)) | Status sylabusa określony przez enum SyllabusStatus. |
| CreatedByUserId | INT | FK, NOT NULL | Identyfikator użytkownika, który utworzył sylabus, odnoszący się do pola Id w tabeli Users. |
| UpdatedByUserId | INT | FK, NULL | Identyfikator użytkownika, który dokonał ostatniej modyfikacji sylabusa, odnoszący się do pola Id w tabeli Users. |
| CreatedAt | DATETIME2 | NOT NULL | Data i czas utworzenia sylabusa. |
| UpdatedAt | DATETIME2 | NULL | Data i czas ostatniej modyfikacji sylabusa. |

UNIQUE (SubjectId, FieldOfStudyId, DegreeLevel, StudyProfile, AcademicYear, Semester)

Ograniczenie zapobiega tworzeniu zduplikowanych sylabusów dla tego samego przedmiotu w ramach identycznego kontekstu dydaktycznego.

### LearningOutcomes

Tabela przechowuje informacje dotyczące przedmiotowych efektów uczenia się, ich kategorii, powiązań z kierunkowymi efektami uczenia się oraz metod ich weryfikacji.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator efektu uczenia się. |
| SyllabusId | INT | FK, NOT NULL | Identyfikator sylabusa, odnoszący się do pola Id w tabeli Syllabuses. |
| Symbol | NVARCHAR(20) | NOT NULL | Symbol przedmiotowego efektu uczenia się. |
| Category | INT | NOT NULL, CHECK (Category IN (0, 1, 2)) | Kategoria efektu uczenia się określona przez enum LearningOutcomeCategory. |
| Description | NVARCHAR(MAX) | NOT NULL | Treść przedmiotowego efektu uczenia się. |
| ProgramOutcomeCodes | NVARCHAR(200) | NOT NULL | Kody kierunkowych efektów uczenia się powiązanych z przedmiotowym efektem uczenia się. |
| VerificationMethod | NVARCHAR(MAX) | NULL | Opis metod weryfikacji osiągnięcia efektu uczenia się. |

UNIQUE (SyllabusId, Symbol)

Złożone ograniczenie unikalności zapewnia unikalność symboli przedmiotowych efektów uczenia się w obrębie danego sylabusa.

### SyllabusClasses

Tabela przechowuje informacje dotyczące zajęć dydaktycznych realizowanych w ramach poszczególnych sylabusów, obejmujące rodzaje zajęć, ich wymiar godzinowy oraz treści programowe, z uwzględnieniem formy studiów. Przechowywana liczba godzin zajęć dydaktycznych stanowi część całkowitego nakładu pracy studenta.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator pozycji zajęć dydaktycznych przypisanej do sylabusa. |
| SyllabusId | INT | FK, NOT NULL | Identyfikator sylabusa, odnoszący się do pola Id w tabeli Syllabuses. |
| ClassTypeId | INT | FK, NOT NULL | Identyfikator rodzaju zajęć dydaktycznych, odnoszący się do pola Id w tabeli ClassTypes. |
| StudyMode | INT | NOT NULL, CHECK (StudyMode IN (0, 1)) | Forma studiów określona przez enum StudyMode. |
| Hours | INT | NOT NULL, CHECK (Hours \> 0) | Liczba godzin dydaktycznych przewidzianych na realizację danego rodzaju zajęć. |
| Topics | NVARCHAR(MAX) | NULL | Treści programowe realizowane w ramach danego rodzaju zajęć dydaktycznych. |

UNIQUE (SyllabusId, ClassTypeId, StudyMode)

Ograniczenie unikalności zapobiega wielokrotnemu przypisywaniu tego samego rodzaju zajęć dydaktycznych do jednego sylabusa w ramach tej samej formy studiów.

### SyllabusWorkloads

Tabela przechowuje informacje dotyczące aktywności składających się na nakład pracy studenta, innych niż zajęcia dydaktyczne zdefiniowane w tabeli SyllabusClasses, wraz z przypisanym im wymiarem godzinowym, z uwzględnieniem formy studiów.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator pozycji bilansu nakładu pracy studenta. |
| SyllabusId | INT | FK, NOT NULL | Identyfikator sylabusa, odnoszący się do pola Id w tabeli Syllabuses. |
| StudyMode | INT | NOT NULL, CHECK (StudyMode IN (0, 1)) | Forma studiów określona przez enum StudyMode. |
| Activity | NVARCHAR(300) | NOT NULL | Nazwa aktywności składającej się na nakład pracy studenta, innej niż zajęcia dydaktyczne zdefiniowane w tabeli SyllabusClasses. |
| Hours | INT | NOT NULL, CHECK (Hours \> 0) | Liczba godzin przewidzianych na realizację danej aktywności. |

UNIQUE (SyllabusId, StudyMode, Activity)

Ograniczenie unikalności zapobiega wielokrotnemu wprowadzaniu aktywności o tej samej nazwie w obrębie jednego sylabusa i tej samej formy studiów.

**Przewidywane rodzaje aktywności:** przygotowanie do zajęć, przygotowanie do egzaminu, realizacja projektu, samodzielna nauka, konsultacje z nauczycielem akademickim, studiowanie literatury.

Całkowity nakład pracy studenta obliczany jest oddzielnie dla każdej formy studiów jako suma godzin zajęć dydaktycznych przechowywanych w tabeli SyllabusClasses oraz godzin pozostałych aktywności przechowywanych w tabeli SyllabusWorkloads.

### TeachingLanguages

Tabela przechowuje informacje dotyczące języków, w których realizowane są przedmioty akademickie, wraz z ich kodami oraz nazwami w języku polskim i angielskim.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator języka wykładowego. |
| Code | NVARCHAR(10) | NOT NULL, UNIQUE | Unikalny kod identyfikujący język wykładowy, np. pl, en. |
| NamePl | NVARCHAR(100) | NOT NULL, UNIQUE | Nazwa języka wykładowego w języku polskim. |
| NameEn | NVARCHAR(100) | NOT NULL | Nazwa języka wykładowego w języku angielskim. |

#### Przykładowa zawartość tabeli

| **Id** | **Code** | **NamePl** | **NameEn** |
|---|---|---|---|
| 1 | pl | Polski | Polish |
| 2 | en | Angielski | English |
| 3 | de | Niemiecki | German |

### ClassTypes

Tabela przechowuje informacje dotyczące rodzajów zajęć dydaktycznych realizowanych w ramach przedmiotów akademickich wraz z ich nazwami w języku polskim i angielskim.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator rodzaju zajęć dydaktycznych. |
| NamePl | NVARCHAR(100) | NOT NULL, UNIQUE | Nazwa rodzaju zajęć dydaktycznych w języku polskim. |
| NameEn | NVARCHAR(100) | NOT NULL | Nazwa rodzaju zajęć dydaktycznych w języku angielskim. |

**Przewidywane rodzaje zajęć dydaktycznych:** wykład (Lecture), ćwiczenia (Practical Classes), laboratorium (Laboratory), projekt (Project), seminarium (Seminar), warsztaty (Workshop), praktyka zawodowa (Internship).

### SyllabusInstructors

Tabela przechowuje informacje dotyczące przypisania nauczycieli akademickich do poszczególnych sylabusów, umożliwiając określenie osób prowadzących zajęcia dydaktyczne oraz nadanie im uprawnień do edytowania przypisanych sylabusów.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator przypisania nauczyciela akademickiego do sylabusa. |
| SyllabusId | INT | FK, NOT NULL | Identyfikator sylabusa, odnoszący się do pola Id w tabeli Syllabuses. |
| UserId | INT | FK, NOT NULL | Identyfikator nauczyciela akademickiego prowadzącego zajęcia dydaktyczne, odnoszący się do pola Id w tabeli Users. |

UNIQUE (SyllabusId, UserId)

Ograniczenie unikalności zapobiega wielokrotnemu przypisywaniu tego samego nauczyciela akademickiego do jednego sylabusa.

## Typy wyliczeniowe

W projektowanym systemie typy wyliczeniowe zostaną wykorzystane do reprezentowania zamkniętych zbiorów wartości. W kodzie źródłowym aplikacji zostaną zdefiniowane jako typy enum języka C#, natomiast w bazie danych ich wartości będą przechowywane jako liczby całkowite (INT). Poprawność przechowywanych wartości będzie zapewniana poprzez ograniczenia CHECK oraz mechanizmy walidacji po stronie serwera aplikacji.

### DegreeLevel

Typ wyliczeniowy określający poziom studiów, w ramach którego realizowany jest przedmiot akademicki.

| **Wartość** | **Nazwa** | **Znaczenie** |
|---|---|---|
| 0 | FirstCycle | Studia pierwszego stopnia |
| 1 | SecondCycle | Studia drugiego stopnia |
| 2 | LongCycle | Jednolite studia magisterskie |

### StudyProfile

Typ wyliczeniowy określający profil studiów, w ramach którego realizowany jest przedmiot akademicki.

| **Wartość** | **Nazwa** | **Znaczenie** |
|---|---|---|
| 0 | Academic | Profil ogólnoakademicki |
| 1 | Practical | Profil praktyczny |

### StudyMode

Typ wyliczeniowy określający formę studiów, dla której definiowane są zajęcia dydaktyczne oraz bilans nakładu pracy studenta.

| **Wartość** | **Nazwa** | **Znaczenie** |
|---|---|---|
| 0 | FullTime | Studia stacjonarne |
| 1 | PartTime | Studia niestacjonarne |

### SyllabusStatus

Typ wyliczeniowy określający aktualny status sylabusa w ramach jego cyklu życia.

| **Wartość** | **Nazwa** | **Znaczenie** |
|---|---|---|
| 0 | Draft | Wersja robocza |
| 1 | Published | Opublikowany |
| 2 | Archived | Zarchiwizowany |

### LearningOutcomeCategory

Typ wyliczeniowy określający kategorię przedmiotowego efektu uczenia się.

| **Wartość** | **Nazwa** | **Znaczenie** |
|---|---|---|
| 0 | Knowledge | Wiedza |
| 1 | Skills | Umiejętności |
| 2 | SocialCompetences | Kompetencje społeczne |

## Relacje pomiędzy tabelami

| **Tabela nadrzędna** | **Tabela podrzędna** | **Klucz obcy / tabela pośrednicząca** | **Typ relacji** |
|---|---|---|---|
| Roles | Users | RoleId | 1:N |
| Subjects | Syllabuses | SubjectId | 1:N |
| FieldsOfStudy | Syllabuses | FieldOfStudyId | 1:N |
| OrganizationalUnits | Syllabuses | OrganizationalUnitId | 1:N |
| TeachingLanguages | Syllabuses | TeachingLanguageId | 1:N |
| Users | Syllabuses | CoordinatorUserId | 1:N |
| Users | Syllabuses | CreatedByUserId | 1:N |
| Users | Syllabuses | UpdatedByUserId | 1:N |
| Syllabuses | LearningOutcomes | SyllabusId | 1:N |
| Syllabuses | SyllabusClasses | SyllabusId | 1:N |
| ClassTypes | SyllabusClasses | ClassTypeId | 1:N |
| Syllabuses | SyllabusWorkloads | SyllabusId | 1:N |
| Syllabuses | SyllabusInstructors | SyllabusId | 1:N |
| Users | SyllabusInstructors | UserId | 1:N |
| Users | Syllabuses | Tabela pośrednicząca SyllabusInstructors | N:M |

## Przypadki użycia

**Diagram przypadków użycia** – zostanie uzupełniony na kolejnym etapie prac projektowych.

### UC-01 – Logowanie do systemu

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-01</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Logowanie do systemu</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Student, nauczyciel akademicki, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia użytkownikowi uwierzytelnienie w systemie oraz uzyskanie dostępu do funkcjonalności zgodnie z przypisaną rolą.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję logowania do systemu.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik posiada konto w systemie.</p></li>
<li><p>Użytkownik nie jest zalogowany.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Użytkownik został prawidłowo uwierzytelniony.</p></li>
<li><p>System rozpoczął sesję użytkownika.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera opcję logowania.</p></li>
<li><p>System wyświetla formularz logowania.</p></li>
<li><p>Użytkownik wprowadza adres e-mail oraz hasło.</p></li>
<li><p>Użytkownik zatwierdza formularz.</p></li>
<li><p>System weryfikuje poprawność danych uwierzytelniających.</p></li>
<li><p>System uwierzytelnia użytkownika.</p></li>
<li><p>System przekierowuje użytkownika do głównego widoku aplikacji.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Niekompletne dane logowania</strong></p>
<ol type="1">
<li><p>Użytkownik nie uzupełnia wszystkich wymaganych pól formularza.</p></li>
<li><p>System wyświetla odpowiednie komunikaty walidacyjne.</p></li>
<li><p>Użytkownik uzupełnia brakujące dane.</p></li>
<li><p>Następuje powrót do kroku 4 scenariusza głównego.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Nieprawidłowe dane logowania</strong></p>
<p>System wyświetla komunikat o nieprawidłowych danych logowania i nie uwierzytelnia użytkownika.</p>
<p><strong>E2 – Błąd systemu</strong></p>
<p>System wyświetla komunikat informujący o braku możliwości wykonania operacji. Użytkownik pozostaje niezalogowany.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Użytkownik uzyskuje dostęp do funkcjonalności systemu zgodnie z przypisaną rolą oraz wynikającymi z niej uprawnieniami.</td>
</tr>
</tbody>
</table>

### UC-02 – Wylogowanie z systemu

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-02</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Wylogowanie z systemu</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Student, nauczyciel akademicki, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia użytkownikowi bezpieczne zakończenie sesji oraz wylogowanie z systemu.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję wylogowania z systemu.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td>Użytkownik jest zalogowany do systemu.</td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Sesja uwierzytelnionego użytkownika została zakończona.</p></li>
<li><p>Użytkownik utracił dostęp do funkcjonalności wymagających uwierzytelnienia.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera opcję wylogowania.</p></li>
<li><p>System przetwarza żądanie wylogowania.</p></li>
<li><p>System kończy sesję uwierzytelnionego użytkownika.</p></li>
<li><p>System przekierowuje użytkownika do widoku logowania.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Sesja użytkownika wygasła</strong></p>
<ol type="1">
<li><p>System stwierdza, że sesja użytkownika wygasła przed wykonaniem operacji wylogowania.</p></li>
<li><p>System przekierowuje użytkownika do widoku logowania.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Błąd systemu</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji oraz umożliwia ponowienie próby wylogowania.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Użytkownik zostaje bezpiecznie wylogowany z systemu, a ponowne uzyskanie dostępu do chronionych funkcjonalności wymaga uwierzytelnienia.</td>
</tr>
</tbody>
</table>

### UC-03 – Zarządzanie własnym kontem

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-03</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Zarządzanie własnym kontem</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Student, nauczyciel akademicki, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Średni</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia użytkownikowi przeglądanie i aktualizowanie własnych danych profilowych oraz zmianę hasła.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję zarządzania własnym kontem.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td>Użytkownik jest zalogowany do systemu.</td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Dane profilowe użytkownika zostały wyświetlone lub zaktualizowane.</p></li>
<li><p>W przypadku zmiany hasła nowe hasło zostało bezpiecznie zapisane w postaci skrótu kryptograficznego.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera opcję zarządzania własnym kontem.</p></li>
<li><p>System wyświetla aktualne dane profilowe użytkownika.</p></li>
<li><p>Użytkownik wybiera opcję edycji danych profilowych.</p></li>
<li><p>System wyświetla formularz edycji.</p></li>
<li><p>Użytkownik modyfikuje wybrane dane profilowe, obejmujące imię, nazwisko oraz adres e-mail.</p></li>
<li><p>Użytkownik zatwierdza wprowadzone zmiany.</p></li>
<li><p>System weryfikuje poprawność wprowadzonych danych.</p></li>
<li><p>System zapisuje zmodyfikowane dane w bazie danych.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślną aktualizację danych.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Zmiana hasła</strong></p>
<ol type="1">
<li><p>Użytkownik wybiera opcję zmiany hasła.</p></li>
<li><p>System wyświetla formularz zmiany hasła.</p></li>
<li><p>Użytkownik wprowadza aktualne hasło, nowe hasło oraz jego potwierdzenie.</p></li>
<li><p>Użytkownik zatwierdza formularz.</p></li>
<li><p>System weryfikuje aktualne hasło oraz poprawność nowego hasła.</p></li>
<li><p>System zapisuje skrót kryptograficzny nowego hasła.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślną zmianę hasła.</p></li>
</ol>
<p><strong>A2 – Przeglądanie danych profilowych</strong></p>
<p>Użytkownik przegląda dane profilowe bez wprowadzania zmian.</p>
<p><strong>A3 – Anulowanie operacji</strong></p>
<p>Użytkownik rezygnuje z edycji danych lub zmiany hasła. System nie zapisuje wprowadzonych zmian.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Nieprawidłowe dane profilowe</strong></p>
<p>System wyświetla odpowiednie komunikaty walidacyjne i nie zapisuje zmian.</p>
<p><strong>E2 – Adres e-mail jest już wykorzystywany</strong></p>
<p>System informuje użytkownika, że podany adres e-mail jest przypisany do innego konta, i nie zapisuje zmian.</p>
<p><strong>E3 – Nieprawidłowe aktualne hasło</strong></p>
<p>System wyświetla odpowiedni komunikat i nie dokonuje zmiany hasła.</p>
<p><strong>E4 – Nieprawidłowe nowe hasło</strong></p>
<p>System informuje użytkownika o niespełnieniu wymagań dotyczących hasła lub niezgodności jego potwierdzenia.</p>
<p><strong>E5 – Błąd systemu</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. Dotychczasowe dane pozostają niezmienione.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Użytkownik uzyskuje możliwość samodzielnego zarządzania własnymi danymi profilowymi oraz hasłem, bez konieczności angażowania administratora systemu.</td>
</tr>
</tbody>
</table>

### UC-04 – Personalizowanie interfejsu użytkownika

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-04</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Personalizowanie interfejsu użytkownika</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Student, nauczyciel akademicki, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Średni</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia użytkownikowi dostosowanie interfejsu aplikacji do indywidualnych preferencji w zakresie języka oraz rozmiaru czcionki.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję personalizacji interfejsu.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td>Użytkownik posiada dostęp do interfejsu aplikacji.</td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Interfejs aplikacji został dostosowany do wybranych preferencji użytkownika.</p></li>
<li><p>Wybrane ustawienia zostały zapisane w przeglądarce internetowej.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera opcję personalizacji interfejsu.</p></li>
<li><p>System wyświetla dostępne ustawienia języka oraz rozmiaru czcionki.</p></li>
<li><p>Użytkownik wybiera preferowany język interfejsu (polski lub angielski).</p></li>
<li><p>Użytkownik wybiera preferowany rozmiar czcionki.</p></li>
<li><p>Użytkownik zatwierdza wybrane ustawienia.</p></li>
<li><p>System zapisuje preferencje użytkownika w przeglądarce internetowej.</p></li>
<li><p>System dostosowuje interfejs aplikacji do wybranych ustawień.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Zmiana pojedynczego ustawienia</strong></p>
<p>Użytkownik zmienia wyłącznie język interfejsu lub rozmiar czcionki. Pozostałe ustawienia pozostają niezmienione.</p>
<p><strong>A2 – Anulowanie operacji</strong></p>
<p>Użytkownik rezygnuje z wprowadzania zmian. Dotychczasowe ustawienia pozostają niezmienione.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Brak możliwości zapisania preferencji</strong></p>
<p>System informuje użytkownika o braku możliwości trwałego zapisania wybranych ustawień.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Użytkownik korzysta z interfejsu aplikacji dostosowanego do indywidualnych preferencji językowych oraz potrzeb związanych z czytelnością prezentowanych informacji.</td>
</tr>
</tbody>
</table>

### UC-05 – Przeglądanie sylabusów

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-05</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Przeglądanie sylabusów</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Student, nauczyciel akademicki, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia użytkownikowi przeglądanie opublikowanych oraz archiwalnych sylabusów, ich wyszukiwanie, filtrowanie i sortowanie, a także wyświetlanie szczegółowych informacji dotyczących wybranego sylabusa.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję przeglądania sylabusów.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Użytkownik posiada uprawnienia do przeglądania sylabusów.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>System wyświetlił listę sylabusów lub szczegółowe informacje dotyczące wybranego sylabusa.</p></li>
<li><p>Dane przechowywane w bazie danych pozostały niezmienione.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera opcję przeglądania sylabusów.</p></li>
<li><p>System pobiera i wyświetla listę opublikowanych sylabusów.</p></li>
<li><p>Użytkownik wprowadza nazwę lub kod poszukiwanego przedmiotu.</p></li>
<li><p>Użytkownik określa wybrane kryteria filtrowania oraz sortowania sylabusów.</p></li>
<li><p>System aktualizuje listę sylabusów zgodnie z określonymi kryteriami.</p></li>
<li><p>Użytkownik wybiera sylabus z wyświetlonej listy.</p></li>
<li><p>System pobiera szczegółowe informacje dotyczące wybranego sylabusa.</p></li>
<li><p>System wyświetla kompletną treść sylabusa.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Przeglądanie sylabusów bez określania kryteriów</strong></p>
<p>Użytkownik pomija określanie kryteriów wyszukiwania, filtrowania oraz sortowania. Następuje przejście do kroku 6 scenariusza głównego.</p>
<p><strong>A2 – Przeglądanie archiwalnych sylabusów</strong></p>
<ol type="1">
<li><p>Użytkownik wybiera opcję przeglądania archiwalnych sylabusów.</p></li>
<li><p>System wyświetla listę zarchiwizowanych sylabusów.</p></li>
<li><p>Użytkownik przegląda listę oraz wybiera interesujący go sylabus.</p></li>
<li><p>Następuje przejście do kroku 7 scenariusza głównego.</p></li>
</ol>
<p><strong>A3 – Brak wyników wyszukiwania</strong></p>
<ol type="1">
<li><p>System nie znajduje sylabusów spełniających określone kryteria.</p></li>
<li><p>System wyświetla komunikat informujący o braku wyników.</p></li>
<li><p>Użytkownik może zmodyfikować lub wyczyścić zastosowane kryteria.</p></li>
</ol>
<p><strong>A4 – Powrót do listy sylabusów</strong></p>
<p>Użytkownik opuszcza widok szczegółowy sylabusa i powraca do listy z zachowaniem wcześniej określonych kryteriów wyszukiwania, filtrowania oraz sortowania.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Sylabus jest niedostępny</strong></p>
<p>System informuje użytkownika, że wybrany sylabus jest niedostępny lub użytkownik nie posiada uprawnień do jego przeglądania, oraz umożliwia powrót do listy sylabusów.</p>
<p><strong>E2 – Błąd systemu</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji pobierania danych oraz umożliwia ponowienie próby.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Użytkownik uzyskuje dostęp do informacji dotyczących interesujących go przedmiotów akademickich oraz szczegółowej treści ich sylabusów.</td>
</tr>
</tbody>
</table>

### UC-06 – Eksportowanie sylabusa do formatu PDF

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-06</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Eksportowanie sylabusa do formatu PDF</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Student, nauczyciel akademicki, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Średni</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia użytkownikowi wygenerowanie i pobranie sylabusa w formacie PDF, z zachowaniem ujednoliconej struktury dokumentu oraz zawartych w nim informacji.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję eksportowania sylabusa do formatu PDF.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Wybrany sylabus istnieje w bazie danych.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Dokument PDF został wygenerowany i udostępniony użytkownikowi do pobrania.</p></li>
<li><p>Dane sylabusa przechowywane w bazie danych pozostały niezmienione.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik otwiera widok szczegółowy wybranego sylabusa.</p></li>
<li><p>Użytkownik wybiera opcję eksportowania sylabusa do formatu PDF.</p></li>
<li><p>System pobiera dane wybranego sylabusa.</p></li>
<li><p>System generuje dokument PDF zgodnie z ujednoliconym szablonem.</p></li>
<li><p>System udostępnia wygenerowany dokument do pobrania.</p></li>
<li><p>Użytkownik pobiera dokument na swoje urządzenie.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Eksportowanie archiwalnego sylabusa</strong></p>
<p>Użytkownik wybiera sylabus z archiwum. System generuje dokument PDF na podstawie danych zarchiwizowanego sylabusa.</p>
<p><strong>A2 – Rezygnacja z pobrania dokumentu</strong></p>
<p>Użytkownik rezygnuje z pobrania wygenerowanego dokumentu. Dane sylabusa pozostają niezmienione.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Sylabus jest niedostępny</strong></p>
<p>System informuje użytkownika o braku możliwości pobrania danych wybranego sylabusa.</p>
<p><strong>E2 – Błąd generowania dokumentu</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji generowania dokumentu PDF oraz umożliwia ponowienie próby.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Użytkownik otrzymuje dokument PDF zawierający treść wybranego sylabusa, umożliwiający jego przeglądanie poza aplikacją, przechowywanie oraz drukowanie.</td>
</tr>
</tbody>
</table>

### UC-07 – Tworzenie sylabusa

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-07</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Tworzenie sylabusa</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Nauczyciel akademicki, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia uprawnionemu użytkownikowi utworzenie nowego sylabusa na podstawie ujednoliconej struktury dokumentu, wprowadzenie informacji dotyczących przedmiotu akademickiego oraz zapisanie sylabusa w postaci wersji roboczej.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję utworzenia nowego sylabusa.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Użytkownik posiada uprawnienia do tworzenia sylabusów.</p></li>
<li><p>W systemie znajdują się dane przedmiotów akademickich oraz dane słownikowe niezbędne do utworzenia sylabusa.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Nowy sylabus został zapisany w bazie danych ze statusem wersji roboczej.</p></li>
<li><p>System zarejestrował identyfikator autora oraz datę utworzenia sylabusa.</p></li>
<li><p>Utworzony sylabus jest dostępny do dalszej edycji przez uprawnionych użytkowników.</p></li>
<li><p>Sylabus nie został udostępniony studentom.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera opcję utworzenia nowego sylabusa.</p></li>
<li><p>System wyświetla formularz tworzenia sylabusa.</p></li>
<li><p>Użytkownik wybiera przedmiot akademicki oraz określa kontekst programu studiów.</p></li>
<li><p>Użytkownik uzupełnia podstawowe informacje dotyczące sylabusa.</p></li>
<li><p>Użytkownik wprowadza treści merytoryczne, efekty uczenia się, informacje dotyczące zajęć dydaktycznych oraz bilansu nakładu pracy studenta.</p></li>
<li><p>Użytkownik wybiera opcję zapisania sylabusa.</p></li>
<li><p>System weryfikuje poprawność wprowadzonych danych oraz kompletność informacji wymaganych do utworzenia wersji roboczej.</p></li>
<li><p>System sprawdza, czy sylabus o wskazanych danych identyfikacyjnych nie istnieje już w bazie danych.</p></li>
<li><p>System zapisuje nowy sylabus ze statusem wersji roboczej oraz rejestruje jego autora i datę utworzenia.</p></li>
<li><p>Jeżeli sylabus został utworzony przez nauczyciela akademickiego, system automatycznie przypisuje go do utworzonego sylabusa jako nauczyciela prowadzącego.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne utworzenie sylabusa.</p></li>
<li><p>System przekierowuje użytkownika do widoku edycji utworzonego sylabusa.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Zapisanie niekompletnego sylabusa</strong></p>
<p>Użytkownik wprowadza wyłącznie informacje wymagane do utworzenia wersji roboczej. System zapisuje sylabus, umożliwiając późniejsze uzupełnienie brakujących treści.</p>
<p><strong>A2 – Anulowanie operacji</strong></p>
<p>Użytkownik rezygnuje z tworzenia sylabusa przed jego zapisaniem. System nie zapisuje wprowadzonych danych.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Brak wymaganych danych lub nieprawidłowe dane</strong></p>
<p>System wyświetla odpowiednie komunikaty walidacyjne, zachowuje wprowadzone informacje i umożliwia ich poprawienie.</p>
<p><strong>E2 – Sylabus już istnieje</strong></p>
<p>System informuje użytkownika o istnieniu sylabusa dla tego samego przedmiotu i kontekstu programu studiów oraz uniemożliwia utworzenie duplikatu.</p>
<p><strong>E3 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do utworzenia sylabusa i przerywa operację.</p>
<p><strong>E4 – Błąd zapisu danych</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. Dane nie zostają częściowo zapisane w bazie danych, a użytkownik może ponowić próbę.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Użytkownik tworzy nowy sylabus w postaci wersji roboczej, który może być następnie uzupełniany, modyfikowany oraz przygotowywany do opublikowania.</td>
</tr>
</tbody>
</table>

### UC-08 – Edytowanie sylabusa

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-08</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Edytowanie sylabusa</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Nauczyciel akademicki, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia uprawnionemu użytkownikowi modyfikowanie informacji zawartych w istniejącym sylabusie, w szczególności danych podstawowych, treści merytorycznych, efektów uczenia się, zajęć dydaktycznych oraz bilansu nakładu pracy studenta.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję edycji wybranego sylabusa.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Wybrany sylabus istnieje w bazie danych.</p></li>
<li><p>Użytkownik posiada uprawnienia do edycji wybranego sylabusa.</p></li>
<li><p>Sylabus ma status „Wersja robocza” lub „Opublikowany”.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Zmodyfikowane dane sylabusa zostały zapisane w bazie danych.</p></li>
<li><p>System zarejestrował identyfikator użytkownika dokonującego modyfikacji oraz datę ostatniej modyfikacji.</p></li>
<li><p>Integralność danych sylabusa oraz danych z nim powiązanych została zachowana.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera sylabus przeznaczony do edycji.</p></li>
<li><p>Użytkownik wybiera opcję edycji sylabusa.</p></li>
<li><p>System weryfikuje uprawnienia użytkownika oraz status sylabusa.</p></li>
<li><p>System pobiera aktualne dane sylabusa i wyświetla formularz edycji.</p></li>
<li><p>Użytkownik modyfikuje wybrane informacje zawarte w sylabusie.</p></li>
<li><p>System aktualizuje obliczenia dotyczące całkowitego nakładu pracy studenta, jeżeli zmodyfikowano dane wpływające na jego wartość.</p></li>
<li><p>Użytkownik zatwierdza wprowadzone zmiany.</p></li>
<li><p>System weryfikuje poprawność wprowadzonych danych oraz ich kompletność w zakresie wymaganym dla aktualnego statusu sylabusa.</p></li>
<li><p>System zapisuje zmodyfikowane dane sylabusa oraz powiązane z nim informacje w bazie danych.</p></li>
<li><p>System aktualizuje identyfikator użytkownika dokonującego ostatniej modyfikacji oraz datę ostatniej modyfikacji.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne zapisanie zmian.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Zapisanie niekompletnej wersji roboczej</strong></p>
<p>Użytkownik zapisuje zmiany w sylabusie posiadającym status wersji roboczej, pomimo nieuzupełnienia wszystkich informacji wymaganych do jego opublikowania.</p>
<p><strong>A2 – Podgląd sylabusa</strong></p>
<p>Użytkownik wybiera opcję podglądu sylabusa. System prezentuje jego treść z uwzględnieniem aktualnie wprowadzonych zmian, umożliwiając powrót do formularza edycji.</p>
<p><strong>A3 – Anulowanie operacji</strong></p>
<p>Użytkownik rezygnuje z edycji sylabusa przed zapisaniem zmian. System odrzuca niezapisane modyfikacje, zachowując dotychczasowe dane.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Nieprawidłowe dane</strong></p>
<p>System wyświetla odpowiednie komunikaty walidacyjne, zachowuje wprowadzone informacje i umożliwia ich poprawienie.</p>
<p><strong>E2 – Naruszenie unikalności sylabusa</strong></p>
<p>System wykrywa, że zmodyfikowane dane identyfikacyjne odpowiadają innemu istniejącemu sylabusowi, i uniemożliwia zapisanie zmian.</p>
<p><strong>E3 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do edycji wybranego sylabusa i przerywa operację.</p>
<p><strong>E4 – Błąd zapisu danych</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. Wprowadzone zmiany nie zostają częściowo zapisane w bazie danych, a użytkownik może ponowić próbę.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Użytkownik dokonuje aktualizacji treści istniejącego sylabusa z zachowaniem poprawności i integralności danych oraz informacji dotyczących ostatniej modyfikacji.</td>
</tr>
</tbody>
</table>

### UC-09 – Zarządzanie przypisaniem nauczycieli akademickich

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-09</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Zarządzanie przypisaniem nauczycieli akademickich</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Koordynator przedmiotu, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia przypisywanie nauczycieli akademickich do wybranego sylabusa, usuwanie istniejących przypisań oraz wyznaczanie i zmianę koordynatora przedmiotu przez uprawnionych użytkowników.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję zarządzania przypisaniem nauczycieli akademickich do wybranego sylabusa.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Wybrany sylabus istnieje w bazie danych.</p></li>
<li><p>Użytkownik posiada odpowiednie uprawnienia do zarządzania przypisaniami.</p></li>
<li><p>Status sylabusa umożliwia jego modyfikację.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Zmodyfikowane przypisania nauczycieli akademickich zostały zapisane w bazie danych.</p></li>
<li><p>Uprawnienia do edycji sylabusa odpowiadają aktualnym przypisaniom.</p></li>
<li><p>System zarejestrował użytkownika dokonującego modyfikacji oraz datę ostatniej modyfikacji sylabusa.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera sylabus.</p></li>
<li><p>Użytkownik wybiera opcję zarządzania przypisaniem nauczycieli akademickich.</p></li>
<li><p>System weryfikuje uprawnienia użytkownika oraz status sylabusa.</p></li>
<li><p>System wyświetla aktualną listę przypisanych nauczycieli akademickich oraz informacje dotyczące koordynatora przedmiotu.</p></li>
<li><p>Użytkownik wybiera opcję przypisania nauczyciela akademickiego.</p></li>
<li><p>System wyświetla listę dostępnych nauczycieli akademickich.</p></li>
<li><p>Użytkownik wybiera nauczyciela akademickiego i zatwierdza przypisanie.</p></li>
<li><p>System weryfikuje poprawność przypisania.</p></li>
<li><p>System zapisuje nowe przypisanie w bazie danych oraz aktualizuje informacje dotyczące ostatniej modyfikacji sylabusa.</p></li>
<li><p>System wyświetla zaktualizowaną listę przypisanych nauczycieli akademickich oraz komunikat potwierdzający wykonanie operacji.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Usunięcie przypisania nauczyciela akademickiego</strong></p>
<ol type="1">
<li><p>Użytkownik wybiera nauczyciela akademickiego z listy istniejących przypisań.</p></li>
<li><p>Użytkownik wybiera opcję usunięcia przypisania.</p></li>
<li><p>Użytkownik potwierdza wykonanie operacji.</p></li>
<li><p>System usuwa przypisanie, aktualizuje informacje dotyczące ostatniej modyfikacji sylabusa oraz wyświetla zaktualizowaną listę nauczycieli akademickich.</p></li>
</ol>
<p><strong>A2 – Wyznaczenie lub zmiana koordynatora przedmiotu</strong></p>
<ol type="1">
<li><p>Administrator wybiera opcję wyznaczenia lub zmiany koordynatora przedmiotu.</p></li>
<li><p>System wyświetla listę dostępnych nauczycieli akademickich.</p></li>
<li><p>Administrator wybiera nauczyciela akademickiego i zatwierdza operację.</p></li>
<li><p>System weryfikuje poprawność wyboru, zapisuje dane koordynatora przedmiotu oraz aktualizuje informacje dotyczące ostatniej modyfikacji sylabusa.</p></li>
<li><p>System wyświetla komunikat potwierdzający wykonanie operacji.</p></li>
</ol>
<p><strong>A3 – Anulowanie operacji</strong></p>
<p>Użytkownik rezygnuje z wykonania operacji przed jej zatwierdzeniem. Dotychczasowe przypisania pozostają niezmienione.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Nauczyciel akademicki jest już przypisany do sylabusa</strong></p>
<p>System informuje użytkownika o istnieniu przypisania i uniemożliwia utworzenie duplikatu.</p>
<p><strong>E2 – Status sylabusa uniemożliwia modyfikację</strong></p>
<p>System informuje użytkownika o braku możliwości zmiany przypisań ze względu na aktualny status sylabusa.</p>
<p><strong>E3 – Błąd zapisu danych</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. Dotychczasowe przypisania pozostają niezmienione.</p>
<p><strong>E4 – Nieprawidłowa rola przypisywanego użytkownika</strong></p>
<p>System wykrywa, że wybrany użytkownik nie posiada roli nauczyciela akademickiego, i uniemożliwia wykonanie operacji.</p>
<p><strong>E5 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do wykonania wybranej operacji i przerywa jej realizację.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Do sylabusa przypisani są właściwi nauczyciele akademiccy oraz koordynator przedmiotu, a dostęp do funkcjonalności związanych z jego edycją jest zgodny z aktualnymi przypisaniami i uprawnieniami użytkowników.</td>
</tr>
</tbody>
</table>

### UC-10 – Publikowanie sylabusa

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-10</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Publikowanie sylabusa</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Koordynator przedmiotu, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia uprawnionemu użytkownikowi zweryfikowanie kompletności i poprawności danych sylabusa, zmianę jego statusu z wersji roboczej na opublikowany oraz udostępnienie jego treści studentom.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję opublikowania sylabusa.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Wybrany sylabus istnieje w bazie danych.</p></li>
<li><p>Użytkownik posiada uprawnienia do publikowania wybranego sylabusa.</p></li>
<li><p>Sylabus ma status „Wersja robocza”.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Sylabus ma status „Opublikowany”.</p></li>
<li><p>Sylabus jest dostępny dla studentów oraz pozostałych uprawnionych użytkowników.</p></li>
<li><p>Sylabus jest uwzględniany na liście opublikowanych sylabusów.</p></li>
<li><p>System zarejestrował identyfikator użytkownika dokonującego publikacji jako ostatniej modyfikacji oraz datę tej modyfikacji.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera sylabus przeznaczony do opublikowania.</p></li>
<li><p>Użytkownik wybiera opcję publikowania sylabusa.</p></li>
<li><p>System weryfikuje uprawnienia użytkownika oraz aktualny status sylabusa.</p></li>
<li><p>System weryfikuje kompletność i poprawność danych zawartych w sylabusie.</p></li>
<li><p>System wyświetla podgląd sylabusa oraz prośbę o potwierdzenie publikacji.</p></li>
<li><p>Użytkownik zapoznaje się z treścią sylabusa i potwierdza publikację.</p></li>
<li><p>System ponownie weryfikuje warunki publikacji.</p></li>
<li><p>System zmienia status sylabusa z wersji roboczej na opublikowany oraz aktualizuje informacje dotyczące ostatniej modyfikacji.</p></li>
<li><p>System udostępnia sylabus studentom oraz pozostałym uprawnionym użytkownikom.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne opublikowanie sylabusa.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Niekompletne lub nieprawidłowe dane sylabusa</strong></p>
<ol type="1">
<li><p>System wykrywa brak wymaganych informacji lub nieprawidłowości w danych sylabusa.</p></li>
<li><p>System wyświetla informacje dotyczące wykrytych braków i nieprawidłowości.</p></li>
<li><p>Użytkownik przechodzi do widoku edycji sylabusa.</p></li>
<li><p>Użytkownik uzupełnia lub poprawia wymagane informacje i zapisuje zmiany.</p></li>
<li><p>Użytkownik ponownie rozpoczyna proces publikowania sylabusa.</p></li>
</ol>
<p><strong>A2 – Powrót do edycji sylabusa</strong></p>
<p>Użytkownik po zapoznaniu się z podglądem sylabusa rezygnuje z jego publikacji i powraca do formularza edycji.</p>
<p><strong>A3 – Anulowanie publikacji</strong></p>
<p>Użytkownik rezygnuje z publikacji przed jej zatwierdzeniem. Sylabus zachowuje status wersji roboczej.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Nieprawidłowy status sylabusa</strong></p>
<p>System wykrywa, że sylabus nie posiada statusu wersji roboczej, i uniemożliwia wykonanie operacji publikowania.</p>
<p><strong>E2 – Sylabus jest niedostępny</strong></p>
<p>System informuje użytkownika o braku możliwości wykonania operacji ze względu na niedostępność wybranego sylabusa.</p>
<p><strong>E3 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do opublikowania wybranego sylabusa i przerywa operację.</p>
<p><strong>E4 – Błąd zapisu danych</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. Jeżeli zapis nie został wykonany pomyślnie, sylabus zachowuje dotychczasowy status.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Kompletny i poprawny sylabus zostaje opublikowany oraz udostępniony studentom i pozostałym uprawnionym użytkownikom systemu.</td>
</tr>
</tbody>
</table>

### UC-11 – Usuwanie sylabusa

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-11</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Usuwanie sylabusa</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Koordynator przedmiotu, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Średni</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia uprawnionemu użytkownikowi trwałe usunięcie sylabusa posiadającego status wersji roboczej wraz z powiązanymi z nim danymi, z zachowaniem integralności bazy danych.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję usunięcia wybranego sylabusa.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Wybrany sylabus istnieje w bazie danych.</p></li>
<li><p>Użytkownik posiada uprawnienia do usunięcia wybranego sylabusa.</p></li>
<li><p>Sylabus ma status „Wersja robocza”.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Sylabus oraz dane bezpośrednio od niego zależne zostały usunięte z bazy danych.</p></li>
<li><p>Usunięty sylabus nie jest dostępny dla użytkowników systemu.</p></li>
<li><p>Integralność pozostałych danych przechowywanych w bazie danych została zachowana.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera sylabus przeznaczony do usunięcia.</p></li>
<li><p>Użytkownik wybiera opcję usunięcia sylabusa.</p></li>
<li><p>System weryfikuje uprawnienia użytkownika oraz aktualny status sylabusa.</p></li>
<li><p>System wyświetla komunikat informujący o nieodwracalności operacji oraz prośbę o potwierdzenie usunięcia.</p></li>
<li><p>Użytkownik potwierdza usunięcie sylabusa.</p></li>
<li><p>System ponownie weryfikuje warunki wykonania operacji.</p></li>
<li><p>System usuwa sylabus wraz z bezpośrednio zależnymi od niego danymi.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne usunięcie sylabusa.</p></li>
<li><p>System przekierowuje użytkownika do zaktualizowanej listy sylabusów.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Anulowanie operacji usuwania</strong></p>
<ol type="1">
<li><p>Użytkownik rezygnuje z usunięcia sylabusa na etapie potwierdzania operacji.</p></li>
<li><p>System przerywa operację usuwania.</p></li>
<li><p>System powraca do poprzedniego widoku.</p></li>
<li><p>Sylabus oraz powiązane z nim dane pozostają niezmienione.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do usunięcia wybranego sylabusa i przerywa operację.</p>
<p><strong>E2 – Status sylabusa uniemożliwia usunięcie</strong></p>
<p>System wykrywa, że sylabus ma status „Opublikowany” lub zarchiwizowanego, i uniemożliwia jego usunięcie.</p>
<p><strong>E3 – Sylabus nie istnieje</strong></p>
<p>System informuje użytkownika, że wybrany sylabus nie istnieje lub został wcześniej usunięty, oraz umożliwia powrót do listy sylabusów.</p>
<p><strong>E4 – Błąd usuwania danych</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. Sylabus oraz powiązane z nim dane nie zostają częściowo usunięte, a użytkownik może ponowić próbę.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Niepotrzebny sylabus posiadający status wersji roboczej zostaje trwale usunięty z systemu wraz z zależnymi od niego danymi, bez naruszenia integralności pozostałych zasobów systemu.</td>
</tr>
</tbody>
</table>

### UC-12 – Kopiowanie sylabusa

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-12</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Kopiowanie sylabusa</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Nauczyciel akademicki, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Średni</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia uprawnionemu użytkownikowi utworzenie nowego sylabusa na podstawie istniejącego dokumentu, z zachowaniem jego treści merytorycznych oraz powiązanych danych, na potrzeby kolejnych lat akademickich.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję kopiowania wybranego sylabusa.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Sylabus przeznaczony do skopiowania istnieje w bazie danych.</p></li>
<li><p>Użytkownik posiada uprawnienia do kopiowania wybranego sylabusa oraz tworzenia nowych sylabusów.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>W bazie danych został utworzony nowy sylabus posiadający odrębny identyfikator oraz status wersji roboczej.</p></li>
<li><p>Treści merytoryczne oraz odpowiednie dane powiązane zostały skopiowane do nowego sylabusa.</p></li>
<li><p>System zarejestrował identyfikator autora oraz datę utworzenia nowego sylabusa.</p></li>
<li><p>Sylabus źródłowy oraz powiązane z nim dane pozostały niezmienione.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera sylabus przeznaczony do skopiowania.</p></li>
<li><p>Użytkownik wybiera opcję kopiowania sylabusa.</p></li>
<li><p>System weryfikuje uprawnienia użytkownika.</p></li>
<li><p>System wyświetla formularz zawierający podstawowe dane identyfikacyjne sylabusa źródłowego.</p></li>
<li><p>Użytkownik określa docelowy rok akademicki.</p></li>
<li><p>Użytkownik zatwierdza operację kopiowania.</p></li>
<li><p>System weryfikuje poprawność wprowadzonych danych oraz sprawdza, czy sylabus o wskazanych danych identyfikacyjnych nie istnieje już w bazie danych.</p></li>
<li><p>System tworzy nowy sylabus na podstawie danych sylabusa źródłowego, z uwzględnieniem docelowego roku akademickiego, z pominięciem informacji dotyczących koordynatora przedmiotu, przypisań nauczycieli akademickich oraz dodatkowego opisu osób prowadzących zajęcia dydaktyczne.</p></li>
<li><p>System kopiuje powiązane efekty uczenia się, zajęcia dydaktyczne oraz dane dotyczące bilansu nakładu pracy studenta.</p></li>
<li><p>System nadaje nowemu sylabusowi status wersji roboczej, rejestruje użytkownika wykonującego operację jako jego autora oraz zapisuje aktualną datę i czas utworzenia. Informacje dotyczące ostatniej modyfikacji pozostają nieuzupełnione.</p></li>
<li><p>Jeżeli operacja kopiowania została wykonana przez nauczyciela akademickiego, system automatycznie przypisuje go do nowo utworzonego sylabusa, umożliwiając jego dalszą edycję.</p></li>
<li><p>System zapisuje nowy sylabus wraz z powiązanymi danymi w bazie danych.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne skopiowanie sylabusa i przekierowuje użytkownika do widoku jego edycji.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Kopiowanie archiwalnego sylabusa</strong></p>
<p>Użytkownik wybiera sylabus mający status „Zarchiwizowany”. System tworzy na jego podstawie nowy sylabus w postaci wersji roboczej, nie modyfikując dokumentu archiwalnego.</p>
<p><strong>A2 – Anulowanie operacji</strong></p>
<p>Użytkownik rezygnuje z kopiowania sylabusa przed zatwierdzeniem operacji. System nie tworzy nowego sylabusa, a dane sylabusa źródłowego pozostają niezmienione.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Sylabus już istnieje</strong></p>
<p>System wykrywa istnienie sylabusa o wskazanych danych identyfikacyjnych, wyświetla odpowiedni komunikat i uniemożliwia utworzenie duplikatu.</p>
<p><strong>E2 – Nieprawidłowe dane</strong></p>
<p>System wyświetla odpowiednie komunikaty walidacyjne i umożliwia użytkownikowi poprawienie wprowadzonych danych.</p>
<p><strong>E3 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do skopiowania wybranego sylabusa i przerywa operację.</p>
<p><strong>E4 – Sylabus źródłowy jest niedostępny</strong></p>
<p>System informuje użytkownika o braku możliwości pobrania danych sylabusa źródłowego i przerywa operację.</p>
<p><strong>E5 – Błąd zapisu danych</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. Nowy sylabus oraz powiązane z nim dane nie zostają częściowo zapisane w bazie danych.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Użytkownik uzyskuje nowy sylabus w postaci wersji roboczej, utworzony na podstawie istniejącego dokumentu, co ogranicza konieczność ponownego wprowadzania informacji i usprawnia przygotowywanie dokumentacji dydaktycznej na kolejne lata akademickie.</td>
</tr>
</tbody>
</table>

### UC-13 – Archiwizowanie sylabusa

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-13</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Archiwizowanie sylabusa</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Koordynator przedmiotu, administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Średni</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia uprawnionemu użytkownikowi archiwizowanie nieaktualnego sylabusa poprzez zmianę jego statusu, z zachowaniem zawartych w nim informacji oraz możliwości ich późniejszego przeglądania.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję archiwizowania wybranego sylabusa.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Wybrany sylabus istnieje w bazie danych.</p></li>
<li><p>Użytkownik posiada uprawnienia do archiwizowania wybranego sylabusa.</p></li>
<li><p>Sylabus ma status „Opublikowany”.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Sylabus ma status „Zarchiwizowany”.</p></li>
<li><p>Sylabus nie jest uwzględniany na liście aktualnie opublikowanych sylabusów.</p></li>
<li><p>Sylabus jest dostępny w archiwum.</p></li>
<li><p>Treść sylabusa oraz powiązane z nim dane zostały zachowane.</p></li>
<li><p>System zarejestrował użytkownika dokonującego archiwizacji oraz datę ostatniej modyfikacji.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera sylabus przeznaczony do archiwizacji.</p></li>
<li><p>Użytkownik wybiera opcję archiwizowania sylabusa.</p></li>
<li><p>System weryfikuje uprawnienia użytkownika oraz aktualny status sylabusa.</p></li>
<li><p>System wyświetla informację dotyczącą skutków archiwizacji oraz prośbę o potwierdzenie operacji.</p></li>
<li><p>Użytkownik potwierdza archiwizację sylabusa.</p></li>
<li><p>System ponownie weryfikuje warunki wykonania operacji.</p></li>
<li><p>System zmienia status sylabusa z opublikowanego na zarchiwizowany.</p></li>
<li><p>System aktualizuje informacje dotyczące ostatniej modyfikacji sylabusa.</p></li>
<li><p>System udostępnia sylabus na liście archiwalnych sylabusów.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne zarchiwizowanie sylabusa.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Anulowanie archiwizacji</strong></p>
<ol type="1">
<li><p>Użytkownik rezygnuje z archiwizacji sylabusa przed zatwierdzeniem operacji.</p></li>
<li><p>System przerywa operację archiwizowania.</p></li>
<li><p>System powraca do poprzedniego widoku.</p></li>
<li><p>Sylabus zachowuje dotychczasowy status oraz zawartość.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do archiwizowania wybranego sylabusa i przerywa operację.</p>
<p><strong>E2 – Nieprawidłowy status sylabusa</strong></p>
<p>System wykrywa, że sylabus nie posiada statusu opublikowanego, i uniemożliwia wykonanie operacji archiwizowania.</p>
<p><strong>E3 – Sylabus jest niedostępny</strong></p>
<p>System informuje użytkownika o braku możliwości wykonania operacji ze względu na niedostępność wybranego sylabusa.</p>
<p><strong>E4 – Błąd zapisu danych</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. W przypadku niepowodzenia zapisu sylabus zachowuje dotychczasowy status, a użytkownik może ponowić próbę.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Nieaktualny sylabus zostaje zarchiwizowany z zachowaniem jego treści oraz możliwości późniejszego przeglądania, eksportowania i wykorzystania jako podstawy do utworzenia nowego sylabusa.</td>
</tr>
</tbody>
</table>

### UC-14 – Zarządzanie kontami użytkowników

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-14</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Zarządzanie kontami użytkowników</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia administratorowi tworzenie, przeglądanie oraz modyfikowanie kont użytkowników systemu, w tym przypisywanie i zmianę ról określających zakres dostępnych funkcjonalności.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Administrator wybiera opcję zarządzania kontami użytkowników.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Użytkownik posiada rolę administratora.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Dane kont użytkowników zostały wyświetlone, utworzone lub zaktualizowane, zależnie od wykonanej operacji.</p></li>
<li><p>Uprawnienia użytkowników odpowiadają aktualnie przypisanym rolom.</p></li>
<li><p>Integralność danych przechowywanych w bazie danych została zachowana.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Administrator wybiera opcję zarządzania kontami użytkowników.</p></li>
<li><p>System weryfikuje uprawnienia administratora.</p></li>
<li><p>System pobiera i wyświetla listę kont użytkowników wraz z przypisanymi rolami.</p></li>
<li><p>Administrator wybiera konto przeznaczone do modyfikacji.</p></li>
<li><p>System wyświetla formularz edycji danych wybranego użytkownika.</p></li>
<li><p>Administrator modyfikuje wybrane dane użytkownika lub przypisaną mu rolę.</p></li>
<li><p>Administrator zatwierdza wprowadzone zmiany.</p></li>
<li><p>System weryfikuje poprawność danych oraz dopuszczalność zmiany roli użytkownika.</p></li>
<li><p>System zapisuje zmodyfikowane dane w bazie danych.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślną aktualizację konta użytkownika.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Tworzenie nowego konta użytkownika</strong></p>
<ol type="1">
<li><p>Administrator wybiera opcję utworzenia nowego konta.</p></li>
<li><p>System wyświetla formularz tworzenia konta.</p></li>
<li><p>Administrator wprowadza dane użytkownika, hasło początkowe oraz wybiera odpowiednią rolę.</p></li>
<li><p>Administrator zatwierdza wprowadzone dane.</p></li>
<li><p>System weryfikuje poprawność danych oraz unikalność adresu e-mail.</p></li>
<li><p>System zapisuje nowe konto użytkownika w bazie danych, przechowując hasło w postaci bezpiecznego skrótu kryptograficznego.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne utworzenie konta.</p></li>
</ol>
<p><strong>A2 – Wyszukiwanie i filtrowanie kont użytkowników</strong></p>
<p>Administrator określa kryteria wyszukiwania lub filtrowania. System wyświetla listę kont spełniających określone kryteria.</p>
<p><strong>A3 – Przeglądanie danych użytkownika</strong></p>
<p>Administrator przegląda dane wybranego użytkownika bez wprowadzania zmian.</p>
<p><strong>A4 – Anulowanie operacji</strong></p>
<p>Administrator rezygnuje z tworzenia lub modyfikowania konta przed zatwierdzeniem operacji. System nie zapisuje wprowadzonych zmian.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Nieprawidłowe dane użytkownika</strong></p>
<p>System wyświetla odpowiednie komunikaty walidacyjne i umożliwia poprawienie wprowadzonych danych.</p>
<p><strong>E2 – Adres e-mail jest już wykorzystywany</strong></p>
<p>System informuje administratora, że podany adres e-mail jest przypisany do innego konta, i uniemożliwia zapisanie danych.</p>
<p><strong>E3 – Niedozwolona zmiana roli użytkownika</strong></p>
<p>System wykrywa, że zmiana roli użytkownika narusza obowiązujące reguły biznesowe lub istniejące przypisania do sylabusów, i uniemożliwia wykonanie operacji.</p>
<p><strong>E4 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do zarządzania kontami użytkowników i przerywa operację.</p>
<p><strong>E5 – Konto użytkownika jest niedostępne</strong></p>
<p>System informuje administratora o braku możliwości pobrania danych wybranego konta.</p>
<p><strong>E6 – Błąd zapisu danych</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. Wprowadzone zmiany nie zostają częściowo zapisane w bazie danych.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Administrator uzyskuje możliwość centralnego zarządzania kontami użytkowników oraz przypisanymi im rolami, zapewniając dostęp do funkcjonalności systemu zgodnie z przyjętym modelem uprawnień.</td>
</tr>
</tbody>
</table>

### UC-15 – Zarządzanie przedmiotami akademickimi

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-15</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Zarządzanie przedmiotami akademickimi</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia administratorowi dodawanie, edytowanie, usuwanie oraz przeglądanie przedmiotów akademickich stanowiących podstawę tworzenia sylabusów w systemie.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Administrator wybiera opcję zarządzania przedmiotami akademickimi.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Użytkownik posiada rolę administratora.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Dane przedmiotów akademickich zostały wyświetlone, dodane, zmodyfikowane lub usunięte, zależnie od wykonanej operacji.</p></li>
<li><p>Aktualne dane przedmiotów są dostępne podczas tworzenia i edytowania sylabusów.</p></li>
<li><p>Integralność danych przechowywanych w bazie danych została zachowana.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Administrator wybiera opcję zarządzania przedmiotami akademickimi.</p></li>
<li><p>System weryfikuje uprawnienia administratora.</p></li>
<li><p>System pobiera i wyświetla listę przedmiotów akademickich.</p></li>
<li><p>Administrator wybiera opcję dodania nowego przedmiotu.</p></li>
<li><p>System wyświetla formularz dodawania przedmiotu.</p></li>
<li><p>Administrator wprowadza kod przedmiotu oraz jego nazwę w języku polskim i angielskim.</p></li>
<li><p>Administrator zatwierdza wprowadzone dane.</p></li>
<li><p>System weryfikuje poprawność danych oraz unikalność kodu przedmiotu.</p></li>
<li><p>System zapisuje nowy przedmiot akademicki w bazie danych.</p></li>
<li><p>System wyświetla zaktualizowaną listę przedmiotów oraz komunikat potwierdzający pomyślne wykonanie operacji.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Edytowanie przedmiotu akademickiego</strong></p>
<ol type="1">
<li><p>Administrator wybiera przedmiot przeznaczony do edycji.</p></li>
<li><p>System wyświetla formularz zawierający aktualne dane przedmiotu.</p></li>
<li><p>Administrator modyfikuje wybrane informacje i zatwierdza zmiany.</p></li>
<li><p>System weryfikuje poprawność wprowadzonych danych oraz dopuszczalność modyfikacji.</p></li>
<li><p>System zapisuje zmodyfikowane dane i wyświetla komunikat potwierdzający wykonanie operacji.</p></li>
</ol>
<p><strong>A2 – Usuwanie przedmiotu akademickiego</strong></p>
<ol type="1">
<li><p>Administrator wybiera przedmiot przeznaczony do usunięcia.</p></li>
<li><p>System sprawdza, czy przedmiot jest powiązany z istniejącymi sylabusami.</p></li>
<li><p>Jeżeli przedmiot nie posiada powiązań, system wyświetla prośbę o potwierdzenie usunięcia.</p></li>
<li><p>Administrator potwierdza wykonanie operacji.</p></li>
<li><p>System ponownie weryfikuje możliwość usunięcia przedmiotu.</p></li>
<li><p>System usuwa przedmiot z bazy danych i aktualizuje listę przedmiotów akademickich.</p></li>
</ol>
<p><strong>A3 – Wyszukiwanie przedmiotów akademickich</strong></p>
<p>Administrator wprowadza nazwę lub kod poszukiwanego przedmiotu. System wyświetla listę przedmiotów spełniających określone kryteria.</p>
<p><strong>A4 – Przeglądanie przedmiotów akademickich</strong></p>
<p>Administrator przegląda dane przedmiotów bez wprowadzania zmian.</p>
<p><strong>A5 – Anulowanie operacji</strong></p>
<p>Administrator rezygnuje z wykonania operacji przed jej zatwierdzeniem. Dotychczasowe dane pozostają niezmienione.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Nieprawidłowe dane przedmiotu</strong></p>
<p>System wyświetla odpowiednie komunikaty walidacyjne i umożliwia poprawienie wprowadzonych danych.</p>
<p><strong>E2 – Kod przedmiotu jest już wykorzystywany</strong></p>
<p>System informuje administratora o istnieniu przedmiotu posiadającego wskazany kod i uniemożliwia zapisanie danych.</p>
<p><strong>E3 – Przedmiot jest powiązany z istniejącymi sylabusami</strong></p>
<p>System informuje administratora o braku możliwości usunięcia przedmiotu ze względu na istniejące powiązania z sylabusami.</p>
<p><strong>E4 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do zarządzania przedmiotami akademickimi i przerywa operację.</p>
<p><strong>E5 – Przedmiot akademicki jest niedostępny</strong></p>
<p>System informuje administratora, że wybrany przedmiot nie istnieje lub został wcześniej usunięty.</p>
<p><strong>E6 – Błąd systemu</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. W przypadku niepowodzenia zapisu lub usuwania danych dotychczasowe dane pozostają niezmienione.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Administrator uzyskuje możliwość centralnego zarządzania wykazem przedmiotów akademickich, zapewniając spójność i poprawność danych wykorzystywanych podczas tworzenia oraz edytowania sylabusów.</td>
</tr>
</tbody>
</table>

### UC-16 – Zarządzanie danymi słownikowymi

<table>

<thead>
<tr>
<th><strong>ID</strong></th>
<th>UC-16</th>
</tr>
</thead>
<tbody>
<tr>
<td><strong>Nazwa</strong></td>
<td>Zarządzanie danymi słownikowymi</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Administrator.</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia administratorowi dodawanie, edytowanie, usuwanie oraz przeglądanie danych słownikowych wykorzystywanych w systemie, obejmujących kierunki studiów, jednostki organizacyjne, języki prowadzenia zajęć oraz rodzaje zajęć dydaktycznych.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Administrator wybiera opcję zarządzania danymi słownikowymi.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Użytkownik posiada rolę administratora.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Dane wybranego słownika zostały wyświetlone, dodane, zmodyfikowane lub usunięte, zależnie od wykonanej operacji.</p></li>
<li><p>Aktualne dane słownikowe są dostępne w odpowiednich funkcjonalnościach systemu.</p></li>
<li><p>Integralność danych przechowywanych w bazie danych została zachowana.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Administrator wybiera opcję zarządzania danymi słownikowymi.</p></li>
<li><p>System weryfikuje uprawnienia administratora.</p></li>
<li><p>System wyświetla listę dostępnych słowników.</p></li>
<li><p>Administrator wybiera słownik przeznaczony do zarządzania.</p></li>
<li><p>System pobiera i wyświetla dane wybranego słownika.</p></li>
<li><p>Administrator wybiera opcję dodania nowej pozycji.</p></li>
<li><p>System wyświetla formularz odpowiedni dla wybranego słownika.</p></li>
<li><p>Administrator wprowadza wymagane dane i zatwierdza operację.</p></li>
<li><p>System weryfikuje poprawność oraz unikalność danych zgodnie z ograniczeniami właściwymi dla wybranego słownika.</p></li>
<li><p>System zapisuje nową pozycję w bazie danych.</p></li>
<li><p>System wyświetla zaktualizowaną listę pozycji słownika oraz komunikat potwierdzający pomyślne wykonanie operacji.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Edytowanie pozycji słownika</strong></p>
<ol type="1">
<li><p>Administrator wybiera pozycję przeznaczoną do edycji.</p></li>
<li><p>System wyświetla formularz zawierający aktualne dane.</p></li>
<li><p>Administrator modyfikuje wybrane informacje i zatwierdza zmiany.</p></li>
<li><p>System weryfikuje poprawność danych oraz dopuszczalność modyfikacji.</p></li>
<li><p>System zapisuje zmodyfikowane dane i wyświetla komunikat potwierdzający wykonanie operacji.</p></li>
</ol>
<p><strong>A2 – Usuwanie pozycji słownika</strong></p>
<ol type="1">
<li><p>Administrator wybiera pozycję przeznaczoną do usunięcia.</p></li>
<li><p>System sprawdza, czy wybrana pozycja jest wykorzystywana przez inne rekordy w bazie danych.</p></li>
<li><p>Jeżeli pozycja nie posiada powiązań, system wyświetla prośbę o potwierdzenie usunięcia.</p></li>
<li><p>Administrator potwierdza wykonanie operacji.</p></li>
<li><p>System ponownie weryfikuje możliwość usunięcia pozycji.</p></li>
<li><p>System usuwa pozycję i aktualizuje listę danych słownikowych.</p></li>
</ol>
<p><strong>A3 – Przeglądanie danych słownikowych</strong></p>
<p>Administrator przegląda dane wybranego słownika bez wprowadzania zmian.</p>
<p><strong>A4 – Anulowanie operacji</strong></p>
<p>Administrator rezygnuje z wykonania operacji przed jej zatwierdzeniem. Dotychczasowe dane pozostają niezmienione.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Nieprawidłowe dane</strong></p>
<p>System wyświetla odpowiednie komunikaty walidacyjne i umożliwia poprawienie wprowadzonych danych.</p>
<p><strong>E2 – Naruszenie unikalności danych</strong></p>
<p>System wykrywa naruszenie ograniczeń unikalności obowiązujących w wybranym słowniku i uniemożliwia zapisanie danych.</p>
<p><strong>E3 – Pozycja słownika jest wykorzystywana przez inne rekordy</strong></p>
<p>System informuje administratora o braku możliwości usunięcia pozycji ze względu na istniejące powiązania.</p>
<p><strong>E4 – Niedozwolona modyfikacja danych słownikowych</strong></p>
<p>System wykrywa, że wprowadzona zmiana narusza obowiązujące reguły biznesowe, i uniemożliwia jej zapisanie.</p>
<p><strong>E5 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do zarządzania danymi słownikowymi i przerywa operację.</p>
<p><strong>E6 – Pozycja słownika jest niedostępna</strong></p>
<p>System informuje administratora, że wybrana pozycja nie istnieje lub została wcześniej usunięta.</p>
<p><strong>E7 – Błąd systemu</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. W przypadku niepowodzenia zapisu lub usuwania danych dotychczasowe dane pozostają niezmienione.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Administrator uzyskuje możliwość centralnego zarządzania danymi słownikowymi, zapewniając ujednolicenie, spójność oraz poprawność informacji wykorzystywanych podczas tworzenia, edytowania i przeglądania sylabusów.</td>
</tr>
</tbody>
</table>