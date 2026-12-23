#ifndef Payload
  #error Run Build-Setup.ps1 to prepare the Windows payload.
#endif

[Setup]
AppId={{1DC56F5E-DB33-47DD-B5AB-92593F1346B3}
AppName=Dyktuj
AppVersion={#AppVersion}
VersionInfoVersion={#AppVersion}.0
AppPublisher=brudzu
AppPublisherURL=https://github.com/brudzu/Dyktuj
AppSupportURL=https://github.com/brudzu/Dyktuj/issues
DefaultDirName={localappdata}\Programs\Dyktuj
DefaultGroupName=Dyktuj
PrivilegesRequired=lowest
ArchitecturesAllowed=x64os
ArchitecturesInstallIn64BitMode=x64os
MinVersion=10.0
AppMutex=Local\Dyktuj.Running
SetupIconFile=src\Dyktuj.ico
UninstallDisplayIcon={app}\app\Dyktuj.exe
WizardStyle=modern
LanguageDetectionMethod=none
AllowNoIcons=yes
DisableProgramGroupPage=yes
OutputBaseFilename=Dyktuj-Setup
Compression=lzma2/fast
SolidCompression=yes

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "pl"; MessagesFile: "compiler:Languages\Polish.isl"

[Tasks]
Name: desktopicon; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#Payload}\app\*"; DestDir: "{app}\app"; Flags: ignoreversion recursesubdirs
Source: "licenses\NAudio.txt"; DestDir: "{app}\app\licenses"; Flags: ignoreversion
Source: "licenses\NAudio.txt"; DestDir: "{app}\source\licenses"; Flags: ignoreversion
Source: "docs\*.png"; DestDir: "{app}\source\docs"; Flags: ignoreversion
Source: "tests\Models.Tests.csproj"; DestDir: "{app}\source\tests"; Flags: ignoreversion
Source: "tests\Program.cs"; DestDir: "{app}\source\tests"; Flags: ignoreversion
Source: "{#Payload}\runtime\*"; DestDir: "{app}\runtime"; Excludes: "\Lib\site-packages\bin\*,__pycache__\*,*.pyc,.ready"; Flags: ignoreversion recursesubdirs
Source: "src\*.cs"; DestDir: "{app}\source\src"; Flags: ignoreversion
Source: "src\*.xaml"; DestDir: "{app}\source\src"; Flags: ignoreversion
Source: "src\*.py"; DestDir: "{app}\source\src"; Flags: ignoreversion
Source: "src\*.ico"; DestDir: "{app}\source\src"; Flags: ignoreversion
Source: "src\*.manifest"; DestDir: "{app}\source\src"; Flags: ignoreversion
Source: "src\*.csproj"; DestDir: "{app}\source\src"; Flags: ignoreversion
Source: "src\packages.lock.json"; DestDir: "{app}\source\src"; Flags: ignoreversion
Source: "LICENSE"; DestDir: "{app}\source"; Flags: ignoreversion
Source: "README.md"; DestDir: "{app}\source"; Flags: ignoreversion
Source: "README.pl.md"; DestDir: "{app}\source"; Flags: ignoreversion
Source: "Install.ps1"; DestDir: "{app}\source"; Flags: ignoreversion
Source: "Uninstall.ps1"; DestDir: "{app}\source"; Flags: ignoreversion
Source: "runtime.ps1"; DestDir: "{app}\source"; Flags: ignoreversion
Source: "requirements.txt"; DestDir: "{app}\source"; Flags: ignoreversion
Source: "Build-Setup.ps1"; DestDir: "{app}\source"; Flags: ignoreversion
Source: "Dyktuj.iss"; DestDir: "{app}\source"; Flags: ignoreversion

[Icons]
Name: "{group}\Dyktuj"; Filename: "{app}\app\Dyktuj.exe"; WorkingDir: "{app}\app"
Name: "{userdesktop}\Dyktuj"; Filename: "{app}\app\Dyktuj.exe"; WorkingDir: "{app}\app"; Tasks: desktopicon

[Run]
Filename: "{app}\app\Dyktuj.exe"; Description: "{cm:LaunchProgram,Dyktuj}"; Flags: nowait postinstall skipifsilent

[Code]
procedure CurUninstallStepChanged(Step: TUninstallStep);
var
  Command, Key: String;
begin
  if Step = usUninstall then begin
    Key := 'Software\Microsoft\Windows\CurrentVersion\Run';
    if RegQueryStringValue(HKCU, Key, 'Dyktuj', Command) then
      if CompareText(Command, '"' + ExpandConstant('{app}\app\Dyktuj.exe') + '"') = 0 then
        RegDeleteValue(HKCU, Key, 'Dyktuj');
  end;
end;
