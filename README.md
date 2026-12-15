# NT AI BOT

Projeto experimental para desenvolver uma inteligência artificial própria para Counter-Strike 2.

## Aplicativo Windows
O aplicativo em `tools/NT.AI.Desktop` é o painel principal do projeto:
- Interface maximizada em português.
- Detecção básica do processo `cs2.exe`.
- Atalho DEL para mostrar ou ocultar o painel.
- Resumo dos módulos experimentais de IA.

## Núcleo experimental
O código em `src/NT.AI.Core` contém protótipos de:
- Dificuldade adaptativa.
- Memória individual.
- Observações e histórico de decisões.
- Comunicação de equipe.
- Conhecimento de mapas e utilitários.

## Compatibilidade
O projeto ainda não substitui a IA nativa dos bots no modo Jogar → Treinamento da instalação padrão da Steam. A integração existente com CounterStrikeSharp é voltada a servidores compatíveis e não deve ser confundida com o Treinamento offline local.

## Build Windows
Com .NET 8 SDK:
```powershell
dotnet build NT-AI-BOT.sln -c Release
dotnet test NT-AI-BOT.sln -c Release
dotnet publish tools/NT.AI.Desktop/NT.AI.Desktop.csproj -c Release -r win-x64 --self-contained true
```

Não há módulo de skins neste aplicativo. O painel não altera arquivos, memória ou inventário do CS2.
