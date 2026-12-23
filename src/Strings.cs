using System.Collections.Generic;
using System.Windows.Input;

namespace Dyktuj;

// The settings window can preview a different language without changing the running app.
internal sealed class Strings(bool en)
{
    static readonly Strings PolishUi = new(false);
    static readonly Strings EnglishUi = new(true);
    internal static Strings For(string language) => language == "pl" ? PolishUi : EnglishUi;

    public string SettingsTitle => en ? "Dyktuj — Settings" : "Dyktuj — Ustawienia";
    public string Local => en ? "On device" : "Lokalnie";
    public string General => en ? "General" : "Ogólne";
    public string Transcription => en ? "Transcription" : "Transkrypcja";
    public string InterfaceLanguage => en ? "Interface language" : "Język interfejsu";

    public string Microphone => en ? "Microphone" : "Mikrofon";
    public string MicNote => en ? "Only active while recording." : "Włącza się tylko na czas nagrywania.";
    public string DefaultMic => en ? "System default microphone" : "Domyślny mikrofon systemowy";
    public string MissingMic => en ? "Disconnected microphone" : "Odłączony mikrofon";
    public string GlobalShortcut => en ? "Global shortcut" : "Skrót globalny";
    public string ShortcutHint => en ? "Click the shortcut to change it." : "Kliknij skrót, aby go zmienić.";
    public string PressShortcut => en ? "Press a shortcut…" : "Naciśnij skrót…";
    public string InvalidShortcut => en ? "Use Ctrl, Alt, Shift or Win with a key, or choose F1–F24." : "Użyj klawisza z Ctrl, Alt, Shift, Win lub wybierz F1–F24.";
    public string AutoPaste => en ? "Paste automatically" : "Wklejaj automatycznie";
    public string PasteNote => en ? "If you switch windows, the text stays on the clipboard." : "Po zmianie okna tekst zostanie tylko w schowku.";
    public string Sounds => en ? "Play sounds when recording starts and stops" : "Sygnały rozpoczęcia i zakończenia";
    public string Startup => en ? "Start with Windows" : "Uruchamiaj z Windowsem";
    public string KeepAudio => en ? "Keep WAV recordings" : "Zachowuj nagrania WAV";
    public string KeepNote => en ? "Deleted after successful transcription by default." : "Domyślnie usuwane po udanej transkrypcji.";

    public string Models => en ? "Models" : "Modele";
    public string Detecting => en ? "Checking your GPU…" : "Sprawdzam kartę graficzną…";
    public string NoGpu => en ? "No CUDA device found. Check your NVIDIA driver." : "Nie wykryto urządzenia CUDA. Sprawdź sterownik NVIDIA.";
    public string Unsupported => en ? "Dyktuj needs an NVIDIA GPU with CUDA and FP16. No model recommended." : "Dyktuj wymaga karty NVIDIA z CUDA i FP16. Brak rekomendacji dla tej karty.";
    public string ModelsTitle => en ? "Choose a dictation model" : "Wybierz model do dyktowania";
    public string Recommended => en ? "Recommended" : "Polecany";
    public string Available => en ? "On disk" : "Na dysku";
    public string FromBuzz => en ? "In Buzz" : "W Buzzie";
    public string DownloadSave => en ? "Download and save" : "Pobierz i zapisz";
    public string UseModel => en ? "Use model" : "Użyj modelu";
    public string StopDownload => en ? "Stop download" : "Przerwij pobieranie";
    public string CancelledDownload => en ? "Download cancelled." : "Pobieranie przerwane.";
    public string DownloadHint => en ? "Models come from Hugging Face. Your audio and transcripts stay on this PC." : "Modele pochodzą z Hugging Face. Nagrania i tekst pozostają na komputerze.";
    public string UseHint => en ? "Already on this computer. No download needed." : "Ten model jest już na komputerze. Nie trzeba go pobierać.";
    public string InvalidDownload => en ? "File verification failed. Please retry." : "Nie udało się potwierdzić integralności pliku. Spróbuj ponownie.";
    public string NetworkError => en ? "Cannot download from Hugging Face. Check your connection and try again." : "Nie udało się pobrać modelu z Hugging Face. Sprawdź połączenie i spróbuj ponownie.";
    public string DiskFull => en ? "Not enough disk space. Choose a smaller model or free up space." : "Za mało miejsca na dysku. Wybierz mniejszy model lub zwolnij miejsce.";
    public string ModelConflict(string path) => en ? $"Folder already exists. Check its contents before retrying. {path}" : $"Folder już istnieje. Sprawdź jego zawartość przed ponowną próbą. {path}";
    public string Suggestion(string name) => en ? $"Based on your GPU memory, we recommend {name}." : $"Na podstawie pamięci karty polecamy {name}.";
    public string ModelDescription(ModelSpec spec) => spec == ModelSpec.Turbo
        ? (en ? "Best for longer dictation" : "Najlepszy do dłuższych wypowiedzi")
        : spec == ModelSpec.Small ? (en ? "Balanced speed and accuracy" : "Równowaga szybkości i dokładności")
        : spec == ModelSpec.Base ? (en ? "Lower memory use" : "Mniejsze zużycie pamięci")
        : (en ? "Smallest and fastest" : "Najmniejszy i najszybszy");

