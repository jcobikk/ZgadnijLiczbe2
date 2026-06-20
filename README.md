# Zgadnij Liczbę 2! (Guess the Number 2)

Gra konsolowa napisana w pełni obiektowo w języku C# (.NET). Projekt stanowi rozbudowany sequel terminalowej gry z podstaw programowania, przeniesiony na zasady programowania obiektowego (OOP).

## 🚀 Główne funkcjonalności projektu

1. **Architektura Obiektowa (OOP):** Logika programu została podzielona na niezależne klasy (każda w osobnym pliku źródłowym):
   - `Program` – punkt wejścia aplikacji.
   - `MenuGlowne` – kontrola przepływu ekranów i interfejsu.
   - `Rozgrywka` – pętla gry, losowanie liczb i sprawdzanie strzałów.
   - `Ustawienia` – model przechowujący konfigurację programu.
   - `Wynik` – model pojedynczego rekordu gracza.
   - `HallOfFame` – zarządzanie tabelą wyników.
2. **Pełna Odporność na Błędy (Wandaloodporność):** Program posiada zaawansowaną walidację danych wejściowych. Zastosowanie metody `int.TryParse()` chroni aplikację przed zawieszeniem (crash) w momencie wpisania przez użytkownika liter lub znaków specjalnych zamiast oczekiwanych liczb.
3. **Dwujęzyczność (PL / EN):** Dynamiczna zmiana języka interfejsu w menu ustawień, wpływająca na całą grę.
4. **Sortowanie Wielokryteriowe (Top 5):** Tabela rekordów sortowana algorytmem bąbelkowym (`Bubble Sort`). Wyniki porządkowane są według liczby prób, a w przypadku remisu – według czasu gry.
5. **Nowa Gra Plus (NG+):** Specjalny tryb, w którym komputer przelosowuje ukrytą liczbę co zmienny, losowy interwał prób (6, 7 lub 8 strzałów). Wpisy z tego trybu wyróżniane są w tabeli kolorem cyjanowym.
6. **Tryb Zakładu:** Możliwość zdefiniowania limitu prób przed rozpoczęciem rozgrywki standardowej. Przekroczenie limitu skutkuje przegraną.
7. **Pomiar czasu:** Wykorzystanie systemowego licznika o wysokiej precyzji `System.Diagnostics.Stopwatch`.

---

## 📂 Struktura projektu po kompilacji

Projekt został przygotowany i wydany w wersji produkcyjnej za pomocą narzędzi deweloperskich .NET CLI. Całość ostatecznej kompilacji znajduje się w katalogu:
`GuessTheNumber2/bin/Release/net10.0/win-x64/publish/`

W folderze produkcyjnym (`publish`) znajdują się wyłącznie pliki niezbędne użytkownikowi końcowemu:
* **`GuessTheNumber2.exe`** – Główny plik wykonywalny gry (wersja dla systemu Windows 64-bit).
* **Pliki konfiguracyjne (`.json` / manifesty)** – Pliki środowiskowe niezbędne do prawidłowego zainicjalizowania aplikacji przez system operacyjny.

---

## 🛠️ Instrukcja uruchomienia

Aplikacja jest w pełni przenośna (portable). Aby uruchomić grę:
1. Skopiuj lub wypakuj zawartość folderu `publish` w dowolne miejsce na dysku.
2. Uruchom plik **`GuessTheNumber2.exe`** poprzez dwukrotne kliknięcie.

W przypadku chęci ręcznej rekompilacji projektu ze źródeł, należy użyć komendy:
dotnet publish -c Release -r win-x64 --self-contained false