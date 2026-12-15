# NT SKIN SYSTEM — estado inicial

## Objetivo
Aplicativo auxiliar Windows que detecta o processo `cs2.exe`, exibe um indicador de estado e abre/fecha um painel demonstrativo pela tecla DEL.

## Implementado nesta etapa
- Detecção do processo do CS2.
- Atalho global DEL para abrir/fechar o painel quando o jogo está detectado.
- Catálogo demonstrativo de itens.
- Salvamento local da seleção em `%LOCALAPPDATA%\NT-AI-BOT\skin-selection.json`.
- Interface externa: não injeta código, não lê/escreve memória do jogo e não modifica arquivos do CS2.

## Limitações
- A seleção salva é apenas uma preferência local e visual.
- Este protótipo não aplica skins dentro da partida.
- A janela sobre o jogo depende do modo de exibição e das configurações do Windows; pode não aparecer sobre tela cheia exclusiva.
- A aplicação real de cosméticos precisa de uma integração suportada pelo CS2/servidor e validação de compatibilidade. Não prometer funcionamento em partidas offline da Steam.
- O CounterStrikeSharp continua sendo uma tecnologia de servidor dedicado, não um plugin para a instalação local normal do CS2.

## Compilação
```powershell
dotnet publish tools/NT.Skin.System/NT.Skin.System.csproj -c Release -r win-x64 --self-contained true
```
