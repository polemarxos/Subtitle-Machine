; Inno Setup for Subtitle Machine.
; At the start it asks: install only for me (no administrator, in %LOCALAPPDATA%\Programs, the default)
; or for all users (administrator, in Program Files). Command line: /CURRENTUSER or /ALLUSERS.
; The app updates itself by replacing its files in this folder (it downloads the portable release file
; by its exact name, never the Setup), so in an all-users install the folder is made writable for users.
#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\dist\app"
#endif

[Setup]
AppId={{8EE5F9EE-6CF0-56BC-B941-71EAAF100B9F}
AppName=Subtitle Machine
AppVersion={#AppVersion}
AppVerName=Subtitle Machine {#AppVersion}
AppPublisher=polemarxos
AppPublisherURL=https://polemarxos.github.io/app/subtitle-machine/
AppSupportURL=https://github.com/polemarxos/Subtitle-Machine/issues
DefaultDirName={autopf}\Subtitle Machine
DefaultGroupName=Subtitle Machine
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog commandline
UsePreviousPrivileges=yes
OutputDir=..\dist
OutputBaseFilename=SubtitleMachine-Setup-{#AppVersion}
SetupIconFile=..\ico.ico
UninstallDisplayIcon={app}\SubtitleMachine.exe
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
CloseApplications=yes
RestartApplications=no

[Languages]
#if FileExists(CompilerPath + "Languages\Unofficial\Greek.isl")
Name: "greek"; MessagesFile: "compiler:Languages\Unofficial\Greek.isl"
#elif FileExists(CompilerPath + "Languages\Greek.isl")
Name: "greek"; MessagesFile: "compiler:Languages\Greek.isl"
#endif
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Dirs]
; Self-update writes here, also in an all-users install.
Name: "{app}"; Permissions: users-modify

[Files]
Source: "{#SourceDir}\SubtitleMachine.exe"; DestDir: "{app}"; Flags: ignoreversion

[UninstallDelete]
; Files the app made itself (update leftovers, downloaded tools, settings, logs)
Type: files; Name: "{app}\SubtitleMachine*.old*"
Type: files; Name: "{app}\*.old.exe"
Type: filesandordirs; Name: "{app}\tools"
Type: filesandordirs; Name: "{app}\config.json"
Type: filesandordirs; Name: "{app}\subtitle_machine.log"

[Icons]
Name: "{group}\Subtitle Machine"; Filename: "{app}\SubtitleMachine.exe"
Name: "{group}\{cm:UninstallProgram,Subtitle Machine}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Subtitle Machine"; Filename: "{app}\SubtitleMachine.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\SubtitleMachine.exe"; Description: "{cm:LaunchProgram,Subtitle Machine}"; Flags: nowait postinstall skipifsilent shellexec
