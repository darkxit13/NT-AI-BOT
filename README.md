# NT AI BOT

Projeto experimental para desenvolver ferramentas de IA relacionadas ao Counter-Strike 2.

## Aplicativo Windows

O aplicativo principal está em `tools/NT.AI.Desktop` e atualmente oferece:
- Janela maximizada, redimensionável e com tamanho mínimo.
- Detecção básica do processo `cs2.exe`.
- Atalho global DEL para ocultar ou reabrir o painel.
- Exibição do estado de detecção do CS2 e dos módulos experimentais.

O painel é um aplicativo auxiliar externo. O atalho DEL mostra ou oculta a janela do NT AI BOT; ele não abre uma interface dentro do CS2.

## Núcleo experimental

O código em `src/NT.AI.Core` contém protótipos de:
- Modelo de dificuldade adaptativa.
- Memória individual e histórico de observações.
- Comunicação de equipe.
- Conhecimento de mapas e utilitários.

Esses módulos ainda precisam de integração real com o jogo. A presença do código não significa que os bots da partida já estejam usando essas funções.

## Compatibilidade com CS2

**Limitação atual:** o projeto ainda não substitui nem controla a IA nativa dos bots no modo **Jogar → Treinamento** da instalação padrão da Steam.

O plugin CounterStrikeSharp é destinado a servidores compatíveis com Metamod. O instalador legado em `tools/NT.AI.Setup` é para servidor dedicado e não deve ser usado na pasta normal do CS2 da Steam.

Não modificamos memória do jogo, não injetamos código no processo e não prometemos integração offline ainda não validada.

## Compilação Windows

Com .NET 8 SDK:
```powershell
dotnet build NT-AI-BOT.sln -c Release
dotnet test NT-AI-BOT.sln -c Release
dotnet publish tools/NT.AI.Desktop/NT.AI.Desktop.csproj -c Release -r win-x64 --self-contained true
```

A compilação automatizada do Windows gera o executável do aplicativo desktop. Uma compilação concluída com sucesso confirma build e testes automatizados, mas não comprova funcionamento dentro de uma partida real do CS2.
