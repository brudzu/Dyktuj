# Dyktuj

[English guide](README.en.md) · [GPLv3](LICENSE)

Naciśnij **Ctrl+Alt+Spacja**, podyktuj tekst po polsku lub angielsku i naciśnij skrót ponownie. Dyktuj skopiuje tekst do schowka i wklei go w aktywne pole. Nagranie przetwarza lokalnie na karcie NVIDIA za pomocą Faster Whisper.

<p>
  <img src="docs/general.png" width="360" alt="Ustawienia mikrofonu, skrótu i automatycznego wklejania">
  <img src="docs/model.png" width="360" alt="Wybór modelu, języka, czasu zwalniania pamięci GPU i słownictwa">
</p>

## Instalacja ze źródeł

Potrzebujesz Windows x64, mikrofonu, karty NVIDIA z obsługą CUDA i FP16 oraz [SDK .NET 10 x64](https://dotnet.microsoft.com/download/dotnet/10.0) z pakietem .NET 10 Desktop Runtime. Transkrypcja wymaga lokalnego modelu Faster Whisper w formacie CTranslate2.

1. Pobierz i rozpakuj repozytorium lub sklonuj je przez Git. Otwórz PowerShell w folderze z plikiem `Install.ps1`.
2. Uruchom poniższe polecenia. Instalator kompiluje aplikację, pobiera zależności i dodaje skrót w menu Start. Wymaga internetu i około 2,2 GiB miejsca na środowisko Pythona i biblioteki CUDA. Nie trzeba instalować Pythona osobno.

   ~~~powershell
   .\Install.ps1
   .\app\Dyktuj.exe --settings
   ~~~

3. W zakładce **Transkrypcja** wybierz model i kliknij **Zapisz**. Jeśli masz już zgodny model w pamięci podręcznej Buzza, aplikacja powinna go wykryć. W przeciwnym razie pobierz osobno kompletny model CTranslate2 i użyj **Wybierz folder**. Wskaż katalog zawierający m.in. `model.bin`, `config.json` i `tokenizer.json`. Instalator nie pobiera modeli. Pliki `.pt` nie są obsługiwane.

Dyktuj wyszukuje modele w podfolderach `%LOCALAPPDATA%\Dyktuj\Modele` oraz `%LOCALAPPDATA%\Buzz\Buzz\Cache\models`. Preferuje Large-v3-turbo. Jeśli korzystasz z modelu Buzza, usunięcie go w Buzzie wpłynie też na Dyktuj.

## Pierwsze użycie

1. W menu Start wpisz **Dyktuj** albo uruchom **app\Dyktuj.exe**. Ikona pojawi się obok zegara, czasem pod strzałką ukrytych ikon.
2. Ustaw kursor w polu tekstowym i naciśnij **Ctrl+Alt+Spacja**. Czerwona nakładka pokazuje czas i poziom mikrofonu.
3. Naciśnij skrót ponownie. Mikrofon się wyłączy, a nakładka pokaże **Transkrypcja w toku…**. Gdy tekst trafi do schowka, przez dwie sekundy zobaczysz potwierdzenie. Możesz od razu zacząć kolejne nagranie. Przy włączonym automatycznym wklejaniu Dyktuj wysyła **Ctrl+V** do aktywnego pola. Nie naciska Enter.
4. Kliknij ikonę prawym przyciskiem, aby anulować, ponownie skopiować tekst, wstrzymać działanie lub wybrać **Zakończ**. Dwuklik albo ponowne uruchomienie EXE otwiera ustawienia.

<p>
  <img src="docs/recording.png" width="224" alt="Nagrywanie z licznikiem czasu i poziomem dźwięku">
  <img src="docs/working.png" width="224" alt="Transkrypcja w toku">
  <img src="docs/copied.png" width="224" alt="Gotowe. Skopiowano do schowka">
</p>

Zielona ikona oznacza gotowość z wyłączonym mikrofonem, szara oznacza wstrzymanie, a pomarańczowa błąd. W razie problemu otwórz **Szczegóły błędu** z menu ikony.

Po zmianie aktywnego okna podczas transkrypcji, nawet po powrocie, wklej ręcznie przez **Ctrl+V**. Dyktuj sprawdza też fokus kontrolki Windows. Pola na jednej stronie przeglądarki mogą mieć ten sam identyfikator kontrolki. W aplikacjach z uprawnieniami administratora lub nietypową obsługą skrótów użyj trybu kopiowania. W ustawieniach wyłącz wówczas **Wklejaj automatycznie**.

## Ustawienia i prywatność

- W zakładce **Ogólne** wybierz **Język interfejsu** → **Polski** lub **English**. Okno pokaże podgląd od razu. Po zapisaniu ustawień menu i nakładka zmienią język bez ponownego uruchamiania programu.
- **Transkrypcja → Język dyktowania** określa język, w którym mówisz. Jest niezależny od języka interfejsu. Dyktuj zapisuje tekst w języku nagrania.
- Domyślnie wybrany jest C922, jeśli jest dostępny. W przeciwnym razie używany jest domyślny mikrofon Windows. W razie problemu sprawdź w Windows dostęp aplikacji klasycznych do mikrofonu.
- W zakładce **Transkrypcja** wybierz model i czas utrzymywania go w VRAM. Domyślna minuta liczy się od zakończenia transkrypcji. Dla Unreal Engine można wybrać **Od razu**. Wstrzymanie zwalnia model i skrót.
- W polu **Słownictwo i kontekst** wpisz np. „W Unreal Engine używam Control Rig, Blueprint, Sequencera i retargetingu animacji”. Pole jest domyślnie puste.
- Nagranie PCM mono 16 kHz zajmuje ok. 1,9 MB na minutę. Nie ma ustawionego limitu czasu. Obowiązują ograniczenia WAV, wolnego miejsca i RAM przy przetwarzaniu całego pliku.
- W katalogu **%LOCALAPPDATA%\Dyktuj** znajdują się ustawienia i prompt w pliku ustawienia.json, tymczasowe WAV w **Temp** oraz opcjonalne nagrania w **Nagrania**. Po sukcesie plik tymczasowy jest usuwany. Po błędzie transkrypcji zostaje do odzyskania. Anulowanie i zamknięcie w trakcie pracy usuwają bieżące nagranie. Awaria zasilania może pozostawić plik w Temp.
- Autostart, sygnały i zachowywanie WAV są początkowo wyłączone. Ostatni tekst jest przechowywany w RAM do zamknięcia aplikacji. Kopia w schowku systemowym pozostaje po zamknięciu. Dyktuj oznacza ją jako wyłączoną z historii i synchronizacji Windows. Inne programy mające dostęp do schowka mogą ją odczytać.
- Transkrypcja działa offline, bez API i usług systemowych. Wymaga działającego GPU NVIDIA z odpowiednim sterownikiem. Nie ma automatycznego przełączania na CPU. Jeśli brakuje VRAM, zwolnij pamięć GPU przed kolejnym nagraniem.

## Rozwój i usuwanie

Interfejs w C# i WPF znajduje się w `src`. Po zakończeniu nagrywania aplikacja uruchamia `src/worker.py` w osobnym procesie. Instalator umieszcza pliki programu w `app`, a prywatne środowisko Pythona w `runtime`. Oba foldery muszą pozostać obok siebie.

Zamknij Dyktuj z menu ikony przed przebudowaniem lub usunięciem aplikacji. Polecenia wykonuj w PowerShell w katalogu repozytorium.

| Polecenie | Efekt |
| --- | --- |
| `.\Install.ps1 -Rebuild` | Ponownie kompiluje aplikację po zmianach w źródłach. |
| `.\Install.ps1 -Rebuild -NoShortcut` | Buduje osobną kopię bez zmiany skrótu w menu Start. Obie kopie korzystają z tych samych ustawień. |
| `.\Uninstall.ps1` | Usuwa program, jego środowisko, skrót i autostart. Zachowuje kod, nagrania, ustawienia i modele. |
| `.\Uninstall.ps1 -RemoveSettings` | Dodatkowo usuwa wspólne ustawienia użytkownika. |

## Licencja

Copyright © 2026 Bartosz Brudz

Dyktuj jest wolnym oprogramowaniem. Możesz je rozpowszechniać i modyfikować na warunkach [GNU General Public License w wersji 3](LICENSE) (`GPL-3.0-only`). Program jest udostępniany bez gwarancji w zakresie dopuszczonym przez prawo. Osobno pobierane biblioteki i modele mają własne licencje.
