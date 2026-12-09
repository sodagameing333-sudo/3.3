Prosta aplikacja okienkowa w Avalonia (.NET) do przeglądania i uzupełniania własnego katalogu pozycji z pliku `dane/pozycje.txt` (format `tytuł;rok;ocena`).

## Uruchomienie

Z głównego katalogu repozytorium:

```powershell
dotnet run --project katalog
```

## Eksperyment z `AGENTS.md` (świeże sesje)

- Liczba reguł złamanych przy pierwszym sprawdzeniu świeżą sesją (2. ekran — szczegóły pozycji): `[UZUPEŁNIJ PO 2. EKRANIE]`
- Liczba reguł złamanych przy ostatnim sprawdzeniu świeżą sesją (3. ekran — formularz dodawania, po poprawieniu `AGENTS.md`): `[UZUPEŁNIJ PO 3. EKRANIE]`

## Zasady projektu w moim narzędziu (Google Antigravity)

- **Czy narzędzie czyta `AGENTS.md`:** Tak, obsługuje `AGENTS.md` bezpośrednio.
- **Jak nazywają się pliki z zasadami projektu:** `AGENTS.md`, `GEMINI.md` oraz pliki w `.agents/rules/*.md` (i `.agents/rules.json`).
- **Gdzie muszą leżeć:** W katalogu projektu lub w dowolnym katalogu nadrzędnym aż do głównego katalogu repozytorium (zawierającego `.git`) — system przechodzi od bieżącego katalogu roboczego w górę do korzenia repozytorium i automatycznie ładuje napotkane pliki reguł (dodatkowo globalne reguły mogą leżeć w `~/.gemini/config/`).
- **Źródło (dokumentacja):** https://antigravity.google/docs/rules
- **Data sprawdzenia:** 2026-12-09
