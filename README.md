# NT AI BOT

Projeto experimental para Counter-Strike 2, com central Windows unificada.

## Central NT AI BOT
O aplicativo principal está em `tools/NT.AI.Desktop` e reúne:
- Catálogo de referência de skins mantido no GitHub em `data/skins/catalog.json`.
- Atualização do catálogo pela internet e catálogo local de reserva.
- Pesquisa e filtros para armas, facas, luvas e agentes.
- Favoritos e seleção preferida salvos no PC.
- Backup ZIP e restauração das preferências.
- Detecção do processo do CS2 e atalho DEL para abrir/fechar a central.
- Interface Windows maximizada.

**Importante:** o catálogo e a seleção são recursos do aplicativo. Eles ainda não aplicam skins ao modelo da arma dentro da partida offline do CS2, não concedem itens ao inventário Steam e não modificam arquivos/memória do jogo.

## Catálogo GitHub
Edite `data/skins/catalog.json` para adicionar ou atualizar entradas. Campos: `id`, `name`, `category`, `weapon`, `finish`, `rarity`. Categorias: `Armas`, `Facas`, `Luvas`, `Agentes`.

## NT AI experimental
O núcleo C# mantém protótipos de dificuldade adaptativa, memória e decisões abstratas. A integração CounterStrikeSharp é inicial e não substitui a IA nativa dos bots. O modo Jogar → Treinamento da instalação comum da Steam ainda não tem integração de controle de bots validada.

## Build Windows
Com .NET 8 SDK:
```powershell
dotnet build NT-AI-BOT.sln -c Release
dotnet test NT-AI-BOT.sln -c Release
dotnet publish tools/NT.AI.Desktop/NT.AI.Desktop.csproj -c Release -r win-x64 --self-contained true
```

O workflow do GitHub Actions compila e publica `NT-AI-BOT.exe` na Release `latest`.

## Limites técnicos
Não usar injeção, alteração de memória, substituição de arquivos protegidos ou contorno de Trusted Mode/antitrapaça. Não declarar substituição total da IA nativa ou aplicação in-game de skins até existir integração suportada e teste reproduzível.
