# NT AI BOT

Inteligência artificial experimental para bots em partidas offline de Counter-Strike 2.

## Objetivo principal

O objetivo final do NT AI BOT é substituir integralmente a lógica de decisão da IA nativa dos bots por uma inteligência própria, independente e adaptativa.

A IA deverá manter memória individual, interpretar observações legítimas do jogo, considerar o desempenho da partida e adaptar gradualmente o nível de desafio. A arquitetura também prevê comunicação de equipe baseada em mensagens e marcações que o adaptador realmente consiga observar.

**Isso é uma meta de desenvolvimento, não uma capacidade já implementada.** O projeto atual ainda não substitui a IA nativa nem controla integralmente os bots.

## Estado atual

**Versão:** 0.7 — núcleo experimental e integração inicial.

O repositório contém uma biblioteca C# independente do jogo com protótipos de decisão, dificuldade adaptativa, métricas de desempenho, memória, histórico de decisões, coordenação, papéis e conhecimento abstrato de mapas. Também há testes iniciais e um contrato para receber observações do servidor.

O plugin CounterStrikeSharp atual apenas confirma seu carregamento. Ele ainda não assume o controle dos bots.

## Módulos atuais

- AdaptiveDifficulty.cs: ajuste gradual do desafio a partir de métricas observadas.
- DecisionEngine.cs: decisões abstratas a partir do estado recebido.
- PlayerPerformance.cs: métricas de desempenho.
- BotMemory.cs e MemoryAdvisor.cs: memória limitada e consulta de experiências.
- DecisionHistory.cs: histórico limitado e explicável de decisões.
- TeamTactics.cs: coordenação abstrata entre agentes.
- BotRole.cs: perfis de comportamento.
- MapKnowledge.cs: regiões e conexões abstratas de mapas.
- GameObservation.cs: contrato de observações para o adaptador futuro.
- TeamCommunication.cs: registra mensagens e marcações recebidas, filtrando eventos da equipe configurada.
- src/NT.AI.Plugin: plugin inicial CounterStrikeSharp que registra o carregamento.
- tools/NT.Steam.Companion: protótipo independente para detectar o CS2 e fazer backup/restauração da pasta de configurações `cfg`.
- tests/NT.AI.Core.Tests: testes unitários iniciais.

## Arquitetura pretendida

1. **Observação:** adaptador recebe somente eventos e informações que a API realmente disponibiliza.
2. **Validação:** dados incompletos ou não confiáveis são descartados.
3. **Cérebro NT AI:** memória, avaliação de contexto e dificuldade adaptativa funcionam fora da IA nativa.
4. **Integração de controle:** camada separada que só poderá ser implementada após confirmar uma interface suportada para assumir o controle dos bots.
5. **Avaliação:** resultados são medidos e usados para ajustar o desafio de forma gradual.

## Companion para o CS2 padrão da Steam

O NT Steam Companion é um protótipo separado. Ele tenta detectar `cs2.exe` e permite criar/restaurar backups da pasta `game/csgo/cfg`. Ele não altera arquivos internos do jogo, não instala plugins na partida local e não controla os bots. O backup é somente das configurações, não do jogo inteiro. Consulte [docs/STEAM_COMPANION_STATUS.md](docs/STEAM_COMPANION_STATUS.md).

## Compatibilidade com Treinamento da Steam

O modo desejado é **Jogar → Treinamento** na instalação comum do CS2 pela Steam. Essa compatibilidade ainda não está implementada nem validada. O CounterStrikeSharp é uma estrutura de plugins do lado do servidor e sua documentação oficial não comprova uma API suportada para substituir a IA nativa dos bots na partida local padrão. Consulte [docs/STEAM_TRAINING_MODE_LIMITS.md](docs/STEAM_TRAINING_MODE_LIMITS.md) antes de instalar.

## Requisitos e limitações

- O instalador atual destina-se somente a um servidor CS2 dedicado com Metamod:Source e CounterStrikeSharp já instalados. Ele valida as pastas antes de copiar arquivos e não cria uma instalação de servidor falsa.
- A instalação comum do CS2 pela Steam, usada para partidas offline locais, não aceita este plugin de servidor diretamente. Portanto, este EXE ainda não instala NT AI BOT nessa modalidade.

- .NET 8 SDK para compilar o núcleo e executar os testes.
- Servidor CS2 de teste e ambiente compatível para validar integração.
- A documentação do CounterStrikeSharp confirma eventos, listeners, timers e acesso a propriedades de entidades, mas isso não comprova por si só a substituição integral da IA nativa.
- Não declarar substituição total concluída até que um teste no jogo demonstre que os bots estão sob controle exclusivo do NT AI.
- Não usar dados ocultos que os bots não poderiam observar legitimamente.

## Compilar e testar

```bash
dotnet build
dotnet test
```

## Roadmap

1. Validar o núcleo e os testes automatizados.
2. Confirmar a captura de eventos e observações permitidas pelo adaptador.
3. Definir uma interface independente para o cérebro NT AI.
4. Investigar e validar, em servidor offline, se existe uma interface suportada que permita assumir integralmente o controle dos bots.
5. Implementar a integração somente após essa prova técnica.
6. Testar estabilidade, desempenho e adaptação em partidas offline.

## Desenvolvimento pelo celular

É possível editar código e documentação pelo GitHub no celular. Compilação, testes de integração e validação no jogo exigem um PC com o ambiente de desenvolvimento e CS2.

## Aviso de estado

Nenhum módulo deve ser considerado validado apenas por ter sido escrito. A substituição total da IA nativa é o objetivo do projeto e ainda não foi demonstrada no jogo.
