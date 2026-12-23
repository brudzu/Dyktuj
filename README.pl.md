# Dyktuj

[**Pobierz dla Windows x64**](https://github.com/brudzu/Dyktuj/releases/latest/download/Dyktuj-Web-Setup.exe) · [Instalator offline](https://github.com/brudzu/Dyktuj/releases/latest/download/Dyktuj-Setup.exe) · [Opis wydania i suma kontrolna](https://github.com/brudzu/Dyktuj/releases/latest) · [English guide](README.md) · [GPLv3](LICENSE)

Naciśnij **Ctrl+Alt+Spacja**, podyktuj tekst po polsku lub angielsku i naciśnij skrót ponownie. Dyktuj skopiuje tekst do schowka i wklei go w aktywne pole. Nagranie przetwarza lokalnie na karcie NVIDIA za pomocą Faster Whisper.

| Instalator | Plik EXE | Podczas instalacji | Po instalacji |
| --- | ---: | ---: | ---: |
| [**Internetowy**](https://github.com/brudzu/Dyktuj/releases/latest/download/Dyktuj-Web-Setup.exe) · [SHA-256](https://github.com/brudzu/Dyktuj/releases/latest/download/Dyktuj-Web-Setup.exe.sha256) | 3,7 MB | 659–735 MB | 1,08–1,26 GB |
| [Offline](https://github.com/brudzu/Dyktuj/releases/latest/download/Dyktuj-Setup.exe) · [SHA-256](https://github.com/brudzu/Dyktuj/releases/latest/download/Dyktuj-Setup.exe.sha256) | 1,41 GB | Bez pobierania | 2,53 GB |

Podane rozmiary dotyczą nowej instalacji bez modelu Whisper. Oba instalatory są dostępne po polsku i angielsku. Pliki nie mają podpisu cyfrowego. Wersja offline zawiera wszystkie biblioteki. Do pracy całkowicie bez internetu potrzebny jest też lokalny model.

### Co pobiera instalator internetowy?

Instalator sprawdza kartę graficzną i sterownik lokalnie. Przed kliknięciem **Zainstaluj** wybierz **Pokaż pliki i źródła**. Dla każdej paczki zobaczysz jej przeznaczenie, adres pobierania i sumę SHA-256. [Lista pakietów](installer/WebDependencies.json) jest częścią instalatora. Dodatkowe pliki pochodzą bezpośrednio z poniższych serwisów.

- **W pliku EXE** — Dyktuj, biblioteka NAudio do nagrywania oraz biblioteki Microsoft Visual C++.
- **Microsoft** (`builds.dotnet.microsoft.com`) — prywatne środowisko .NET 10 Desktop, jeśli brakuje zgodnej wersji w systemie.
- **Python Software Foundation** (`www.python.org`) — Python dla silnika transkrypcji. Pozostałe instalacje Pythona pozostają bez zmian.
- **PyPI** (`files.pythonhosted.org`) — Faster Whisper, CTranslate2, ich zależności oraz NVIDIA cuBLAS. Instalator pomija pobieranie 553 MB cuBLAS, jeśli pliki tej biblioteki w wybranym folderze Dyktuj mają zgodne sumy kontrolne.

<img src="docs/setup.png" width="510" alt="Instalator internetowy z wykrytą kartą, źródłami pakietów i łączną wielkością pobierania">

Instalator sprawdza sumę SHA-256 każdego archiwum przed rozpakowaniem. Nie zmienia sterowników, nie wysyła danych o sprzęcie i nie instaluje modelu Whisper. Model wybierasz w aplikacji.

<p>
  <img src="docs/general.png" width="360" alt="Ustawienia mikrofonu, skrótu i automatycznego wklejania">
  <img src="docs/model.png" width="360" alt="Wybór modelu, języka, czasu zwalniania pamięci GPU i słownictwa">
</p>

## Instalator Windows

1. Zamknij poprzednią kopię Dyktuj. Uruchom wybrany instalator i wybierz język instalatora. Potrzebujesz Windows 10 lub 11 x64, mikrofonu, karty NVIDIA z CUDA i FP16 oraz aktualnego sterownika. Zarezerwuj około 3 GB miejsca na program i dodatkowe miejsce na model.
2. Instalator dodaje skrót w menu Start i instaluje aplikację w `%LOCALAPPDATA%\Programs\Dyktuj` dla bieżącego użytkownika. Przygotowuje środowisko .NET, Pythona i biblioteki GPU.
3. Uruchom Dyktuj. Przy pierwszym starcie aplikacja otworzy **Models**. Sprawdź propozycję i wybierz **Download and save** albo **Use model**, jeśli masz już lokalną kopię. Wrócisz tu dwuklikiem ikony przy zegarze.
4. Przy pierwszym uruchomieniu język interfejsu i dyktowania to angielski. Aby dyktować po polsku, wybierz **Transcription → Dictation language → Polish**. Aby zmienić język interfejsu, wybierz **General → Interface language → Polski**. Zapisz zmiany. Aktualizacja zachowa wcześniejsze ustawienia.

<img src="docs/downloads.png" width="430" alt="Karta Modele z rekomendacją dla wykrytej karty NVIDIA i informacją o modelu z Buzza">

Dyktuj sprawdza pierwszą kartę widoczną dla CUDA, z której korzysta transkrypcja. Propozycja zależy od całkowitej pamięci GPU. Przy dużym obciążeniu karty wybierz mniejszy model albo zwolnij pamięć. Jeśli nie ma obsługiwanej karty lub sterownika, program wyświetli informację i nie rozpocznie pobierania.

| Model | Pobieranie | Proponowany od |
| --- | ---: | ---: |
| [Large-v3-turbo](https://huggingface.co/dropbox-dash/faster-whisper-large-v3-turbo) | 1,62 GB | 5,5 GiB VRAM |
| [Small](https://huggingface.co/Systran/faster-whisper-small) | 486 MB | 2,8 GiB VRAM |
| [Base](https://huggingface.co/Systran/faster-whisper-base) | 148 MB | 1,8 GiB VRAM |
| [Tiny](https://huggingface.co/Systran/faster-whisper-tiny) | 78 MB | 0,9 GiB VRAM |

Dopiero po wybraniu pobierania Dyktuj łączy się z Hugging Face. Weryfikuje rozmiar i sumę SHA-256 każdego pliku, po czym zapisuje cały model w `%LOCALAPPDATA%\Dyktuj\Modele`. Przerwane pobieranie możesz rozpocząć od nowa. Nagrania i tekst pozostają na komputerze.

Aby usunąć wersję z instalatora, zamknij Dyktuj i użyj **Ustawienia Windows → Aplikacje → Zainstalowane aplikacje**. Modele, ustawienia i nagrania użytkownika zostaną na dysku.

## Instalacja ze źródeł

Potrzebujesz Windows x64, mikrofonu, karty NVIDIA z obsługą CUDA i FP16 oraz [SDK .NET 10 x64](https://dotnet.microsoft.com/download/dotnet/10.0) z pakietem .NET 10 Desktop Runtime. Transkrypcja wymaga lokalnego modelu Faster Whisper w formacie CTranslate2.

1. Pobierz i rozpakuj repozytorium lub sklonuj je przez Git. Otwórz PowerShell w folderze z plikiem `Install.ps1`.
2. Uruchom poniższe polecenia. Instalator kompiluje aplikację, pobiera zależności i dodaje skrót w menu Start. Wymaga internetu i około 2,2 GiB miejsca na środowisko Pythona i biblioteki CUDA. Nie trzeba instalować Pythona osobno.

   ~~~powershell
   .\Install.ps1
   .\app\Dyktuj.exe --settings
   ~~~

3. Wybierz model w zakładce **Modele** lub wskaż własny folder przez **Transkrypcja → Wybierz folder**. Lokalny model w formacie CTranslate2 musi zawierać m.in. `model.bin`, `config.json` i `tokenizer.json`. Pojedyncze pliki `.pt` nie są obsługiwane.

Aplikacja odczytuje także modele z `%LOCALAPPDATA%\Buzz\Buzz\Cache\models`. Usunięcie modelu w Buzzie wpłynie na Dyktuj, jeśli aplikacje korzystają z tych samych plików.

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

### Budowanie instalatorów

Uruchom `.\Build-Setup.ps1` z PowerShell na Windows x64 z SDK .NET 10, [Inno Setup 6.7](https://jrsoftware.org/isdl.php) z polskim tłumaczeniem i pakietem Visual C++ x64 z Visual Studio. Parametry `-Compiler` i `-CrtDirectory` pozwalają wskazać ISCC.exe i folder Microsoft.VC*.CRT. Skrypt tworzy `artifacts\Dyktuj-Setup.exe` i plik z sumą SHA-256. Do wydania użyj czystego środowiska. Domyślnie skrypt tworzy je od zera. Polecenie `.\Build-Setup.ps1 -Online` tworzy `artifacts\Dyktuj-Web-Setup.exe` i jego sumę kontrolną na podstawie listy pakietów. Testy pobierania bez sieci uruchom przez `dotnet run --project tests/Models.Tests.csproj`.

## Licencja

Copyright © 2026 Bartosz Brudz

Dyktuj jest wolnym oprogramowaniem. Możesz je rozpowszechniać i modyfikować na warunkach [GNU General Public License w wersji 3](LICENSE) (`GPL-3.0-only`). Program jest udostępniany bez gwarancji w zakresie dopuszczonym przez prawo. Biblioteki i modele mają własne licencje.
