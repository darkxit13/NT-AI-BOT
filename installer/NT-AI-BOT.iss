#define MyAppName "NT AI BOT"
#define MyAppVersion "0.7.0"
#define MyAppPublisher "Núcleo Tático"
#define PluginSource "..\\package\\NT-AI-BOT"

[Setup]
AppId={{9D52B71B-1A9E-4D71-8C2F-NT-AIBOT0001}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\\NT AI BOT
DisableProgramGroupPage=yes
OutputDir=output
OutputBaseFilename=NT-AI-BOT-Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin

[Languages]
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\\BrazilianPortuguese.isl"

[Tasks]
Name: "serverplugin"; Description: "Instalar o plugin no servidor CounterStrikeSharp"; Flags: checkedonce

[Files]
Source: "{#PluginSource}\\*"; DestDir: "{app}\\Plugin"; Flags: recursesubdirs ignoreversion

[Code]
var
  ServerPage: TInputDirWizardPage;
  InstallPlugin: Boolean;

procedure InitializeWizard;
begin
  ServerPage := CreateInputDirPage(wpSelectDir,
    'Pasta do servidor CS2',
    'Selecione a pasta raiz do servidor dedicado CS2.',
    'Escolha a pasta que contém a pasta game.',
    False, '');
  ServerPage.Add('');
  ServerPage.Values[0] := '';
end;

function NextButtonClick(CurPageID: Integer): Boolean;
var
  Root: String;
begin
  Result := True;
  if CurPageID = ServerPage.ID then
  begin
    Root := ServerPage.Values[0];
    if WizardIsTaskSelected('serverplugin') then
    begin
      if (Root = '') or
         (not DirExists(Root + '\\game\\csgo\\addons\\counterstrikesharp\\plugins')) then
      begin
        MsgBox('Não encontrei a pasta de plugins do CounterStrikeSharp. Confira a pasta raiz do servidor e instale Metamod + CounterStrikeSharp primeiro.', mbError, MB_OK);
        Result := False;
      end;
    end;
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  Root: String;
  PluginDir: String;
begin
  if CurStep = ssPostInstall then
  begin
    if WizardIsTaskSelected('serverplugin') then
    begin
      Root := ServerPage.Values[0];
      PluginDir := Root + '\\game\\csgo\\addons\\counterstrikesharp\\plugins\\NT.AI.Plugin';
      ForceDirectories(PluginDir);
      if DirExists(ExpandConstant('{app}\\Plugin')) then
        FileCopy(ExpandConstant('{app}\\Plugin\\NT.AI.Plugin.dll'),
          PluginDir + '\\NT.AI.Plugin.dll', False);
      if FileExists(ExpandConstant('{app}\\Plugin\\NT.AI.Core.dll')) then
        FileCopy(ExpandConstant('{app}\\Plugin\\NT.AI.Core.dll'),
          PluginDir + '\\NT.AI.Core.dll', False);
      if FileExists(ExpandConstant('{app}\\Plugin\\CounterStrikeSharp.API.dll')) then
        FileCopy(ExpandConstant('{app}\\Plugin\\CounterStrikeSharp.API.dll'),
          PluginDir + '\\CounterStrikeSharp.API.dll', False);
    end;
  end;
end;
