[CustomMessages]
en.WebTitle=What will Dyktuj install?
pl.WebTitle=Co zainstaluje Dyktuj?
en.WebIntro=Review the sources and download size. Nothing is downloaded until you click Install.
pl.WebIntro=Sprawdź źródła i rozmiar. Pobieranie rozpocznie się po kliknięciu Zainstaluj.
en.WebIncluded=Included in this installer
pl.WebIncluded=Już w instalatorze
en.WebApp=Dyktuj by brudzu, NAudio for recording and Microsoft Visual C++ libraries.
pl.WebApp=Dyktuj od brudzu, NAudio do nagrywania i biblioteki Microsoft Visual C++.
en.WebDesktop=Microsoft .NET 10 Desktop runs the Windows interface.
pl.WebDesktop=Microsoft .NET 10 Desktop obsługuje interfejs Windows.
en.WebPython=Python 3.13 runs the transcription engine privately inside Dyktuj.
pl.WebPython=Python 3.13 uruchamia silnik transkrypcji w folderze Dyktuj.
en.WebEngine=Faster Whisper, CTranslate2 and dependencies turn speech into text.
pl.WebEngine=Faster Whisper, CTranslate2 i ich zależności zamieniają mowę w tekst.
en.WebGPU=NVIDIA cuBLAS accelerates speech recognition on your GPU.
pl.WebGPU=NVIDIA cuBLAS przyspiesza rozpoznawanie mowy na karcie graficznej.
en.WebReuse=Already available
pl.WebReuse=Już dostępne
en.WebSize=Download
pl.WebSize=Do pobrania
en.WebTrust=Setup verifies every download with SHA-256. No drivers or Whisper models are installed. Choose a model later in Dyktuj. Audio stays on this PC.
pl.WebTrust=Instalator sprawdza sumę SHA-256 każdego pobranego pliku. Nie zmienia sterowników. Model Whisper wybierzesz w aplikacji. Nagrania zostają na komputerze.
en.WebMore=Show files and sources
pl.WebMore=Pokaż pliki i źródła
en.WebLess=Back to summary
pl.WebLess=Wróć do podsumowania
en.WebDetail=These are the exact addresses built into this installer. Select and copy any link or SHA-256 checksum. PyPI hosts the packages uploaded by their publishers at files.pythonhosted.org.
pl.WebDetail=To dokładne adresy zapisane w tym instalatorze. Możesz zaznaczyć i skopiować dowolny link lub sumę SHA-256. PyPI udostępnia pakiety ich wydawców na serwerze files.pythonhosted.org.
en.WebNoGPU=No CUDA device found. Dyktuj needs an NVIDIA GPU and a compatible driver. No files have been downloaded.
pl.WebNoGPU=Nie wykryto urządzenia CUDA. Dyktuj wymaga karty NVIDIA i zgodnego sterownika. Nie pobrano żadnych plików.
en.WebDriver=Please update the NVIDIA driver to support CUDA 12, then restart Setup. No files have been downloaded.
pl.WebDriver=Zaktualizuj sterownik NVIDIA do wersji z obsługą CUDA 12 i uruchom instalator ponownie. Nie pobrano żadnych plików.
en.WebOldGPU=The detected GPU does not meet the requirements for FP16 transcription. No files have been downloaded.
pl.WebOldGPU=Wykryta karta nie spełnia wymagań transkrypcji FP16. Nie pobrano żadnych plików.
en.WebProbeFail=Unable to check the NVIDIA GPU. Restart Setup and check your graphics driver.
pl.WebProbeFail=Nie udało się sprawdzić karty NVIDIA. Sprawdź sterownik i uruchom instalator ponownie.
en.WebBusy=Exit Dyktuj from the tray menu before updating this copy.
pl.WebBusy=Przed aktualizacją tej kopii zamknij Dyktuj z menu ikony obok zegara.
en.WebModels=Whisper models are optional downloads from huggingface.co, chosen in the app. No audio or transcripts are sent.
pl.WebModels=Modele Whisper możesz pobrać z huggingface.co po wybraniu ich w aplikacji. Program nie wysyła nagrań ani transkrypcji.
en.WebLocal=Local hardware check
pl.WebLocal=Lokalne sprawdzanie sprzętu
en.WebLocalNote=Setup reads GPU and driver details locally to check compatibility. The hardware report is not uploaded.
pl.WebLocalNote=Instalator lokalnie odczytuje dane karty i sterownika, aby sprawdzić zgodność. Nie wysyła raportu sprzętowego.

