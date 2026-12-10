# Minutnik (Moduł 3a — Zadanie 3.1)

Aplikacja desktopowa w **Avalonia UI** (`.NET 9.0`), zbudowana zgodnie z siedmioma zasadami z lekcji **3a — Budowa 1: co model naprawdę dostaje** oraz rozszerzona własną ręką o listę historii ukończonych cykli (`HistoryList`).

## Spełnione zasady

1. **Praca 25 minut, przerwa 5 minut** — obie długości można zmienić bezpośrednio w oknie aplikacji.
2. **Dwa przyciski:** jeden wspólny `Start` / `Pauza`, drugi `Reset`.
3. **Widoczny licznik skończonych cykli** umieszczony obok zegara.
4. **Automatyczny start przerwy** — po zakończeniu odliczania czasu pracy od razu uruchamia się odliczanie przerwy.
5. **Format czasu `mm:ss`** (np. `25:00`, `05:00`).
6. **Interfejs po polsku, nazwy w kodzie po angielsku**, cała logika w `MainWindow.axaml.cs` na bazie `DispatcherTimer`.
7. **Brak dodatkowych bibliotek** poza domyślnym szablonem `avalonia.app`.
8. **Własną ręką — historia cykli:** lista `List<string> _history` oraz kontrolka `<ListBox Name="HistoryList" />` pokazująca godzinę ukończenia każdego cyklu (`HH:mm — cykl N`).

---

## Cztery liczby z lekcji (tokeny i limity modelu)

- **Data pomiaru i sprawdzenia dokumentacji:** `2026-12-10`
- **Narzędzie do pomiaru tokenów:** [The Tokenizer Playground (Hugging Face — Xenova)](https://huggingface.co/spaces/Xenova/the-tokenizer-playground), tokenizer `gpt-4` (`cl100k_base`; dodatkowo podano `o200k_base`).

### 1. Pierwsza wiadomość po polsku — liczba tokenów

Tekst wiadomości (`461` znaków):

> Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.

- **Wynik (PL):** **`163` tokeny** w `gpt-4` / `cl100k_base` (~`2,83` znaku na token; w kodowaniu `o200k_base`: `146` tokenów).

### 2. Pierwsza wiadomość po angielsku — liczba tokenów

Tekst wiadomości (`480` znaków):

> Build a timer in this Avalonia project. It should count down 25 minutes of work, then 5 minutes of break, and count completed cycles. Both durations must be editable in the window. One start/pause button, a second reset button. Time displayed as mm:ss, cycle counter visible next to it. After work ends, the break must start automatically. Polish UI, English names in code, no additional libraries. All logic directly in MainWindow.axaml.cs, without separate intermediate classes.

- **Wynik (EN):** **`100` tokenów** w `gpt-4` / `cl100k_base` (`4,80` znaku na token; w kodowaniu `o200k_base`: `101` tokenów).

*(Mimo że wersja polska ma mniej znaków niż angielska — 461 wobec 480 — rozpada się na ponad półtora raza więcej tokenów).*

### 3 i 4. Okno kontekstu i maksymalna długość odpowiedzi modelu

- **Narzędzie / środowisko:** Google Antigravity
- **Model:** **Gemini 4 Carbon**
- **Okno kontekstu (Context window):** **`1 048 576` tokenów (`1M`)** — wspólne okno obejmujące wejście, tokeny myślenia i odpowiedź.
- **Maksymalna długość odpowiedzi (Max output):** **`65 536` tokenów (`64K`)** domyślnie dla wywołań synchronicznych (strumieniowych; `32 768` bez strumieniowania), z możliwością zwiększenia do **`1 048 576` tokenów (`1M`)** w trybie *long decode*.
- **Źródła w dokumentacji producenta (sprawdzone `2026-12-10`):**
  - [Understand and count tokens — Context window (Google Gemini API Docs)](https://ai.google.dev/gemini-api/docs/tokens#context-window)
  - [Gemini thinking — Token limits and `max_output_tokens` (Google Gemini API Docs)](https://ai.google.dev/gemini-api/docs/thinking#token-limits)

---

## Wynik próby: wpisanie `25,5` oraz `25.5` w pole długości

Aplikacja odczytuje wartości z pól `TextBox` za pomocą `double.TryParse(text.Trim(), out double minutes)` bez wymuszania kultury niezależnej, więc korzysta z bieżących ustawień regionalnych systemu Windows (`CultureInfo.CurrentCulture`, na tym komputerze `pl-PL`, gdzie separatorem dziesiętnym jest przecinek `,`):

1. **Wpisanie `25,5`:**
   - `double.TryParse` zwraca `true` i odczytuje wartość jako `25,5` minuty (`1530` sekund).
   - Zegar w oknie od razu zmienia wskazanie na **`25:30`** (25 minut i 30 sekund), komunikat błędu nie pojawia się, a po kliknięciu **Start** minutnik normalnie odlicza od `25:30` w dół (`25:29`, `25:28`, ...).
2. **Wpisanie `25.5`:**
   - `double.TryParse` w kulturze `pl-PL` zwraca `false`, ponieważ kropka `.` nie jest rozpoznawana jako separator dziesiętny.
   - W oknie pojawia się czerwony komunikat walidacji: `Nieprawidłowa długość pracy — podaj dodatnią liczbę minut (np. 25 lub 25,5).`
   - Zegar zatrzymany przed startem nie przyjmuje błędnej wartości, a kliknięcie **Start** nie uruchamia odliczania do czasu poprawienia wpisu.

---

## Uruchomienie

```powershell
dotnet run
```