    public string ModelLabel => en ? "Faster Whisper model" : "Model Faster Whisper";
    public string Browse => en ? "Choose folder" : "Wybierz folder";
    public string ModelMissing => en ? "Model files missing. Select a local CTranslate2 folder." : "Brak plików modelu. Wskaż lokalny folder CTranslate2.";
    public string BuzzCache => en ? "Buzz cache  ·  read-only" : "Pamięć podręczna Buzza  ·  tylko odczyt";
    public string FolderTitle => en ? "Select the folder containing model.bin and tokenizer.json" : "Wybierz folder z model.bin i tokenizer.json";
    public string InvalidFolder => en ? "Select a folder containing model.bin, config.json and tokenizer.json." : "Wymagany jest folder z model.bin, config.json i tokenizer.json.";
    public string ChooseModel => en ? "Choose a model in Settings." : "Wybierz model w ustawieniach.";
    public string SpeechLanguage => en ? "Dictation language" : "Język dyktowania";
    public string Polish => en ? "Polish" : "Polski";
    public string English => en ? "English" : "Angielski";

    public string Retention => en ? "Release GPU memory" : "Zwalnianie pamięci GPU";
    public string LoadNote => en ? "The model loads after recording stops." : "Model ładuje się dopiero po zakończeniu nagrania.";
    public string Vocabulary => en ? "Vocabulary and context" : "Słownictwo i kontekst";
    public string PromptHint => en ? "E.g. Unreal Engine, Blueprint, Control Rig, Rider, C++, retargeting, skeletal animation." : "Np. Unreal Engine, Blueprint, Control Rig, Rider, C++, retargeting, animacja szkieletowa.";
    public string PromptNote => en ? "Whisper uses these words as a hint at the start of transcription." : "Whisper dostanie te słowa jako podpowiedź na początku nagrania.";

    public string Save => en ? "Save" : "Zapisz";
    public string Cancel => en ? "Cancel" : "Anuluj";

    public string StartRecording => en ? "Start recording" : "Rozpocznij nagrywanie";
    public string StopRecording => en ? "Stop recording" : "Zatrzymaj nagrywanie";
    public string CancelRecording => en ? "Cancel recording" : "Anuluj nagrywanie";
    public string CancelTranscription => en ? "Cancel transcription" : "Anuluj transkrypcję";
    public string CopyLast => en ? "Copy last transcript" : "Kopiuj ostatnią transkrypcję";
    public string Pause => en ? "Pause" : "Wstrzymaj";
    public string Resume => en ? "Resume" : "Wznów";
    public string Settings => en ? "Settings" : "Ustawienia";
    public string ErrorDetails => en ? "Error details" : "Szczegóły błędu";
    public string Exit => en ? "Exit" : "Zakończ";
    public string Recording => en ? "Recording" : "Nagrywam";
    public string Paused => en ? "Paused" : "Wstrzymano";
    public string TrayError => en ? "Error · see menu for details" : "Błąd · szczegóły w menu";
    public string Ready => en ? "Ready · microphone off" : "Gotowy · mikrofon wyłączony";
    public string Transcribing => en ? "Transcribing…" : "Transkrypcja w toku…";

