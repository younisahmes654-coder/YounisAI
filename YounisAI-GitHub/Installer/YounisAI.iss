[Setup]
AppName=Younis AI
AppVersion=1.0.0
DefaultDirName={autopf}\YounisAI
DefaultGroupName=Younis AI
OutputBaseFilename=YounisAI-Setup
SetupIconFile=..\YounisAI\Assets\icon.ico
Compression=lzma2
SolidCompression=yes
PrivilegesRequired=lowest
[Tasks]
Name: desktopicon; Description: Create desktop shortcut
[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion
[Icons]
Name: "{group}\Younis AI"; Filename: "{app}\YounisAI.exe"
Name: "{autodesktop}\Younis AI"; Filename: "{app}\YounisAI.exe"; Tasks: desktopicon
[Run]
Filename: "{app}\YounisAI.exe"; Description: Launch Younis AI; Flags: nowait postinstall skipifsilent