en.Why_dotnet_runtime=Runs Dyktuj without a separate system-wide .NET installation.
pl.Why_dotnet_runtime=Uruchamia Dyktuj bez instalowania .NET w całym systemie.
en.Why_windowsdesktop=Provides Windows controls, settings, the tray icon and the recording overlay.
pl.Why_windowsdesktop=Udostępnia elementy okna ustawień, ikonę i nakładkę nagrywania.
en.Why_python=Runs the local transcription worker. It does not change your system Python.
pl.Why_python=Uruchamia lokalny proces transkrypcji. Nie zmienia systemowego Pythona.
en.Why_anyio=Provides asynchronous operations for the HTTP libraries used by the engine package.
pl.Why_anyio=Obsługuje operacje asynchroniczne bibliotek HTTP dołączonych do silnika.
en.Why_av=Reads and converts audio formats for Faster Whisper.
pl.Why_av=Odczytuje i przekształca formaty audio dla Faster Whisper.
en.Why_click=Supports the command interfaces included in the Python packages.
pl.Why_click=Obsługuje interfejsy poleceń dołączone do pakietów Pythona.
en.Why_colorama=Supports Windows console output in dependent Python libraries.
pl.Why_colorama=Obsługuje komunikaty bibliotek Pythona w konsoli Windows.
en.Why_ctranslate2=Runs the neural network locally on the GPU.
pl.Why_ctranslate2=Wykonuje obliczenia sieci neuronowej lokalnie na karcie graficznej.
en.Why_faster_whisper=Converts speech to text using the local Whisper model.
pl.Why_faster_whisper=Zamienia mowę na tekst przy użyciu lokalnego modelu Whisper.
en.Why_filelock=Prevents simultaneous writes to the same cache files.
pl.Why_filelock=Zapobiega równoczesnym zapisom do tych samych plików pamięci podręcznej.
en.Why_flatbuffers=Reads structured data used by ONNX Runtime.
pl.Why_flatbuffers=Odczytuje dane strukturalne używane przez ONNX Runtime.
en.Why_fsspec=Provides file access interfaces for the model libraries.
pl.Why_fsspec=Udostępnia bibliotekom modeli wspólny sposób dostępu do plików.
en.Why_h11=Implements HTTP/1.1 for the Python networking libraries.
pl.Why_h11=Obsługuje protokół HTTP/1.1 dla bibliotek sieciowych Pythona.
en.Why_hf_xet=File transfer dependency of the Hugging Face library. The transcription worker runs offline.
pl.Why_hf_xet=Zależność biblioteki Hugging Face do transferu plików. Proces transkrypcji działa offline.
en.Why_httpcore2=Provides connections for the Python HTTP client.
pl.Why_httpcore2=Obsługuje połączenia klienta HTTP w Pythonie.
en.Why_httpx2=HTTP client required by the Hugging Face library.
pl.Why_httpx2=Klient HTTP wymagany przez bibliotekę Hugging Face.
en.Why_huggingface_hub=Model and cache utilities required by Faster Whisper. Transcription uses local files only.
pl.Why_huggingface_hub=Obsługuje modele i pamięć podręczną Faster Whisper. Transkrypcja korzysta tylko z lokalnych plików.
en.Why_idna=Handles international domain names in the HTTP libraries.
pl.Why_idna=Obsługuje międzynarodowe nazwy domen w bibliotekach HTTP.
en.Why_numpy=Converts microphone samples into numeric arrays for the engine.
pl.Why_numpy=Zamienia próbki z mikrofonu na tablice liczb dla silnika.
en.Why_nvidia_cublas_cu12=NVIDIA matrix operations for CTranslate2. This package does not update the graphics driver.
pl.Why_nvidia_cublas_cu12=Biblioteka obliczeń macierzowych NVIDIA dla CTranslate2. Nie zmienia sterownika karty.
en.Why_onnxruntime=Runs voice activity detection locally to skip silence.
pl.Why_onnxruntime=Wykrywa fragmenty mowy lokalnie, aby pominąć ciszę.
en.Why_packaging=Checks package versions and compatibility.
pl.Why_packaging=Obsługuje wersje pakietów i sprawdzanie ich zgodności.
en.Why_protobuf=Reads structured messages used by the model libraries.
pl.Why_protobuf=Odczytuje dane w formacie używanym przez biblioteki modeli.
en.Why_pyyaml=Reads configuration files for model utilities.
pl.Why_pyyaml=Odczytuje pliki konfiguracyjne narzędzi do obsługi modeli.
en.Why_tokenizers=Converts model tokens to and from English or Polish text.
pl.Why_tokenizers=Zamienia tekst polski lub angielski na tokeny modelu i odwrotnie.
en.Why_tqdm=Provides progress reporting for engine dependencies.
pl.Why_tqdm=Obsługuje informacje o postępie w bibliotekach silnika.
en.Why_truststore=Connects the Python networking libraries to the Windows certificate store.
pl.Why_truststore=Pozwala bibliotekom sieciowym Pythona korzystać z certyfikatów Windows.
en.Why_typing_extensions=Adds type definitions needed by the Python libraries.
pl.Why_typing_extensions=Dostarcza definicje typów potrzebne bibliotekom Pythona.