    public string TooShort => en ? "Recording too short" : "Za krótkie nagranie";
    public string NoSpeech => en ? "No speech detected" : "Nie wykryto mowy";
    public string Unchanged => en ? "Clipboard unchanged" : "Schowek bez zmian";
    public string ClipboardChanged => en ? "Clipboard changed" : "Schowek zmieniony";
    public string CopyAgain => en ? "Copy again from the menu" : "Skopiuj ponownie z menu";
    public string PasteManually => en ? "Press Ctrl+V to paste" : "Wklej przez Ctrl+V";
    public string Done => en ? "Done" : "Gotowe";
    public string Copied => en ? "Copied to clipboard" : "Skopiowano do schowka";
    public string Failed => en ? "Dictation failed" : "Błąd dyktowania";
    public string SeeMenu => en ? "See tray menu for details" : "Szczegóły w menu ikony";

    public string SavedRecording => en ? "WAV saved. See Error details for the file path." : "Zachowano WAV. Ścieżka w menu „Szczegóły błędu”.";
    public string DeleteFailed => en ? "Could not delete the WAV file" : "Nie udało się usunąć WAV";
    public string StartFailed => en ? "Could not start recording. Check your microphone and Windows permissions." : "Nie udało się rozpocząć nagrywania. Sprawdź mikrofon i uprawnienia Windows.";
    public string RecordingInterrupted => en ? "The microphone stopped recording unexpectedly." : "Mikrofon przerwał nagrywanie.";
    public string MicDisconnected => en ? "The selected microphone is disconnected." : "Wybrany mikrofon jest odłączony.";
    public string ShortcutBusy => en ? "This shortcut is unavailable or already in use. Choose another in Settings." : "Skrót jest zajęty lub niedostępny. Wybierz inny w ustawieniach.";
    public string ClipboardBusy => en ? "The clipboard is busy. Select “Copy last transcript”." : "Schowek jest zajęty. Wybierz „Kopiuj ostatnią transkrypcję”.";
    public string SettingsFailed => en ? "Could not read settings. Using defaults." : "Nie udało się odczytać ustawień. Używam wartości domyślnych.";
    public string ModelRequired => en ? "Choose a local Faster Whisper model (CTranslate2) in Settings." : "Wybierz w ustawieniach lokalny model Faster Whisper (CTranslate2).";
    public string EngineStopped => en ? "The engine stopped. Check CUDA libraries and available GPU memory." : "Silnik zakończył pracę. Sprawdź biblioteki CUDA i wolną pamięć GPU.";
    public string RuntimeMissing => en ? "Dyktuj runtime missing. Reinstall Dyktuj." : "Brak środowiska Dyktuj. Zainstaluj program ponownie.";
    public string EngineFailed => en ? "Could not start the transcription engine." : "Nie można uruchomić silnika.";

    internal string ReleaseAfter(int seconds) => seconds switch
    {
        -1 => en ? "On exit" : "Przy zamknięciu",
        0 => en ? "Immediately" : "Od razu",
        60 => en ? "After 1 minute" : "Po minucie",
        _ when seconds % 60 == 0 => en ? $"After {seconds / 60} minutes" : $"Po {seconds / 60} minutach",
        _ => en ? $"After {seconds} seconds" : $"Po {seconds} sekundach"
    };

    internal string Shortcut(ModifierKeys modifiers, Key key)
    {
        var parts = new List<string>();
        if (modifiers.HasFlag(ModifierKeys.Control)) parts.Add("Ctrl");
        if (modifiers.HasFlag(ModifierKeys.Alt)) parts.Add("Alt");
        if (modifiers.HasFlag(ModifierKeys.Shift)) parts.Add("Shift");
        if (modifiers.HasFlag(ModifierKeys.Windows)) parts.Add("Win");
        parts.Add(key switch
        {
            Key.Space => en ? "Space" : "Spacja",
            >= Key.D0 and <= Key.D9 => (key - Key.D0).ToString(),
            _ => key.ToString()
        });
        return string.Join(" + ", parts);
    }
}
