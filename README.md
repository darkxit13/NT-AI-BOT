# NT AI BOT

Inteligência artificial experimental para bots em partidas offline de Counter-Strike 2.

## Objetivo

Desenvolver bots com comportamento inspirado em jogadores competitivos, decisões contextualizadas, trabalho em equipe, conhecimento de mapas e utilitárias e dificuldade adaptativa.

## Estado atual

**Versão:** 0.2 — núcleo tático em desenvolvimento.

O repositório contém uma biblioteca C# independente do jogo com protótipos de decisão, dificuldade adaptativa, desempenho, memória, coordenação de equipe, papéis táticos e conhecimento de mapas/utilitárias.

**Ainda não é um bot funcional dentro do CS2.** O código ainda precisa ser compilado, testado e conectado a uma integração compatível com o servidor do jogo.

## Módulos atuais

- AdaptiveDifficulty.cs: ajuste gradual de dificuldade a partir de métricas observadas.
- DecisionEngine.cs: decisões básicas a partir do estado da partida.
- PlayerPerformance.cs: métricas de desempenho do jogador.
- BotMemory.cs: memória limitada de experiências recentes.
- MemoryAdvisor.cs: consulta resultados anteriores para sugerir ações.
- TeamTactics.cs: seleção de planos coletivos.
- BotRole.cs: perfis de comportamento por função tática.
- MapKnowledge.cs: regiões e conexões nomeadas de mapas.
- UtilityKnowledge.cs: cadastro e busca de lineups.
- UtilityPlanner.cs: seleção de utilitária cadastrada conforme a necessidade tática.

## Arquitetura

- src/NT.AI.Core: lógica independente do jogo.
- docs/ARCHITECTURE.md: visão geral da arquitetura.
- docs/MOBILE_DEVELOPMENT.md: o que pode ser preparado pelo celular e o que exige PC.

## Requisitos

- .NET 8 SDK para compilar o núcleo.

## Compilar (quando estiver no PC)

```bash
dotnet build
```

## Roadmap

1. Revisar e validar os modelos atuais.
2. Criar testes automatizados para decisões, memória e utilitárias.
3. Pesquisar e validar a integração técnica com um servidor local de CS2.
4. Implementar um adaptador para ler o estado permitido da partida.
5. Implementar execução controlada de ações e testar em partidas offline.
6. Ampliar os dados de mapas e lineups com informações verificadas.

## Desenvolvimento pelo celular

É possível criar código, documentação e dados pelo GitHub no celular. Compilação, testes de integração e partidas de validação exigem um PC com o ambiente de desenvolvimento e CS2.

## Aviso

Nenhum módulo deve ser considerado validado apenas por ter sido escrito. A biblioteca de inteligência, por si só, não controla bots do CS2 até que exista uma integração funcional e testada com o jogo.
