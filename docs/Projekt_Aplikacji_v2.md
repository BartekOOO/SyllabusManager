# Projekt i implementacja systemu zarządzania sylabusami akademickimi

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
  - [FieldsOfStudy](#fieldsofstudy)
  - [Subjects](#subjects)
  - [Syllabuses](#syllabuses)
  - [LearningOutcomes](#learningoutcomes)
  - [SyllabusClasses](#syllabusclasses)
  - [SyllabusWorkloads](#syllabusworkloads)
- [Typy wyliczeniowe](#typy-wyliczeniowe)
  - [UserRole](#userrole)
  - [DegreeLevel](#degreelevel)
  - [StudyProfile](#studyprofile)
  - [StudyMode](#studymode)
  - [SyllabusStatus](#syllabusstatus)
  - [LearningOutcomeCategory](#learningoutcomecategory)
  - [ClassType](#classtype)
- [Relacje pomiędzy tabelami](#relacje-pomiędzy-tabelami)
- [Przypadki użycia](#przypadki-użycia)
  - [UC-01 – Logowanie do systemu](#uc-01--logowanie-do-systemu)
  - [UC-02 – Wylogowanie z systemu](#uc-02--wylogowanie-z-systemu)
  - [UC-03 – Zmiana własnego hasła](#uc-03--zmiana-własnego-hasła)
  - [UC-04 – Przeglądanie sylabusów](#uc-04--przeglądanie-sylabusów)
  - [UC-05 – Eksportowanie sylabusa do formatu PDF](#uc-05--eksportowanie-sylabusa-do-formatu-pdf)
  - [UC-06 – Tworzenie sylabusa](#uc-06--tworzenie-sylabusa)
  - [UC-07 – Edytowanie sylabusa](#uc-07--edytowanie-sylabusa)
  - [UC-08 – Publikowanie sylabusa](#uc-08--publikowanie-sylabusa)
  - [UC-09 – Usuwanie sylabusa](#uc-09--usuwanie-sylabusa)
  - [UC-10 – Archiwizowanie sylabusa](#uc-10--archiwizowanie-sylabusa)
  - [UC-11 – Tworzenie i przeglądanie kont użytkowników](#uc-11--tworzenie-i-przeglądanie-kont-użytkowników)
  - [UC-12 – Zarządzanie przedmiotami akademickimi](#uc-12--zarządzanie-przedmiotami-akademickimi)

## Cel i opis projektu

Celem projektu jest zaprojektowanie oraz implementacja aplikacji internetowej wspomagającej proces zarządzania sylabusami akademickimi, przeznaczonej dla studentów, nauczycieli akademickich oraz administratorów systemu.

Projektowany system ma umożliwiać centralizację informacji dotyczących przedmiotów realizowanych w ramach programów studiów, usprawniając proces tworzenia, aktualizowania, przechowywania oraz udostępniania sylabusów.

Istotnym założeniem projektu jest ograniczenie rozproszenia dokumentacji dydaktycznej, ujednolicenie sposobu jej prezentacji oraz usprawnienie przepływu informacji pomiędzy nauczycielami akademickimi a studentami. Aplikacja ma stanowić narzędzie wspomagające nauczycieli akademickich w przygotowywaniu i zarządzaniu dokumentacją dydaktyczną, zapewniając jednocześnie studentom przejrzysty dostęp do aktualnych informacji dotyczących realizowanych przedmiotów, w szczególności ich zakresu tematycznego, efektów uczenia się, wymagań wstępnych oraz warunków zaliczenia.

System zostanie zaimplementowany z wykorzystaniem architektury klient–serwer, zakładającej rozdzielenie warstwy frontendowej i backendowej na niezależne aplikacje komunikujące się za pośrednictwem interfejsu API. Warstwa frontendowa będzie odpowiedzialna za interakcję z użytkownikiem oraz prezentację danych, natomiast warstwa backendowa, zaimplementowana w języku C#, za realizację logiki biznesowej, przetwarzanie żądań, kontrolę dostępu oraz komunikację z bazą danych. Przyjęte rozwiązanie ma usprawnić równoległą pracę zespołu projektowego oraz ułatwić implementację, testowanie, utrzymanie i dalszą rozbudowę systemu.

## Wymagania funkcjonalne

System powinien umożliwiać:

- Logowanie i wylogowywanie użytkowników.
- Tworzenie kont użytkowników przez administratora systemu wraz z przypisywaniem im odpowiednich ról.
- Przeglądanie listy użytkowników przez administratora systemu.
- Zmianę własnego hasła przez użytkownika systemu.
- Dostęp do funkcjonalności i zasobów systemu zgodnie z przypisanymi rolami oraz posiadanymi uprawnieniami.
- Dodawanie, edytowanie, usuwanie oraz przeglądanie przedmiotów akademickich przez administratora systemu.
- Przeglądanie listy opublikowanych sylabusów.
- Wyświetlanie szczegółowych informacji zawartych w sylabusach.
- Wyszukiwanie sylabusów według nazwy lub kodu przedmiotu.
- Filtrowanie sylabusów według kierunku, poziomu, profilu i formy studiów, semestru oraz roku akademickiego.
- Sortowanie sylabusów według wybranych kryteriów.
- Przeglądanie archiwalnych sylabusów.
- Tworzenie sylabusów przez nauczycieli akademickich na podstawie ujednoliconej struktury dokumentu.
- Edytowanie sylabusów przez ich autorów oraz administratorów systemu.
- Dodawanie, edytowanie i usuwanie efektów uczenia się wraz z przypisanymi kodami kierunkowymi oraz metodami ich weryfikacji.
- Określanie rodzajów zajęć dydaktycznych wraz z liczbą godzin oraz treściami programowymi, z uwzględnieniem formy studiów.
- Automatyczne przypisywanie autorów sylabusów jako koordynatorów przedmiotów.
- Wprowadzanie informacji dotyczących osób prowadzących zajęcia dydaktyczne.
- Wprowadzanie bilansu nakładu pracy studenta z uwzględnieniem formy studiów.
- Automatyczne obliczanie sumarycznej liczby godzin wynikającej z bilansu nakładu pracy studenta.
- Określanie liczby punktów ECTS przypisanych do przedmiotu.
- Zapisywanie i przeglądanie wersji roboczych sylabusów oraz kontynuowanie pracy nad nimi.
- Usuwanie sylabusów znajdujących się w wersji roboczej przez ich autorów oraz administratorów systemu z zachowaniem integralności powiązanych danych.
- Wyświetlanie podglądu sylabusa przed jego opublikowaniem.
- Weryfikowanie kompletności danych przed opublikowaniem sylabusa.
- Publikowanie sylabusów i udostępnianie ich studentom.
- Archiwizowanie nieaktualnych sylabusów.
- Eksportowanie sylabusów do formatu PDF.
- Rejestrowanie daty utworzenia oraz ostatniej modyfikacji sylabusa.
- Identyfikowanie autorów sylabusów oraz osób dokonujących ich ostatniej modyfikacji.
- Zapobieganie tworzeniu zduplikowanych sylabusów dla tego samego przedmiotu i kontekstu programu studiów.

## Wymagania niefunkcjonalne

System powinien zapewniać:

- Intuicyjny, przejrzysty i spójny wizualnie interfejs użytkownika, zapewniający czytelną i logiczną nawigację pomiędzy poszczególnymi modułami aplikacji.
- Responsywność interfejsu użytkownika, zapewniającą prawidłowe wyświetlanie i funkcjonowanie na ekranach o różnych rozmiarach.
- Odpowiedni kontrast kolorystyczny pomiędzy tekstem a pozostałymi elementami interfejsu.
- Możliwość obsługi podstawowych funkcjonalności aplikacji za pomocą klawiatury.
- Kompatybilność z aktualnymi wersjami popularnych przeglądarek internetowych.
- Ochronę danych przed nieautoryzowanym dostępem, modyfikacją oraz usunięciem.
- Bezpieczną komunikację sieciową z wykorzystaniem protokołu HTTPS.
- Bezpieczne przechowywanie haseł użytkowników z wykorzystaniem odpowiednich mechanizmów kryptograficznych.
- Walidację danych wejściowych po stronie serwera.
- Spójność, poprawność oraz integralność przechowywanych danych.
- Ochronę przed przypadkową utratą danych podczas wykonywania operacji.
- Prawidłową obsługę błędów oraz sytuacji wyjątkowych.
- Wyświetlanie czytelnych i zrozumiałych komunikatów informacyjnych, walidacyjnych oraz komunikatów o błędach.
- Przejrzystą, uporządkowaną i modularną strukturę kodu źródłowego z zachowaniem separacji odpowiedzialności pomiędzy poszczególnymi komponentami aplikacji.
- Możliwość dalszej rozbudowy i modyfikacji systemu bez konieczności przebudowy całej aplikacji.

## Technologie i narzędzia programistyczne

- **Architektura systemu:** architektura klient–serwer z rozdzieleniem warstwy frontendowej i backendowej na niezależne aplikacje.
- **Backend:** platforma .NET oraz framework ASP.NET Core Web API, z wykorzystaniem języka programowania C#.
- **Frontend:** niezależna aplikacja internetowa komunikująca się z warstwą backendową za pośrednictwem interfejsu API.
- **Baza danych:** Microsoft SQL Server.
- **Warstwa dostępu do danych:** Entity Framework Core.
- **Komunikacja:** interfejs REST API wykorzystujący protokół HTTP/HTTPS oraz format wymiany danych JSON.
- **Uwierzytelnianie i autoryzacja:** ASP.NET Core Identity.
- **Dokumentacja i manualne testowanie interfejsu API:** specyfikacja OpenAPI oraz narzędzie Swagger UI.
- **System kontroli wersji:** Git.
- **Platforma repozytorium kodu źródłowego:** GitHub.
- **Środowisko programistyczne:** Microsoft Visual Studio.

## Przepływ działania aplikacji

**Schemat przepływu aplikacji** – zostanie uzupełniony na kolejnym etapie prac projektowych.

Aplikacja została zaprojektowana z wykorzystaniem architektury klient–serwer, zakładającej rozdzielenie warstwy frontendowej i backendowej na niezależne aplikacje.

Warstwa frontendowa odpowiada za prezentację danych, obsługę interakcji z użytkownikiem oraz przekazywanie żądań do warstwy backendowej za pośrednictwem interfejsu REST API. Komunikacja pomiędzy aplikacjami odbywa się z wykorzystaniem protokołu HTTP/HTTPS oraz formatu wymiany danych JSON.

Żądania kierowane do warstwy backendowej są obsługiwane przez odpowiednie kontrolery API, które koordynują wykonywanie operacji, weryfikację uprawnień użytkowników, walidację danych oraz ich przetwarzanie zgodnie z przyjętą logiką biznesową.

Dane są pobierane z bazy Microsoft SQL Server lub w niej modyfikowane za pośrednictwem Entity Framework Core, w zależności od rodzaju wykonywanej operacji. Po zakończeniu przetwarzania żądania warstwa backendowa zwraca odpowiedź zawierającą odpowiedni kod statusu HTTP oraz, w zależności od rodzaju operacji, dane lub informacje dotyczące jej rezultatu.

Warstwa frontendowa przetwarza otrzymaną odpowiedź, aktualizuje interfejs użytkownika oraz wyświetla odpowiednie dane lub komunikaty.

Dostęp do bazy danych oraz realizacja logiki biznesowej odbywają się wyłącznie po stronie warstwy backendowej.

## Wstępny projekt bazy danych

**Schemat bazy danych** – zostanie uzupełniony na kolejnym etapie prac projektowych.

### Users

Tabela przechowuje dane użytkowników systemu, informacje niezbędne do ich uwierzytelniania oraz przypisane im role.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator użytkownika. |
| FirstName | NVARCHAR(100) | NOT NULL | Imię użytkownika. |
| LastName | NVARCHAR(100) | NOT NULL | Nazwisko użytkownika. |
| Email | NVARCHAR(255) | NOT NULL, UNIQUE | Adres e-mail wykorzystywany podczas logowania. |
| PasswordHash | NVARCHAR(500) | NOT NULL | Skrót kryptograficzny hasła użytkownika (hash). |
| Role | INT | NOT NULL, CHECK (Role IN (0, 1, 2)) | Rola użytkownika określona przez enum UserRole. |

### FieldsOfStudy

Tabela przechowuje informacje dotyczące kierunków studiów dostępnych w systemie.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator kierunku studiów. |
| Name | NVARCHAR(150) | NOT NULL, UNIQUE | Unikalna nazwa kierunku studiów. |

### Subjects

Tabela przechowuje podstawowe informacje dotyczące przedmiotów akademickich, ich unikalne kody oraz nazwy w języku polskim i angielskim.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator przedmiotu. |
| Code | NVARCHAR(30) | NOT NULL, UNIQUE | Unikalny kod przedmiotu akademickiego. |
| NamePl | NVARCHAR(200) | NOT NULL | Nazwa przedmiotu w języku polskim. |
| NameEn | NVARCHAR(200) | NOT NULL | Nazwa przedmiotu w języku angielskim. |

### Syllabuses

Tabela przechowuje informacje dotyczące sylabusów przedmiotów akademickich, ich kontekstu dydaktycznego, treści merytorycznych, statusu oraz informacji dotyczących utworzenia i ostatniej modyfikacji.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator sylabusa. |
| SubjectId | INT | FK, NOT NULL | Identyfikator przedmiotu akademickiego, odnoszący się do pola Id w tabeli Subjects. |
| FieldOfStudyId | INT | FK, NOT NULL | Identyfikator kierunku studiów, odnoszący się do pola Id w tabeli FieldsOfStudy. |
| OrganizationalUnit | NVARCHAR(200) | NOT NULL | Nazwa jednostki organizacyjnej odpowiedzialnej za realizację przedmiotu. |
| TeachingLanguage | NVARCHAR(100) | NOT NULL | Język prowadzenia zajęć dydaktycznych. |
| DegreeLevel | INT | NOT NULL, CHECK (DegreeLevel IN (0, 1, 2)) | Poziom studiów określony przez enum DegreeLevel. |
| StudyProfile | INT | NOT NULL, CHECK (StudyProfile IN (0, 1)) | Profil studiów określony przez enum StudyProfile. |
| AcademicYear | NVARCHAR(9) | NOT NULL | Rok akademicki, którego dotyczy sylabus, np. 2026/2027. |
| Semester | INT | NOT NULL, CHECK (Semester \> 0) | Numer semestru, w którym realizowany jest przedmiot. |
| EctsCredits | DECIMAL(4,1) | NOT NULL, CHECK (EctsCredits \>= 0) | Liczba punktów ECTS przypisanych do przedmiotu. |
| IsElective | BIT | NOT NULL | Określa, czy przedmiot jest fakultatywny. Wartość 1 oznacza przedmiot fakultatywny, natomiast wartość 0 oznacza przedmiot obowiązkowy. |
| InstructorsDescription | NVARCHAR(MAX) | NULL | Informacje opisowe dotyczące osób prowadzących zajęcia dydaktyczne. |
| Objectives | NVARCHAR(MAX) | NULL | Założenia i cele przedmiotu. |
| Prerequisites | NVARCHAR(MAX) | NULL | Wymagania wstępne dotyczące wiedzy, umiejętności i kompetencji niezbędnych do realizacji przedmiotu. |
| TeachingMethods | NVARCHAR(MAX) | NULL | Opis metod dydaktycznych stosowanych podczas realizacji przedmiotu. |
| AssessmentRules | NVARCHAR(MAX) | NULL | Warunki zaliczenia przedmiotu, kryteria oceniania oraz zasady zaliczeń poprawkowych. |
| BasicLiterature | NVARCHAR(MAX) | NULL | Wykaz literatury podstawowej. |
| AdditionalLiterature | NVARCHAR(MAX) | NULL | Wykaz literatury uzupełniającej. |
| Remarks | NVARCHAR(MAX) | NULL | Dodatkowe uwagi i informacje dotyczące realizacji przedmiotu. |
| Status | INT | NOT NULL, DEFAULT 0, CHECK (Status IN (0, 1, 2)) | Status sylabusa określony przez enum SyllabusStatus. |
| CreatedByUserId | INT | FK, NOT NULL | Identyfikator autora sylabusa, będącego jednocześnie koordynatorem przedmiotu, odnoszący się do pola Id w tabeli Users. |
| UpdatedByUserId | INT | FK, NULL | Identyfikator użytkownika, który dokonał ostatniej modyfikacji sylabusa, odnoszący się do pola Id w tabeli Users. |
| CreatedAt | DATETIME2 | NOT NULL | Data i czas utworzenia sylabusa. |
| UpdatedAt | DATETIME2 | NULL | Data i czas ostatniej modyfikacji sylabusa. |

UNIQUE (SubjectId, FieldOfStudyId, DegreeLevel, StudyProfile, AcademicYear, Semester)

Ograniczenie zapobiega tworzeniu zduplikowanych sylabusów dla tego samego przedmiotu w ramach identycznego kontekstu dydaktycznego.

### LearningOutcomes

Tabela przechowuje efekty uczenia się przypisane do poszczególnych sylabusów, ich symbole, kategorie, opisy, powiązane kody kierunkowych efektów uczenia się oraz metody ich weryfikacji.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator efektu uczenia się. |
| SyllabusId | INT | FK, NOT NULL | Identyfikator sylabusa, odnoszący się do pola Id w tabeli Syllabuses. |
| Symbol | NVARCHAR(20) | NOT NULL | Symbol efektu uczenia się, np. W_01, U_01, K_01. |
| Category | INT | NOT NULL, CHECK (Category IN (0, 1, 2)) | Kategoria efektu uczenia się określona przez enum LearningOutcomeCategory. |
| Description | NVARCHAR(MAX) | NOT NULL | Opis efektu uczenia się. |
| ProgramOutcomeCodes | NVARCHAR(200) | NOT NULL | Kody kierunkowych efektów uczenia się powiązanych z danym efektem uczenia się. |
| VerificationMethod | NVARCHAR(MAX) | NULL | Opis metod weryfikacji efektu uczenia się. |

UNIQUE (SyllabusId, Symbol)

Złożone ograniczenie unikalności zapewnia unikalność symboli przedmiotowych efektów uczenia się w obrębie danego sylabusa.

### SyllabusClasses

Tabela przechowuje informacje dotyczące zajęć dydaktycznych realizowanych w ramach poszczególnych sylabusów, z uwzględnieniem rodzaju zajęć, formy studiów, liczby godzin oraz treści programowych.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator zajęć dydaktycznych. |
| SyllabusId | INT | FK, NOT NULL | Identyfikator sylabusa, odnoszący się do pola Id w tabeli Syllabuses. |
| ClassType | INT | NOT NULL, CHECK (ClassType IN (0, 1, 2, 3, 4, 5, 6)) | Rodzaj zajęć dydaktycznych określony przez enum ClassType. |
| StudyMode | INT | NOT NULL, CHECK (StudyMode IN (0, 1)) | Forma studiów określona przez enum StudyMode. |
| Hours | INT | NOT NULL, CHECK (Hours \> 0) | Liczba godzin zajęć dydaktycznych. |
| Topics | NVARCHAR(MAX) | NULL | Treści programowe realizowane w ramach danego rodzaju zajęć dydaktycznych. |

UNIQUE (SyllabusId, ClassType, StudyMode)

Ograniczenie unikalności zapobiega wielokrotnemu przypisywaniu tego samego rodzaju zajęć dydaktycznych do jednego sylabusa w ramach tej samej formy studiów.

### SyllabusWorkloads

Tabela przechowuje informacje dotyczące nakładu pracy studenta związanego z aktywnościami innymi niż zajęcia dydaktyczne, z uwzględnieniem formy studiów oraz liczby godzin przeznaczonych na realizację poszczególnych aktywności.

| **Nazwa pola** | **Typ danych** | **Ograniczenia** | **Opis** |
|---|---|---|---|
| Id | INT | PK, IDENTITY | Unikalny identyfikator pozycji bilansu nakładu pracy studenta. |
| SyllabusId | INT | FK, NOT NULL | Identyfikator sylabusa, odnoszący się do pola Id w tabeli Syllabuses. |
| StudyMode | INT | NOT NULL, CHECK (StudyMode IN (0, 1)) | Forma studiów określona przez enum StudyMode. |
| Activity | NVARCHAR(300) | NOT NULL | Nazwa aktywności studenta uwzględnianej w bilansie nakładu pracy, z wyłączeniem zajęć dydaktycznych przechowywanych w tabeli SyllabusClasses. |
| Hours | INT | NOT NULL, CHECK (Hours \> 0) | Liczba godzin przeznaczonych na realizację danej aktywności. |

UNIQUE (SyllabusId, StudyMode, Activity)

Ograniczenie unikalności zapobiega wielokrotnemu wprowadzaniu aktywności o tej samej nazwie w obrębie jednego sylabusa i tej samej formy studiów.

**Przewidywane rodzaje aktywności:** przygotowanie do zajęć, przygotowanie do egzaminu, realizacja projektu, samodzielna nauka, konsultacje z nauczycielem akademickim, studiowanie literatury.

Całkowity nakład pracy studenta obliczany jest oddzielnie dla każdej formy studiów jako suma godzin zajęć dydaktycznych przechowywanych w tabeli SyllabusClasses oraz godzin pozostałych aktywności przechowywanych w tabeli SyllabusWorkloads.

## Typy wyliczeniowe

W projektowanym systemie typy wyliczeniowe zostaną wykorzystane do reprezentowania zamkniętych zbiorów wartości. W kodzie źródłowym aplikacji zostaną zdefiniowane jako typy enum języka C#, natomiast w bazie danych ich wartości będą przechowywane jako liczby całkowite (INT). Poprawność przechowywanych wartości będzie zapewniana poprzez ograniczenia CHECK oraz mechanizmy walidacji po stronie serwera aplikacji.

### UserRole

Typ wyliczeniowy określający rolę użytkownika w systemie, na podstawie której przyznawane są odpowiednie uprawnienia do funkcjonalności i zasobów aplikacji.

| **Wartość** | **Nazwa** | **Znaczenie** |
|---|---|---|
| 0 | Student | Student |
| 1 | Teacher | Nauczyciel akademicki |
| 2 | Administrator | Administrator |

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

Typ wyliczeniowy określający formę studiów, wykorzystywany podczas definiowania zajęć dydaktycznych oraz bilansu nakładu pracy studenta.

| **Wartość** | **Nazwa** | **Znaczenie** |
|---|---|---|
| 0 | FullTime | Studia stacjonarne |
| 1 | PartTime | Studia niestacjonarne |

### SyllabusStatus

Typ wyliczeniowy określający aktualny status sylabusa w systemie.

| **Wartość** | **Nazwa** | **Znaczenie** |
|---|---|---|
| 0 | Draft | Wersja robocza |
| 1 | Published | Sylabus opublikowany |
| 2 | Archived | Sylabus zarchiwizowany |

### LearningOutcomeCategory

Typ wyliczeniowy określający kategorię efektu uczenia się przypisanego do sylabusa.

| **Wartość** | **Nazwa** | **Znaczenie** |
|---|---|---|
| 0 | Knowledge | Wiedza |
| 1 | Skills | Umiejętności |
| 2 | SocialCompetences | Kompetencje społeczne |

### ClassType

Typ wyliczeniowy określający rodzaj zajęć dydaktycznych realizowanych w ramach przedmiotu akademickiego.

| **Wartość** | **Nazwa** | **Znaczenie** |
|---|---|---|
| 0 | Lecture | Wykład |
| 1 | PracticalClasses | Ćwiczenia |
| 2 | Laboratory | Laboratorium |
| 3 | Project | Zajęcia projektowe |
| 4 | Seminar | Seminarium |
| 5 | Workshop | Warsztaty |
| 6 | Internship | Praktyka zawodowa |

## Relacje pomiędzy tabelami

| **Tabela nadrzędna** | **Tabela podrzędna** | **Klucz obcy** | **Typ relacji** |
|---|---|---|---|
| Subjects | Syllabuses | SubjectId | 1:N |
| FieldsOfStudy | Syllabuses | FieldOfStudyId | 1:N |
| Users | Syllabuses | CreatedByUserId | 1:N |
| Users | Syllabuses | UpdatedByUserId | 1:N |
| Syllabuses | LearningOutcomes | SyllabusId | 1:N |
| Syllabuses | SyllabusClasses | SyllabusId | 1:N |
| Syllabuses | SyllabusWorkloads | SyllabusId | 1:N |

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
<td>Student, nauczyciel akademicki, administrator</td>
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
<td>Student, nauczyciel akademicki, administrator</td>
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

### UC-03 – Zmiana własnego hasła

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
<td>Zmiana własnego hasła</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Student, nauczyciel akademicki, administrator</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Średni</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia użytkownikowi samodzielną zmianę hasła wykorzystywanego podczas logowania do systemu.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję zmiany hasła.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td>Użytkownik jest zalogowany do systemu.</td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Hasło użytkownika zostało zmienione.</p></li>
<li><p>Nowe hasło zostało bezpiecznie zapisane w postaci skrótu kryptograficznego.</p></li>
<li><p>Pozostałe dane użytkownika nie zostały zmodyfikowane.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera opcję zmiany hasła.</p></li>
<li><p>System wyświetla formularz zmiany hasła.</p></li>
<li><p>Użytkownik wprowadza aktualne hasło, nowe hasło oraz jego potwierdzenie.</p></li>
<li><p>Użytkownik zatwierdza formularz.</p></li>
<li><p>System weryfikuje poprawność aktualnego hasła.</p></li>
<li><p>System weryfikuje poprawność nowego hasła oraz zgodność jego potwierdzenia.</p></li>
<li><p>System generuje skrót kryptograficzny nowego hasła i zapisuje go w bazie danych.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślną zmianę hasła.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Anulowanie operacji</strong></p>
<p>Użytkownik rezygnuje ze zmiany hasła przed zatwierdzeniem formularza. Dotychczasowe hasło pozostaje niezmienione.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Nieprawidłowe aktualne hasło</strong></p>
<p>System wyświetla odpowiedni komunikat i nie dokonuje zmiany hasła.</p>
<p><strong>E2 – Nieprawidłowe nowe hasło</strong></p>
<p>System informuje użytkownika o niespełnieniu wymagań dotyczących hasła lub niezgodności jego potwierdzenia i umożliwia poprawienie danych.</p>
<p><strong>E3 – Błąd systemu</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. Dotychczasowe hasło pozostaje niezmienione.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Użytkownik zmienia własne hasło bez konieczności angażowania administratora systemu.</td>
</tr>
</tbody>
</table>

### UC-04 – Przeglądanie sylabusów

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
<td>Przeglądanie sylabusów</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Student, nauczyciel akademicki, administrator</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia użytkownikowi przeglądanie sylabusów zgodnie z posiadanymi uprawnieniami, ich wyszukiwanie, filtrowanie i sortowanie, a także wyświetlanie szczegółowych informacji dotyczących wybranego sylabusa.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję przeglądania sylabusów.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td>Użytkownik jest zalogowany do systemu.</td>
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
<li><p>System weryfikuje uprawnienia użytkownika i pobiera szczegółowe informacje dotyczące wybranego sylabusa.</p></li>
<li><p>System wyświetla treść sylabusa.</p></li>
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
<li><p>Użytkownik może wyszukiwać, filtrować i sortować sylabusy oraz wyświetlać ich szczegółową treść.</p></li>
<li><p>Zarchiwizowane sylabusy pozostają dostępne wyłącznie do odczytu.</p></li>
</ol>
<p><strong>A3 – Przeglądanie wersji roboczych</strong></p>
<ol type="1">
<li><p>Nauczyciel akademicki lub administrator wybiera opcję przeglądania wersji roboczych sylabusów.</p></li>
<li><p>System wyświetla nauczycielowi akademickiemu wyłącznie utworzone przez niego wersje robocze, natomiast administratorowi wszystkie wersje robocze.</p></li>
<li><p>Użytkownik wybiera interesujący go sylabus.</p></li>
<li><p>System wyświetla aktualną treść wybranego sylabusa.</p></li>
</ol>
<p><strong>A4 – Brak wyników wyszukiwania</strong></p>
<ol type="1">
<li><p>System nie znajduje sylabusów spełniających określone kryteria.</p></li>
<li><p>System wyświetla komunikat informujący o braku wyników.</p></li>
<li><p>Użytkownik może zmodyfikować lub wyczyścić zastosowane kryteria.</p></li>
</ol>
<p><strong>A5 – Powrót do listy sylabusów</strong></p>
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
<td>Użytkownik uzyskuje dostęp do informacji dotyczących interesujących go przedmiotów akademickich oraz treści ich sylabusów zgodnie z posiadanymi uprawnieniami.</td>
</tr>
</tbody>
</table>

### UC-05 – Eksportowanie sylabusa do formatu PDF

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
<td>Eksportowanie sylabusa do formatu PDF</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Student, nauczyciel akademicki, administrator</td>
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
<li><p>Wybrany sylabus posiada status opublikowanego lub zarchiwizowanego.</p></li>
<li><p>Użytkownik posiada uprawnienia do przeglądania wybranego sylabusa.</p></li>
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
<li><p>System weryfikuje uprawnienia użytkownika oraz status sylabusa.</p></li>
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
<p><strong>E2 – Brak uprawnień lub nieodpowiedni status sylabusa</strong></p>
<p>System informuje użytkownika o braku możliwości eksportowania wybranego sylabusa i przerywa operację.</p>
<p><strong>E3 – Błąd generowania dokumentu</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji generowania dokumentu PDF oraz umożliwia ponowienie próby.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Użytkownik otrzymuje dokument PDF zawierający treść wybranego sylabusa, umożliwiający jego przeglądanie poza aplikacją, przechowywanie oraz drukowanie.</td>
</tr>
</tbody>
</table>

### UC-06 – Tworzenie sylabusa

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
<td>Tworzenie sylabusa</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Nauczyciel akademicki</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia nauczycielowi akademickiemu utworzenie nowego sylabusa na podstawie ujednoliconej struktury dokumentu oraz zapisanie go w postaci wersji roboczej.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Nauczyciel akademicki wybiera opcję utworzenia nowego sylabusa.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu jako nauczyciel akademicki.</p></li>
<li><p>W systemie znajdują się dane przedmiotów akademickich oraz kierunków studiów niezbędne do utworzenia sylabusa.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Nowy sylabus został zapisany w bazie danych ze statusem wersji roboczej.</p></li>
<li><p>System zarejestrował identyfikator autora oraz datę utworzenia sylabusa.</p></li>
<li><p>Autor sylabusa został automatycznie określony jako koordynator przedmiotu.</p></li>
<li><p>Utworzony sylabus jest dostępny do dalszej edycji przez jego autora oraz administratora systemu.</p></li>
<li><p>Sylabus nie został udostępniony studentom.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Nauczyciel akademicki wybiera opcję utworzenia nowego sylabusa.</p></li>
<li><p>System wyświetla formularz tworzenia sylabusa.</p></li>
<li><p>Nauczyciel akademicki wybiera przedmiot oraz kierunek studiów, a następnie określa poziom, profil studiów, rok akademicki oraz semestr.</p></li>
<li><p>Nauczyciel akademicki uzupełnia pozostałe podstawowe informacje dotyczące sylabusa, w tym jednostkę organizacyjną, język prowadzenia zajęć, charakter przedmiotu oraz liczbę punktów ECTS.</p></li>
<li><p>Nauczyciel akademicki wprowadza informacje dotyczące osób prowadzących zajęcia oraz treści merytoryczne sylabusa.</p></li>
<li><p>Nauczyciel akademicki wprowadza efekty uczenia się wraz z przypisanymi kodami kierunkowymi oraz metodami ich weryfikacji.</p></li>
<li><p>Nauczyciel akademicki określa rodzaje zajęć dydaktycznych, liczbę godzin oraz treści programowe z uwzględnieniem formy studiów.</p></li>
<li><p>Nauczyciel akademicki uzupełnia informacje dotyczące pozostałych aktywności uwzględnianych w bilansie nakładu pracy studenta.</p></li>
<li><p>System automatycznie oblicza całkowity nakład pracy studenta oddzielnie dla każdej formy studiów.</p></li>
<li><p>Nauczyciel akademicki wybiera opcję zapisania sylabusa.</p></li>
<li><p>System weryfikuje poprawność wprowadzonych danych, uwzględniając możliwość zapisania niekompletnego sylabusa w wersji roboczej.</p></li>
<li><p>System sprawdza, czy sylabus dla tego samego przedmiotu i kontekstu programu studiów nie istnieje już w bazie danych.</p></li>
<li><p>System zapisuje sylabus wraz z powiązanymi danymi, nadaje mu status wersji roboczej oraz rejestruje jego autora i datę utworzenia.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne utworzenie sylabusa.</p></li>
<li><p>System przekierowuje nauczyciela akademickiego do widoku edycji utworzonego sylabusa.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Zapisanie niekompletnego sylabusa</strong></p>
<p>Nauczyciel akademicki wprowadza wyłącznie informacje wymagane do utworzenia wersji roboczej. System zapisuje sylabus, umożliwiając późniejsze uzupełnienie brakujących treści.</p>
<p><strong>A2 – Anulowanie operacji</strong></p>
<p>Nauczyciel akademicki rezygnuje z tworzenia sylabusa przed jego zapisaniem. System nie zapisuje wprowadzonych danych.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Brak wymaganych danych lub nieprawidłowe dane</strong></p>
<p>System wyświetla odpowiednie komunikaty walidacyjne, zachowuje wprowadzone informacje w formularzu i umożliwia ich poprawienie.</p>
<p><strong>E2 – Sylabus już istnieje</strong></p>
<p>System informuje nauczyciela akademickiego o istnieniu sylabusa dla tego samego przedmiotu i kontekstu programu studiów oraz uniemożliwia utworzenie duplikatu.</p>
<p><strong>E3 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do utworzenia sylabusa i przerywa operację.</p>
<p><strong>E4 – Błąd zapisu danych</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. Dane nie zostają częściowo zapisane w bazie danych, a nauczyciel akademicki może ponowić próbę.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Nauczyciel akademicki tworzy nowy sylabus w postaci wersji roboczej, który może być następnie uzupełniany, modyfikowany oraz przygotowywany do opublikowania.</td>
</tr>
</tbody>
</table>

### UC-07 – Edytowanie sylabusa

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
<td>Edytowanie sylabusa</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Nauczyciel akademicki, administrator</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia uprawnionemu użytkownikowi modyfikowanie informacji zawartych w istniejącym sylabusie oraz zapisywanie wprowadzonych zmian.</td>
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
<li><p>Użytkownik jest autorem sylabusa lub administratorem systemu.</p></li>
<li><p>Sylabus posiada status wersji roboczej lub opublikowanego.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Zmodyfikowane dane sylabusa zostały zapisane w bazie danych.</p></li>
<li><p>System zarejestrował datę ostatniej modyfikacji oraz identyfikator użytkownika, który jej dokonał.</p></li>
<li><p>Autor sylabusa oraz data jego utworzenia pozostały niezmienione.</p></li>
<li><p>Status sylabusa pozostał niezmieniony.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera sylabus przeznaczony do edycji.</p></li>
<li><p>Użytkownik wybiera opcję edycji sylabusa.</p></li>
<li><p>System weryfikuje uprawnienia użytkownika oraz aktualny status sylabusa.</p></li>
<li><p>System pobiera aktualne dane sylabusa i wyświetla formularz edycji.</p></li>
<li><p>Użytkownik modyfikuje wybrane informacje dotyczące sylabusa.</p></li>
<li><p>Użytkownik dodaje, edytuje lub usuwa wybrane efekty uczenia się, pozycje zajęć dydaktycznych oraz pozycje bilansu nakładu pracy studenta.</p></li>
<li><p>System aktualizuje całkowity nakład pracy studenta oddzielnie dla każdej formy studiów.</p></li>
<li><p>Użytkownik zatwierdza wprowadzone zmiany.</p></li>
<li><p>System ponownie weryfikuje uprawnienia użytkownika, status sylabusa oraz poprawność wprowadzonych danych.</p></li>
<li><p>System sprawdza, czy wprowadzone zmiany nie powodują powstania zduplikowanego sylabusa.</p></li>
<li><p>System zapisuje zmodyfikowane dane sylabusa wraz z powiązanymi informacjami oraz rejestruje datę i autora ostatniej modyfikacji.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne zapisanie zmian.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Edytowanie wersji roboczej</strong></p>
<p>Użytkownik uzupełnia lub modyfikuje dane sylabusa znajdującego się w wersji roboczej. System umożliwia zapisanie niekompletnego sylabusa, pod warunkiem spełnienia wymagań dotyczących zapisu wersji roboczej.</p>
<p><strong>A2 – Edytowanie opublikowanego sylabusa</strong></p>
<ol type="1">
<li><p>Użytkownik modyfikuje dane opublikowanego sylabusa.</p></li>
<li><p>System dodatkowo weryfikuje kompletność danych wymaganą dla opublikowanego sylabusa.</p></li>
<li><p>System zapisuje zmiany bez tworzenia odrębnej wersji dokumentu.</p></li>
<li><p>Zaktualizowana treść sylabusa pozostaje dostępna dla studentów.</p></li>
</ol>
<p><strong>A3 – Wyświetlenie podglądu sylabusa</strong></p>
<p>Użytkownik zapisuje wprowadzone zmiany i wybiera opcję podglądu sylabusa. System wyświetla aktualną treść dokumentu w ujednoliconej postaci.</p>
<p><strong>A4 – Anulowanie operacji</strong></p>
<p>Użytkownik rezygnuje z edycji przed zapisaniem zmian. Dane sylabusa przechowywane w bazie danych pozostają niezmienione.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Brak wymaganych danych lub nieprawidłowe dane</strong></p>
<p>System wyświetla odpowiednie komunikaty walidacyjne i umożliwia poprawienie wprowadzonych informacji.</p>
<p><strong>E2 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do edycji wybranego sylabusa i przerywa operację.</p>
<p><strong>E3 – Sylabus jest zarchiwizowany</strong></p>
<p>System informuje użytkownika, że zarchiwizowany sylabus nie może być edytowany, i nie zapisuje zmian.</p>
<p><strong>E4 – Powstanie duplikatu sylabusa</strong></p>
<p>System informuje użytkownika o istnieniu innego sylabusa dla tego samego przedmiotu i kontekstu programu studiów oraz uniemożliwia zapisanie zmian.</p>
<p><strong>E5 – Sylabus jest niedostępny</strong></p>
<p>System informuje użytkownika o braku możliwości edycji sylabusa, który nie istnieje już w bazie danych.</p>
<p><strong>E6 – Błąd zapisu danych</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. Zmiany nie zostają częściowo zapisane w bazie danych, a użytkownik może ponowić próbę.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Uprawniony użytkownik aktualizuje treść istniejącego sylabusa z zachowaniem integralności powiązanych danych oraz informacji dotyczących ostatniej modyfikacji.</td>
</tr>
</tbody>
</table>

### UC-08 – Publikowanie sylabusa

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
<td>Publikowanie sylabusa</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Nauczyciel akademicki, administrator</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia uprawnionemu użytkownikowi opublikowanie kompletnego sylabusa oraz udostępnienie jego treści studentom.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Użytkownik wybiera opcję publikowania wybranego sylabusa.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td><ul>
<li><p>Użytkownik jest zalogowany do systemu.</p></li>
<li><p>Wybrany sylabus istnieje w bazie danych.</p></li>
<li><p>Użytkownik jest autorem sylabusa lub administratorem systemu.</p></li>
<li><p>Sylabus posiada status wersji roboczej.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Sylabus posiada status opublikowanego.</p></li>
<li><p>Sylabus został udostępniony studentom oraz pozostałym uprawnionym użytkownikom.</p></li>
<li><p>System zarejestrował datę ostatniej modyfikacji oraz identyfikator użytkownika, który dokonał publikacji.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera sylabus znajdujący się w wersji roboczej.</p></li>
<li><p>Użytkownik wybiera opcję publikowania sylabusa.</p></li>
<li><p>System weryfikuje uprawnienia użytkownika oraz aktualny status sylabusa.</p></li>
<li><p>System weryfikuje poprawność oraz kompletność danych zawartych w sylabusie.</p></li>
<li><p>System wyświetla podgląd sylabusa oraz umożliwia potwierdzenie publikacji.</p></li>
<li><p>Użytkownik zapoznaje się z treścią sylabusa i potwierdza publikację.</p></li>
<li><p>System ponownie weryfikuje uprawnienia użytkownika, status oraz kompletność danych sylabusa.</p></li>
<li><p>System zmienia status sylabusa z wersji roboczej na opublikowany oraz rejestruje datę i autora ostatniej modyfikacji.</p></li>
<li><p>System udostępnia opublikowany sylabus studentom oraz pozostałym uprawnionym użytkownikom.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślną publikację sylabusa.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Powrót do edycji sylabusa</strong></p>
<p>Po zapoznaniu się z podglądem sylabusa użytkownik rezygnuje z publikacji i powraca do edycji dokumentu. Sylabus zachowuje status wersji roboczej.</p>
<p><strong>A2 – Anulowanie operacji</strong></p>
<p>Użytkownik rezygnuje z publikowania sylabusa przed potwierdzeniem operacji. Status sylabusa pozostaje niezmieniony.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Niekompletne lub nieprawidłowe dane sylabusa</strong></p>
<p>System informuje użytkownika o brakujących lub nieprawidłowych danych oraz umożliwia powrót do edycji sylabusa. Sylabus zachowuje status wersji roboczej.</p>
<p><strong>E2 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do publikowania wybranego sylabusa i przerywa operację.</p>
<p><strong>E3 – Nieodpowiedni status sylabusa</strong></p>
<p>System informuje użytkownika, że publikowanie jest możliwe wyłącznie w przypadku sylabusów znajdujących się w wersji roboczej.</p>
<p><strong>E4 – Sylabus jest niedostępny</strong></p>
<p>System informuje użytkownika o braku możliwości publikacji sylabusa, który nie istnieje już w bazie danych.</p>
<p><strong>E5 – Błąd systemu</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. W przypadku nieudanego zapisu status sylabusa pozostaje niezmieniony.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Sylabus zostaje opublikowany i udostępniony studentom bez konieczności przeprowadzania dodatkowego procesu zatwierdzania.</td>
</tr>
</tbody>
</table>

### UC-09 – Usuwanie sylabusa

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
<td>Usuwanie sylabusa</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Nauczyciel akademicki, administrator</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Średni</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia uprawnionemu użytkownikowi trwałe usunięcie sylabusa znajdującego się w wersji roboczej wraz z powiązanymi danymi.</td>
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
<li><p>Użytkownik jest autorem sylabusa lub administratorem systemu.</p></li>
<li><p>Sylabus posiada status wersji roboczej.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Sylabus został trwale usunięty z bazy danych.</p></li>
<li><p>Powiązane z sylabusem efekty uczenia się, pozycje zajęć dydaktycznych oraz pozycje bilansu nakładu pracy studenta zostały usunięte.</p></li>
<li><p>Integralność pozostałych danych została zachowana.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera sylabus znajdujący się w wersji roboczej.</p></li>
<li><p>Użytkownik wybiera opcję usunięcia sylabusa.</p></li>
<li><p>System weryfikuje uprawnienia użytkownika oraz aktualny status sylabusa.</p></li>
<li><p>System wyświetla komunikat informujący o trwałym charakterze operacji oraz konieczności jej potwierdzenia.</p></li>
<li><p>Użytkownik potwierdza usunięcie sylabusa.</p></li>
<li><p>System ponownie weryfikuje uprawnienia użytkownika oraz aktualny status sylabusa.</p></li>
<li><p>System usuwa sylabus wraz z powiązanymi danymi, zachowując integralność bazy danych.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne usunięcie sylabusa.</p></li>
<li><p>System przekierowuje użytkownika do zaktualizowanej listy sylabusów.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Anulowanie operacji</strong></p>
<p>Użytkownik rezygnuje z usunięcia sylabusa przed potwierdzeniem operacji. Sylabus oraz wszystkie powiązane z nim dane pozostają niezmienione.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do usunięcia wybranego sylabusa i przerywa operację.</p>
<p><strong>E2 – Nieodpowiedni status sylabusa</strong></p>
<p>System informuje użytkownika, że usuwanie jest możliwe wyłącznie w przypadku sylabusów znajdujących się w wersji roboczej. Opublikowane oraz zarchiwizowane sylabusy nie mogą zostać usunięte.</p>
<p><strong>E3 – Sylabus jest niedostępny</strong></p>
<p>System informuje użytkownika, że wybrany sylabus nie istnieje już w bazie danych, oraz aktualizuje listę sylabusów.</p>
<p><strong>E4 – Błąd usuwania danych</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. Dane sylabusa nie zostają częściowo usunięte, a użytkownik może ponowić próbę.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Wybrany sylabus znajdujący się w wersji roboczej zostaje trwale usunięty z systemu wraz z powiązanymi danymi, bez możliwości jego przywrócenia.</td>
</tr>
</tbody>
</table>

### UC-10 – Archiwizowanie sylabusa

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
<td>Archiwizowanie sylabusa</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Nauczyciel akademicki, administrator</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Średni</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia uprawnionemu użytkownikowi archiwizowanie nieaktualnego sylabusa z zachowaniem jego treści oraz możliwości późniejszego przeglądania.</td>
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
<li><p>Użytkownik jest autorem sylabusa lub administratorem systemu.</p></li>
<li><p>Sylabus posiada status opublikowanego.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>Sylabus posiada status zarchiwizowanego.</p></li>
<li><p>Sylabus nie jest już wyświetlany na liście opublikowanych sylabusów.</p></li>
<li><p>Treść sylabusa oraz powiązane z nim dane zostały zachowane.</p></li>
<li><p>Sylabus pozostaje dostępny do przeglądania oraz eksportowania do formatu PDF.</p></li>
<li><p>System zarejestrował datę ostatniej modyfikacji oraz identyfikator użytkownika, który dokonał archiwizacji.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Użytkownik wybiera opublikowany sylabus przeznaczony do archiwizacji.</p></li>
<li><p>Użytkownik wybiera opcję archiwizowania sylabusa.</p></li>
<li><p>System weryfikuje uprawnienia użytkownika oraz aktualny status sylabusa.</p></li>
<li><p>System wyświetla komunikat informujący o skutkach archiwizacji, w szczególności o braku możliwości późniejszej edycji oraz przywrócenia sylabusa do wcześniejszego statusu.</p></li>
<li><p>Użytkownik potwierdza archiwizację sylabusa.</p></li>
<li><p>System ponownie weryfikuje uprawnienia użytkownika oraz aktualny status sylabusa.</p></li>
<li><p>System zmienia status sylabusa z opublikowanego na zarchiwizowany oraz rejestruje datę i autora ostatniej modyfikacji.</p></li>
<li><p>System udostępnia sylabus na liście archiwalnych sylabusów.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślną archiwizację sylabusa.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Anulowanie operacji</strong></p>
<p>Użytkownik rezygnuje z archiwizacji sylabusa przed potwierdzeniem operacji. Sylabus zachowuje status opublikowanego i pozostaje dostępny na liście opublikowanych sylabusów.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do archiwizowania wybranego sylabusa i przerywa operację.</p>
<p><strong>E2 – Nieodpowiedni status sylabusa</strong></p>
<p>System informuje użytkownika, że archiwizowanie jest możliwe wyłącznie w przypadku opublikowanych sylabusów.</p>
<p><strong>E3 – Sylabus jest niedostępny</strong></p>
<p>System informuje użytkownika o braku możliwości archiwizacji sylabusa, który nie istnieje w bazie danych.</p>
<p><strong>E4 – Błąd systemu</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji. W przypadku nieudanego zapisu status sylabusa pozostaje niezmieniony.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Sylabus zostaje zarchiwizowany i pozostaje dostępny wyłącznie do odczytu oraz eksportowania do formatu PDF, bez możliwości jego edycji, usunięcia lub przywrócenia do wcześniejszego statusu.</td>
</tr>
</tbody>
</table>

### UC-11 – Tworzenie i przeglądanie kont użytkowników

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
<td>Tworzenie i przeglądanie kont użytkowników</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Administrator</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia administratorowi systemu tworzenie kont użytkowników wraz z przypisywaniem im odpowiednich ról oraz przeglądanie listy istniejących kont.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Administrator wybiera opcję zarządzania użytkownikami systemu.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td>Użytkownik jest zalogowany do systemu jako administrator.</td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>System wyświetlił listę istniejących kont użytkowników.</p></li>
<li><p>W przypadku utworzenia nowego konta dane użytkownika oraz przypisana mu rola zostały zapisane w bazie danych.</p></li>
<li><p>Hasło nowego użytkownika zostało bezpiecznie zapisane w postaci skrótu kryptograficznego.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Administrator wybiera opcję zarządzania użytkownikami systemu.</p></li>
<li><p>System weryfikuje uprawnienia administratora i wyświetla listę istniejących kont użytkowników.</p></li>
<li><p>Administrator wybiera opcję utworzenia nowego konta.</p></li>
<li><p>System wyświetla formularz tworzenia konta użytkownika.</p></li>
<li><p>Administrator wprowadza imię, nazwisko, adres e-mail, hasło początkowe oraz jego potwierdzenie.</p></li>
<li><p>Administrator wybiera rolę przypisywaną nowemu użytkownikowi.</p></li>
<li><p>Administrator zatwierdza formularz.</p></li>
<li><p>System weryfikuje uprawnienia administratora oraz poprawność wprowadzonych danych.</p></li>
<li><p>System sprawdza, czy podany adres e-mail nie jest przypisany do istniejącego konta.</p></li>
<li><p>System generuje skrót kryptograficzny hasła i zapisuje dane nowego użytkownika wraz z przypisaną rolą w bazie danych.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne utworzenie konta.</p></li>
<li><p>System aktualizuje listę użytkowników.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Przeglądanie listy użytkowników</strong></p>
<p>Administrator przegląda listę istniejących kont użytkowników, zawierającą imiona, nazwiska, adresy e-mail oraz przypisane role. System nie udostępnia haseł ani ich skrótów kryptograficznych.</p>
<p><strong>A2 – Anulowanie operacji</strong></p>
<p>Administrator rezygnuje z tworzenia konta przed zatwierdzeniem formularza. System nie zapisuje wprowadzonych danych.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Brak wymaganych danych lub nieprawidłowe dane</strong></p>
<p>System wyświetla odpowiednie komunikaty walidacyjne i umożliwia poprawienie wprowadzonych informacji.</p>
<p><strong>E2 – Adres e-mail jest już wykorzystywany</strong></p>
<p>System informuje administratora, że podany adres e-mail jest przypisany do istniejącego konta, i uniemożliwia utworzenie duplikatu.</p>
<p><strong>E3 – Nieprawidłowe hasło</strong></p>
<p>System informuje administratora o niespełnieniu wymagań dotyczących hasła lub niezgodności jego potwierdzenia i umożliwia poprawienie danych.</p>
<p><strong>E4 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do tworzenia lub przeglądania kont użytkowników i przerywa operację.</p>
<p><strong>E5 – Błąd systemu</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji oraz umożliwia ponowienie próby.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Administrator uzyskuje możliwość przeglądania istniejących kont oraz tworzenia nowych kont użytkowników, umożliwiających dostęp do systemu zgodnie z przypisanymi rolami.</td>
</tr>
</tbody>
</table>

### UC-12 – Zarządzanie przedmiotami akademickimi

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
<td>Zarządzanie przedmiotami akademickimi</td>
</tr>
<tr>
<td><strong>Aktor główny</strong></td>
<td>Administrator</td>
</tr>
<tr>
<td><strong>Priorytet</strong></td>
<td>Wysoki</td>
</tr>
<tr>
<td><strong>Krótki opis</strong></td>
<td>Przypadek użycia umożliwia administratorowi systemu dodawanie, edytowanie, usuwanie oraz przeglądanie przedmiotów akademickich wykorzystywanych podczas tworzenia sylabusów.</td>
</tr>
<tr>
<td><strong>Wyzwalacz</strong></td>
<td>Administrator wybiera opcję zarządzania przedmiotami akademickimi.</td>
</tr>
<tr>
<td><strong>Warunki początkowe</strong></td>
<td>Użytkownik jest zalogowany do systemu jako administrator.</td>
</tr>
<tr>
<td><strong>Warunki końcowe</strong></td>
<td><ul>
<li><p>System wyświetlił listę przedmiotów akademickich.</p></li>
<li><p>W przypadku dodania, edycji lub usunięcia przedmiotu odpowiednie zmiany zostały zapisane w bazie danych.</p></li>
<li><p>Integralność danych oraz unikalność kodów przedmiotów zostały zachowane.</p></li>
</ul></td>
</tr>
<tr>
<td><strong>Scenariusz główny</strong></td>
<td><ol type="1">
<li><p>Administrator wybiera opcję zarządzania przedmiotami akademickimi.</p></li>
<li><p>System weryfikuje uprawnienia administratora i wyświetla listę istniejących przedmiotów.</p></li>
<li><p>Administrator wybiera opcję dodania nowego przedmiotu akademickiego.</p></li>
<li><p>System wyświetla formularz dodawania przedmiotu.</p></li>
<li><p>Administrator wprowadza kod przedmiotu oraz jego nazwę w języku polskim i angielskim.</p></li>
<li><p>Administrator zatwierdza formularz.</p></li>
<li><p>System weryfikuje uprawnienia administratora oraz poprawność wprowadzonych danych.</p></li>
<li><p>System sprawdza unikalność kodu przedmiotu.</p></li>
<li><p>System zapisuje nowy przedmiot akademicki w bazie danych.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne dodanie przedmiotu.</p></li>
<li><p>System aktualizuje listę przedmiotów akademickich.</p></li>
</ol></td>
</tr>
<tr>
<td><strong>Scenariusz alternatywny</strong></td>
<td><p><strong>A1 – Edytowanie przedmiotu akademickiego</strong></p>
<ol type="1">
<li><p>Administrator wybiera istniejący przedmiot akademicki.</p></li>
<li><p>Administrator wybiera opcję edycji przedmiotu.</p></li>
<li><p>System wyświetla formularz zawierający aktualne dane przedmiotu.</p></li>
<li><p>Administrator modyfikuje wybrane dane i zatwierdza formularz.</p></li>
<li><p>System weryfikuje uprawnienia administratora, poprawność danych oraz unikalność kodu przedmiotu.</p></li>
<li><p>System zapisuje zmodyfikowane dane w bazie danych.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślną aktualizację danych przedmiotu.</p></li>
</ol>
<p><strong>A2 – Usuwanie przedmiotu akademickiego</strong></p>
<ol type="1">
<li><p>Administrator wybiera przedmiot przeznaczony do usunięcia.</p></li>
<li><p>Administrator wybiera opcję usunięcia przedmiotu.</p></li>
<li><p>System sprawdza, czy z wybranym przedmiotem nie są powiązane żadne sylabusy.</p></li>
<li><p>System wyświetla komunikat informujący o konieczności potwierdzenia operacji.</p></li>
<li><p>Administrator potwierdza usunięcie przedmiotu.</p></li>
<li><p>System ponownie weryfikuje uprawnienia administratora oraz brak powiązanych sylabusów.</p></li>
<li><p>System usuwa przedmiot z bazy danych.</p></li>
<li><p>System wyświetla komunikat potwierdzający pomyślne usunięcie przedmiotu i aktualizuje listę przedmiotów akademickich.</p></li>
</ol>
<p><strong>A3 – Przeglądanie przedmiotów akademickich</strong></p>
<p>Administrator przegląda listę istniejących przedmiotów akademickich wraz z ich kodami oraz nazwami w języku polskim i angielskim, bez modyfikowania danych.</p>
<p><strong>A4 – Anulowanie operacji</strong></p>
<p>Administrator rezygnuje z dodawania, edytowania lub usuwania przedmiotu przed zatwierdzeniem operacji. Dane przechowywane w bazie danych pozostają niezmienione.</p></td>
</tr>
<tr>
<td><strong>Wyjątki</strong></td>
<td><p><strong>E1 – Brak wymaganych danych lub nieprawidłowe dane</strong></p>
<p>System wyświetla odpowiednie komunikaty walidacyjne i umożliwia poprawienie wprowadzonych informacji.</p>
<p><strong>E2 – Kod przedmiotu jest już wykorzystywany</strong></p>
<p>System informuje administratora o istnieniu innego przedmiotu o podanym kodzie i uniemożliwia zapisanie danych.</p>
<p><strong>E3 – Przedmiot posiada powiązane sylabusy</strong></p>
<p>System informuje administratora, że wybrany przedmiot nie może zostać usunięty ze względu na istniejące powiązania z sylabusami.</p>
<p><strong>E4 – Brak uprawnień</strong></p>
<p>System informuje użytkownika o braku uprawnień do zarządzania przedmiotami akademickimi i przerywa operację.</p>
<p><strong>E5 – Przedmiot jest niedostępny</strong></p>
<p>System informuje administratora, że wybrany przedmiot nie istnieje już w bazie danych, oraz aktualizuje listę przedmiotów akademickich.</p>
<p><strong>E6 – Błąd systemu</strong></p>
<p>System wyświetla komunikat informujący o niepowodzeniu operacji oraz umożliwia ponowienie próby.</p></td>
</tr>
<tr>
<td><strong>Rezultat</strong></td>
<td>Administrator uzyskuje możliwość zarządzania przedmiotami akademickimi wykorzystywanymi podczas tworzenia sylabusów, z zachowaniem spójności oraz integralności przechowywanych danych.</td>
</tr>
</tbody>
</table>