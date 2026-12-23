# Dyktuj

[Polski](README.md) · [GPLv3](LICENSE)

Press **Ctrl+Alt+Space**, speak in English or Polish, then press the shortcut again. Dyktuj copies the transcript to your clipboard and can paste it into the active text field. Faster Whisper processes the recording locally on your NVIDIA GPU.

<p>
  <img src="docs/general-en.png" width="360" alt="General settings including interface language and microphone">
  <img src="docs/model-en.png" width="360" alt="Transcription settings including dictation language and GPU memory">
</p>

## Install on Windows

You need 64-bit Windows, a microphone, an NVIDIA GPU with CUDA and FP16 support, [the .NET 10 x64 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) with the .NET 10 Desktop Runtime, and a local Faster Whisper model in CTranslate2 format.

1. Clone the repository or extract its ZIP file. Open PowerShell in the folder containing `Install.ps1`. Installation requires internet access and about 2.2 GiB for Python and CUDA dependencies, plus storage for the model. The installer builds the app and creates a Start menu shortcut.
2. Run the following commands.

   ~~~powershell
   .\Install.ps1
   .\app\Dyktuj.exe --settings
   ~~~

3. On the first tab (**Ogólne**), set **Język interfejsu** to **English**. The settings window switches immediately. Click **Save** to apply your choice to the tray menu and overlay.
4. Under **Transcription**, set **Dictation language** to the language you speak. You can use either interface language with either dictation language.
5. Select a model, then click **Save**. Dyktuj looks in `%LOCALAPPDATA%\Dyktuj\Modele` and `%LOCALAPPDATA%\Buzz\Buzz\Cache\models`, preferring Large-v3-turbo. To use another model, choose **Choose folder** and select a complete local CTranslate2 model containing at least `model.bin`, `config.json` and `tokenizer.json`. The installer does not download models. Single `.pt` files are unsupported.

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

## License

Copyright © 2026 Bartosz Brudz

Dyktuj is free software. You may redistribute and modify it under the [GNU General Public License, version 3 only](LICENSE) (`GPL-3.0-only`). It is provided without warranty to the extent permitted by law. Separately downloaded dependencies and models retain their own licenses.
