; --- 1. 全局宏定义 ---
#define MyAppName "空间分布Excel数据可视化"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "JackyAct"
#define MyAppExeName "ExcelPlotter.exe"

[Setup]
; 【重要】：每个程序的 AppId 必须唯一！在 Inno Setup 中可通过菜单 Tools -> Generate GUID 生成替换
AppId={{A4917C54-0C9C-4B90-98F4-5F6640D6F5EB}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DisableProgramGroupPage=yes

; 覆盖安装时自动静默关闭旧程序
CloseApplications=yes

; 打包后生成的安装程序存放位置和名字
OutputDir=.\Output
OutputBaseFilename=ExcelPlotter_Setup_v{#MyAppVersion}

; 安装程序图标（指向你项目里的 logo.ico）
SetupIconFile=c:\users\jackyact\filehub\05_code\build\excelplotter\Images\logo.ico
UninstallDisplayIcon={app}\{#MyAppExeName}

Compression=lzma
SolidCompression=yes
WizardStyle=modern

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "附加图标:"; Flags: unchecked

[Files]
Source: "bin\Release\net6.0-windows\publish\win-x64\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net6.0-windows\publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "安装完成后启动 {#MyAppName}"; Flags: nowait postinstall skipifsilent