[Code]
var
  Plan: TWizardPage;
  DeviceText, TotalText, InfoText: TNewStaticText;
  Heading, Description: array[0..4] of TNewStaticText;
  ToggleDetails: TNewButton;
  DetailBox: TNewMemo;
  HardwareError, DeviceName, PlannedFolder, FileList: String;
  NeedsDesktop, NeedsBlas, DetailsVisible: Boolean;
  DotNetSize, PythonSize, EngineSize, GpuSize, TotalSize: Integer;

function Matches(Path, Expected: String): Boolean;
begin
  Result := False;
  if not FileExists(Path) then exit;
  try
    Result := CompareText(GetSHA256OfFile(Path), Expected) = 0;
  except
    Log('Could not verify local file ' + Path);
  end;
end;

function CanReuseBlas(Folder: String): Boolean;
var Base: String;
begin
  Result := False;
  Base := AddBackslash(Folder) + 'runtime\Lib\site-packages\';
#include Payload + "\WebCheck.iss"
  Result := True;
end;

procedure DetectHardware;
var
  Code: Integer;
  Report: String;
begin
  HardwareError := CustomMessage('WebProbeFail');
  NeedsDesktop := True;
  NeedsBlas := True;
  try
    ExtractTemporaryFile('Probe.exe');
    Report := ExpandConstant('{tmp}\hardware.ini');
    if not Exec(ExpandConstant('{tmp}\Probe.exe'), '"' + Report + '"', ExpandConstant('{tmp}'),
      SW_HIDE, ewWaitUntilTerminated, Code) then exit;
    DeviceName := GetIniString('system', 'GPU', '', Report);
    if DeviceName <> '' then
      DeviceName := DeviceName + '  ·  ' + GetIniString('system', 'VRAM', '', Report) + ' MiB VRAM';
    case Code of
      0: if DeviceName <> '' then HardwareError := '';
      2: HardwareError := CustomMessage('WebNoGPU');
      3: HardwareError := CustomMessage('WebDriver');
      4: HardwareError := CustomMessage('WebOldGPU');
    end;
    NeedsDesktop := GetIniString('system', 'Desktop', '0', Report) <> '1';
    Log('Local GPU check result: ' + IntToStr(Code));
  except
    Log(GetExceptionMessage);
  end;
