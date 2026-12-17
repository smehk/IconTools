[Setup]
AppId=IconTools.smehk
AppName=IconTools
AppVersion=0.2.1
AppPublisher=smehk
AppPublisherURL=https://github.com/smehk/IconTools
DefaultDirName={localappdata}\Programs\IconTools
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
ShowLanguageDialog=yes
UsePreviousLanguage=no
WizardStyle=modern
DisableProgramGroupPage=yes
DisableWelcomePage=no
UninstallDisplayIcon={app}\IconTools.exe
SetupIconFile=..\assets\IconTools.ico
OutputDir=..\dist
OutputBaseFilename=IconTools-0.2.1-Setup-x64
Compression=lzma2
SolidCompression=yes
[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "fr"; MessagesFile: "compiler:Languages\French.isl"
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"
[CustomMessages]
en.Context=Add IconTools to the folder context menu
fr.Context=Ajouter IconTools au menu contextuel des dossiers
es.Context=Añadir IconTools al menú contextual de carpetas
[Tasks]
Name: context; Description: "{cm:Context}"
[Files]
Source: "..\dist\app\*"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{userprograms}\IconTools"; Filename: "{app}\IconTools.exe"
[Registry]
Root: HKCU; Subkey: "Software\IconTools"; ValueType: string; ValueName: Language; ValueData: "{language}"; Flags: uninsdeletevalue uninsdeletekeyifempty
Root: HKCU; Subkey: "Software\Classes\Directory\shell\IconTools.smehk"; ValueType: string; ValueData: "IconTools"; Flags: uninsdeletekey; Tasks: context
Root: HKCU; Subkey: "Software\Classes\Directory\shell\IconTools.smehk"; ValueType: string; ValueName: Icon; ValueData: """{app}\IconTools.exe"",0"; Tasks: context
Root: HKCU; Subkey: "Software\Classes\Directory\shell\IconTools.smehk\command"; ValueType: string; ValueData: """{app}\IconTools.exe"" ""%1"""; Tasks: context
[Run]
Filename: "{app}\IconTools.exe"; Description: "{cm:LaunchProgram,IconTools}"; Flags: postinstall nowait skipifsilent
