# Minutnik (Zadanie 3.1)

Aplikacja desktopowa Avalonia (.NET 10) odmierzająca cykle pracy i przerwy według siedmiu zasad z lekcji 3a oraz z historią ukończonych cykli dopisaną własną ręką (`HistoryList`).

## Pomiary z lekcji (tokeny i limity modelu)

Data pomiaru: `2026-11-26`

- **Pierwsza wiadomość do agenta (PL, 461 znaków):**
  > Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.
  - **Liczba tokenów (PL):** `146` tokenów (narzędzie: `js-tiktoken`, kodowanie `o200k_base`) / `163` tokeny (`cl100k_base`).
- **Pierwsza wiadomość do agenta (EN, 480 znaków):**
  > Build a timer in this Avalonia project. It should count down 25 minutes of work, then 5 minutes of break, and count completed cycles. Both durations must be editable in the window. One start/pause button, a second reset button. Time displayed as mm:ss, cycle counter visible next to it. After work ends, the break must start automatically. Polish UI, English names in code, no additional libraries. All logic directly in MainWindow.axaml.cs, without separate intermediate classes.
  - **Liczba tokenów (EN):** `101` tokenów (narzędzie: `js-tiktoken`, kodowanie `o200k_base`) / `100` tokenów (`cl100k_base`).
- **Model używany podczas budowy:** `Gemini 4 Hydrogen` (`gemini-4-hydrogen`)
  - **Okno kontekstu (Context window):** `1M tokenów` (`1 000 000`)
  - **Maksymalna długość odpowiedzi (Max output):** `64K / 1M tokenów`
  - **Źródło:** [Gemini API — Models](https://ai.google.dev/gemini-api/docs/models) (sprawdzone `2026-11-26`)

## Próba wpisania `25,5` i `25.5` w pole długości

W aplikacji długość pracy i przerwy jest parsowana za pomocą `int.TryParse(..., NumberStyles.Integer, CultureInfo.CurrentCulture, out ...)` jako całkowita liczba minut większa od zera:

- **Wpisanie `25,5`:** `int.TryParse` zwraca `false` (przecinek nie jest częścią liczby całkowitej). Minutnik nie uruchamia się i wyświetla komunikat walidacji: `Podaj poprawną całkowitą liczbę minut pracy (> 0).`
- **Wpisanie `25.5`:** `int.TryParse` również zwraca `false` (kropka nie jest częścią liczby całkowitej). Minutnik nie uruchamia się i wyświetla ten sam komunikat walidacji: `Podaj poprawną całkowitą liczbę minut pracy (> 0).`