end;

function IncludePackage(GroupName: String): Boolean;
begin
  Result := (HardwareError = '') and
    (((GroupName = 'dotnet') and NeedsDesktop) or ((GroupName = 'gpu') and NeedsBlas) or
    (GroupName = 'python') or (GroupName = 'engine'));
end;

function SizeText(Bytes: Integer): String;
begin
  if Bytes < 1000000 then
    Result := IntToStr((Bytes + 999) div 1000) + ' KB'
  else
    Result := Format('%.1f MB', [Bytes / 1000000.0]);
end;

procedure Package(GroupName, Name, Version: String; Bytes: Integer; URL, Digest: String);
begin
  if not IncludePackage(GroupName) then exit;
  TotalSize := TotalSize + Bytes;
  if GroupName = 'dotnet' then DotNetSize := DotNetSize + Bytes;
  if GroupName = 'python' then PythonSize := PythonSize + Bytes;
  if GroupName = 'engine' then EngineSize := EngineSize + Bytes;
  if GroupName = 'gpu' then GpuSize := GpuSize + Bytes;
  FileList := FileList + #13#10#13#10 + Name + '  ' + Version + '  ·  ' + SizeText(Bytes) + #13#10;
  StringChangeEx(Name, '-', '_', True);
  FileList := FileList + CustomMessage('Why_' + Name) + #13#10 + URL + #13#10 + 'SHA-256  ' + Digest;
end;

function ComponentText(Name, Source: String; Bytes: Integer): String;
begin
  if Bytes = 0 then Result := Name + '   ·   ' + CustomMessage('WebReuse')
  else Result := Name + '   ·   ' + SizeText(Bytes) + '   ·   ' + Source;
end;

procedure PlanDownloads;
begin
  if PlannedFolder = WizardDirValue then exit;
  PlannedFolder := WizardDirValue;
  NeedsBlas := not CanReuseBlas(PlannedFolder);
  DotNetSize := 0;
  PythonSize := 0;
  EngineSize := 0;
  GpuSize := 0;
  TotalSize := 0;
  FileList := CustomMessage('WebDetail') + #13#10#13#10 +
    CustomMessage('WebIncluded') + #13#10 +
    'Dyktuj {#AppVersion}  ·  https://github.com/brudzu/Dyktuj' + #13#10 +
    'NAudio 2.2.1  ·  https://www.nuget.org/packages/NAudio.Wasapi/2.2.1' + #13#10 +
    'Microsoft Visual C++ x64  ·  https://visualstudio.microsoft.com/' + #13#10#13#10 +
    CustomMessage('WebLocalNote') + #13#10#13#10 + CustomMessage('WebModels');
#include Payload + "\WebList.iss"
  Log('Web setup plan: ' + IntToStr(TotalSize) + ' download bytes, .NET ' +
    IntToStr(DotNetSize) + ', cuBLAS ' + IntToStr(GpuSize));
end;

procedure ShowDetails(Show: Boolean);
var I: Integer;
begin
  DetailsVisible := Show;
  for I := 0 to 4 do begin
    Heading[I].Visible := not Show;
    Description[I].Visible := not Show;
  end;
  InfoText.Visible := not Show;
  DetailBox.Visible := Show;
  if Show then ToggleDetails.Caption := CustomMessage('WebLess')
  else ToggleDetails.Caption := CustomMessage('WebMore');
end;

procedure ClickDetails(Sender: TObject);
begin
  ShowDetails(not DetailsVisible);
end;

function NewLine(Y, Height: Integer; Bold: Boolean): TNewStaticText;
begin
  Result := TNewStaticText.Create(Plan);
  Result.Parent := Plan.Surface;
  Result.AutoSize := False;
  Result.WordWrap := True;
  Result.ShowAccelChar := False;
  Result.SetBounds(0, Y, Plan.SurfaceWidth, Height);
  if Bold then Result.Font.Style := [fsBold];
