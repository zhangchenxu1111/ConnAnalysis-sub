; Inno Setup script for ConnAnalysis (接线统计)
; Build app first:
; dotnet publish -c Release -r win-x64 --self-contained false

#define MyAppName "接线统计"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "SAC-bingyongcao"
#define MyAppExeName "接线统计.exe"
#define PublishDir "bin\Release\net8.0-windows\win-x64\publish"
#define DotNetRuntimeInstaller "windowsdesktop-runtime-8.0.25-win-x64.exe"

[Setup]
AppId={{E6EA39F0-3289-4E77-A4BE-20A07AB1C1C1}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\ConnAnalysis
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=.
OutputBaseFilename=接线统计-Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin

[Languages]
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion createallsubdirs
Source: "{#DotNetRuntimeInstaller}"; DestDir: "{tmp}"; Flags: ignoreversion deleteafterinstall

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "附加任务:"; Flags: unchecked

[Run]
Filename: "{tmp}\{#DotNetRuntimeInstaller}"; Parameters: "/install /quiet /norestart"; StatusMsg: "正在安装 .NET 8 Desktop Runtime..."; Flags: waituntilterminated
Filename: "{app}\{#MyAppExeName}"; Description: "启动 {#MyAppName}"; Flags: nowait postinstall skipifsilent
