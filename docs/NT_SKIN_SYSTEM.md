# NT Skin Catalog — integrado à NT AI BOT

## O que o aplicativo reúne
- Catálogo local de referência incluído no executável.
- Atualização do catálogo público pelo arquivo `data/skins/catalog.json` deste repositório GitHub.
- Pesquisa por nome, arma e acabamento.
- Filtros: armas, facas, luvas e agentes.
- Favoritos e seleção preferida persistidos localmente.
- Backup ZIP e restauração das preferências do catálogo.
- Detecção do processo `cs2.exe` e atalho global DEL para ocultar/mostrar a central.
- Interface Windows maximizada.

## Dados e repositório de skins
O catálogo editável está em `data/skins/catalog.json`. Para adicionar uma entrada, mantenha os campos `id`, `name`, `category`, `weapon`, `finish` e `rarity`. Categorias aceitas: `Armas`, `Facas`, `Luvas`, `Agentes`.

## Onde ficam as preferências
`%LOCALAPPDATA%\NT-AI-BOT\skin-settings.json`

Backups:
`%LOCALAPPDATA%\NT-AI-BOT\SkinBackups`

## Limite técnico importante
Este módulo organiza e salva preferências visuais. Ele não injeta código, não lê/escreve memória do CS2, não substitui arquivos do jogo e não concede itens ao inventário Steam. A seleção ainda não aparece no modelo da arma dentro da partida. A aplicação in-game exige uma interface oficialmente suportada e validação independente; não se deve contornar Trusted Mode ou mecanismos antitrapaça.

## Build
```powershell
dotnet publish tools/NT.AI.Desktop/NT.AI.Desktop.csproj -c Release -r win-x64 --self-contained true
```