end;

procedure InitializeWizard;
var
  I, Y, Step, LineHeight, BtnY: Integer;
begin
  DetectHardware;
  Plan := CreateCustomPage(wpSelectDir, CustomMessage('WebTitle'), CustomMessage('WebIntro'));
  LineHeight := ScaleY(16);
  DeviceText := NewLine(0, LineHeight, True);
  DeviceText.Font.Color := $00735509;
  BtnY := Plan.SurfaceHeight - ScaleY(26);
  ToggleDetails := TNewButton.Create(Plan);
  ToggleDetails.Parent := Plan.Surface;
  ToggleDetails.SetBounds(Plan.SurfaceWidth - ScaleX(168), BtnY, ScaleX(168), ScaleY(25));
  ToggleDetails.OnClick := @ClickDetails;
  TotalText := NewLine(BtnY + ScaleY(5), LineHeight, True);
  TotalText.Font.Color := $00735509;
  TotalText.Width := ToggleDetails.Left - ScaleX(4);
  Y := LineHeight + ScaleY(8);
  Step := (BtnY - Y - ScaleY(41)) div 5;
  for I := 0 to 4 do begin
    Heading[I] := NewLine(Y + I * Step, LineHeight, True);
    Description[I] := NewLine(Y + I * Step + LineHeight, Step - LineHeight, False);
  end;
  InfoText := NewLine(Y + 5 * Step, ScaleY(40), False);
  DetailBox := TNewMemo.Create(Plan);
  DetailBox.Parent := Plan.Surface;
  DetailBox.SetBounds(0, Y, Plan.SurfaceWidth, BtnY - Y - ScaleY(7));
  DetailBox.ReadOnly := True;
  DetailBox.ScrollBars := ssVertical;
  DetailBox.WordWrap := True;
  ShowDetails(False);
end;

procedure CurPageChanged(CurPageID: Integer);
begin
  if CurPageID <> Plan.ID then exit;
  PlanDownloads;
  DeviceText.Caption := DeviceName;
  TotalText.Caption := CustomMessage('WebSize') + '   ' + SizeText(TotalSize);
  if HardwareError <> '' then begin
    if DeviceName = '' then DeviceText.Caption := CustomMessage('WebLocal');
    DetailBox.Text := HardwareError + #13#10#13#10 + CustomMessage('WebLocalNote');
    ShowDetails(True);
    ToggleDetails.Visible := False;
    WizardForm.NextButton.Enabled := False;
    exit;
  end;
  Heading[0].Caption := CustomMessage('WebIncluded');
  Description[0].Caption := CustomMessage('WebApp');
  Heading[1].Caption := ComponentText('.NET 10 Desktop', 'builds.dotnet.microsoft.com', DotNetSize);
  Description[1].Caption := CustomMessage('WebDesktop');
  Heading[2].Caption := ComponentText('Python 3.13', 'www.python.org', PythonSize);
  Description[2].Caption := CustomMessage('WebPython');
  Heading[3].Caption := ComponentText('Faster Whisper', 'PyPI  /  files.pythonhosted.org', EngineSize);
  Description[3].Caption := CustomMessage('WebEngine');
  Heading[4].Caption := ComponentText('NVIDIA cuBLAS', 'PyPI  /  files.pythonhosted.org', GpuSize);
  Description[4].Caption := CustomMessage('WebGPU');
  InfoText.Caption := CustomMessage('WebTrust');
  DetailBox.Text := FileList;
  ShowDetails(False);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  PlanDownloads;
  Result := HardwareError;
  if (Result = '') and FileExists(ExpandConstant('{app}\app\Dyktuj.exe')) and
    CheckForMutexes('Local\Dyktuj.Running') then Result := CustomMessage('WebBusy');
end;
