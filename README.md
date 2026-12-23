# Dyktuj

**Local voice dictation for Windows with Faster Whisper and NVIDIA CUDA.**

[**Download for Windows x64**](https://github.com/brudzu/Dyktuj/releases/latest/download/Dyktuj-Web-Setup.exe) · [Offline installer](https://github.com/brudzu/Dyktuj/releases/latest/download/Dyktuj-Setup.exe) · [Release notes and checksums](https://github.com/brudzu/Dyktuj/releases/latest) · [Polska instrukcja](README.pl.md) · [GPLv3](LICENSE)

Press **Ctrl+Alt+Space**, speak in English or Polish, then press the shortcut again. Dyktuj copies the transcript to your clipboard and can paste it into the active text field. Your audio stays on your computer.

| Installer | Initial download | During setup | Installed size |
| --- | ---: | ---: | ---: |
| [**Web installer**](https://github.com/brudzu/Dyktuj/releases/latest/download/Dyktuj-Web-Setup.exe) · [SHA-256](https://github.com/brudzu/Dyktuj/releases/latest/download/Dyktuj-Web-Setup.exe.sha256) | 3.7 MB | 659–735 MB | 1.08–1.26 GB |
| [Offline installer](https://github.com/brudzu/Dyktuj/releases/latest/download/Dyktuj-Setup.exe) · [SHA-256](https://github.com/brudzu/Dyktuj/releases/latest/download/Dyktuj-Setup.exe.sha256) | 1.41 GB | None | 2.53 GB |

Sizes are approximate for a fresh installation without a Whisper model. Both installers are unsigned and support English and Polish. The offline installer includes all runtime dependencies. For fully offline use, provide a compatible local model.

### What the web installer downloads

Setup checks your GPU and driver locally. Before clicking **Install**, choose **Show files and sources** to see each package, what it does, its exact download URL and SHA-256 checksum. The [package list](installer/WebDependencies.json) is built into the installer. No additional downloads come from the developer’s server.

- **Included in the EXE** — Dyktuj, NAudio for microphone input and Microsoft Visual C++ libraries.
- **Microsoft** (`builds.dotnet.microsoft.com`) — a private .NET 10 Desktop runtime if a compatible system runtime is missing.
- **Python Software Foundation** (`www.python.org`) — the embedded Python runtime for transcription. Other Python installations are left alone.
- **PyPI** (`files.pythonhosted.org`) — Faster Whisper, CTranslate2, their dependencies and NVIDIA cuBLAS. The installer skips the 553 MB cuBLAS package if the copy in the chosen Dyktuj folder matches the expected checksums.

<img src="docs/setup-en.png" width="510" alt="Web setup showing detected GPU, sources and total download size">

Setup verifies the SHA-256 of every archive before extraction. It does not update graphics drivers, upload hardware details or install a Whisper model. The first model is a separate choice in the app.

<p>
  <img src="docs/general-en.png" width="360" alt="General settings including interface language and microphone">
  <img src="docs/model-en.png" width="360" alt="Transcription settings including dictation language and GPU memory">
</p>

## Install Dyktuj

1. Exit any running copy of Dyktuj. Run your chosen installer. You need Windows 10 or 11 x64, a microphone, an NVIDIA GPU with CUDA and FP16, and a current driver. Allow about 3 GB for the app plus the model.
2. Setup installs the app under `%LOCALAPPDATA%\Programs\Dyktuj` for the current user, adds a Start menu shortcut and prepares the required libraries.
3. On first launch, **Models** opens automatically. Select **Download and save** or **Use model** for an existing copy. Double-click the tray icon to return to settings.
4. The interface and dictation language both default to English. To dictate in Polish, select **Transcription → Dictation language → Polish**. To switch the interface, select **General → Interface language → Polski**. Click **Save**. Upgrades preserve your saved choices.

<img src="docs/downloads-en.png" width="430" alt="Model recommendation based on detected GPU memory with an existing model from Buzz">

The suggestion uses total memory on the first CUDA device, the same device used for transcription. If your GPU is busy, choose a smaller model or free up memory. If no compatible GPU or driver is detected, the app explains the problem and disables downloading.

| Model | Download | Suggested from |
| --- | ---: | ---: |
| [Large-v3-turbo](https://huggingface.co/dropbox-dash/faster-whisper-large-v3-turbo) | 1.62 GB | 5.5 GiB VRAM |
| [Small](https://huggingface.co/Systran/faster-whisper-small) | 486 MB | 2.8 GiB VRAM |
| [Base](https://huggingface.co/Systran/faster-whisper-base) | 148 MB | 1.8 GiB VRAM |
| [Tiny](https://huggingface.co/Systran/faster-whisper-tiny) | 78 MB | 0.9 GiB VRAM |

Only an explicit download contacts Hugging Face. Dyktuj checks each file's size and SHA-256 digest before placing the complete model in `%LOCALAPPDATA%\Dyktuj\Modele`. Interrupted downloads restart from the beginning. Audio and transcripts stay on this computer.

To uninstall, exit Dyktuj and use **Windows Settings → Apps → Installed apps**. Your settings, models and recordings are preserved.

## Install from source

You need 64-bit Windows, a microphone, an NVIDIA GPU with CUDA and FP16 support, [the .NET 10 x64 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) with the .NET 10 Desktop Runtime, and a local Faster Whisper model in CTranslate2 format.

1. Clone the repository or extract its ZIP file. Open PowerShell in the folder containing `Install.ps1`. Installation requires internet access and about 2.2 GiB for Python and CUDA dependencies, plus storage for the model. The installer builds the app and creates a Start menu shortcut.
2. Run the following commands.

   ~~~powershell
   .\Install.ps1
   .\app\Dyktuj.exe --settings
   ~~~

3. Select a model under **Models** or use **Transcription → Choose folder** to select a complete local CTranslate2 model containing at least `model.bin`, `config.json` and `tokenizer.json`. Single `.pt` files are unsupported. Dyktuj can also reuse models in `%LOCALAPPDATA%\Buzz\Buzz\Cache\models`. Removing a shared model in Buzz affects Dyktuj.
4. Set the interface language under **General** and the dictation language under **Transcription**. You can choose them independently.

## Dictate

Open **Dyktuj** from the Start menu and place the cursor in a text field. Press **Ctrl+Alt+Space** to start recording. The overlay displays the duration and microphone level. Press the shortcut again to stop the microphone and transcribe.

<p>
  <img src="docs/recording.png" width="224" alt="Recording">
  <img src="docs/working-en.png" width="224" alt="Transcribing">
  <img src="docs/copied-en.png" width="224" alt="Done. Copied to clipboard">
</p>

The confirmation stays on screen for two seconds. You can start another recording immediately. If you switch windows while the engine is working, paste manually with **Ctrl+V**. Some browser fields share a focus identifier. Disable **Paste automatically** if you prefer to check the destination yourself. Dyktuj never presses Enter.

Double-click the tray icon for settings. Right-click to cancel, copy the last transcript, pause, view error details or exit. Pausing releases the shortcut and the loaded model. You can also adjust **Release GPU memory** under **Transcription**. The default is one minute after transcription.

## Privacy and local files

- Transcription runs offline. The microphone is active only during recording. There is no CPU fallback.
- Settings and vocabulary are stored in `%LOCALAPPDATA%\Dyktuj\ustawienia.json`. Recordings are mono, 16-bit, 16 kHz WAV files.
- Temporary recordings in `Temp` are deleted on success. A failed transcription may leave a WAV file for recovery. **Keep WAV recordings** saves audio in `Nagrania`. Cancelling or exiting during processing removes the current recording.
- The last transcript stays in memory until you quit. Clipboard contents can remain after exit. Dyktuj requests exclusion from Windows clipboard history and sync. Other applications can still read the clipboard.

## Rebuild or remove

Exit Dyktuj first. Run `.\Install.ps1 -Rebuild` after source changes. Add `-NoShortcut` to leave the Start menu shortcut untouched. Keep the generated `app` and `runtime` folders together.

Run `.\Uninstall.ps1` to remove the app, its runtime, shortcut and startup entry. This preserves the source, models, recordings and settings. Add `-RemoveSettings` to also delete the shared user settings.

### Build the installers

Run `.\Build-Setup.ps1` in PowerShell on Windows x64 with the .NET 10 SDK, [Inno Setup 6.7](https://jrsoftware.org/isdl.php) including Polish translations and the Visual C++ x64 runtime files from Visual Studio. Use `-Compiler` and `-CrtDirectory` to specify ISCC.exe and the Microsoft.VC*.CRT folder if needed. The script creates a clean runtime by default and outputs `artifacts\Dyktuj-Setup.exe` and its SHA-256 checksum. Run `.\Build-Setup.ps1 -Online` to create `artifacts\Dyktuj-Web-Setup.exe` and its own checksum from the pinned package list. Run offline download tests with `dotnet run --project tests/Models.Tests.csproj`.

## License

Copyright © 2026 Bartosz Brudz

Dyktuj is free software. You may redistribute and modify it under the [GNU General Public License, version 3 only](LICENSE) (`GPL-3.0-only`). It is provided without warranty to the extent permitted by law. Dependencies and models retain their own licenses.
