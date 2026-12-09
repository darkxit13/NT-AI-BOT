# NT AI BOT

Inteligência artificial experimental para bots em partidas offline de Counter-Strike 2.

## Objetivo

Desenvolver bots com comportamento contextualizado, trabalho em equipe, conhecimento de mapas, memória e dificuldade adaptativa.

## Estado atual

**Versão:** 0.7 — núcleo de IA, comunicação da equipe e projeto inicial de plugin.

O repositório contém uma biblioteca C# independente do jogo com protótipos de decisão, dificuldade adaptativa, desempenho, memória, histórico de decisões, coordenação de equipe, papéis táticos e conhecimento abstrato de mapas. Também há um projeto inicial de testes automatizados e um contrato para receber observações do servidor.

**Ainda não é um bot funcional dentro do CS2.** O código ainda precisa ser compilado, testado e conectado a uma integração compatível com o servidor do jogo.

## Módulos atuais

- AdaptiveDifficulty.cs: ajuste gradual de dificuldade a partir de métricas observadas.
- DecisionEngine.cs: decisões básicas a partir do estado da partida.
- PlayerPerformance.cs: métricas de desempenho.
- BotMemory.cs e MemoryAdvisor.cs: memória limitada e consulta de experiências.
- DecisionHistory.cs: histórico limitado e explicável de decisões.
- TeamTactics.cs: seleção de planos coletivos.
- BotRole.cs: perfis de comportamento.
- MapKnowledge.cs: regiões e conexões nomeadas de mapas.
- GameObservation.cs: contrato de observação para o futuro adaptador.
- TeamCommunication.cs: registra mensagens de chat e eventos de marcação recebidos, filtrando para manter apenas eventos da equipe configurada.
- src/NT.AI.Plugin: projeto inicial de plugin CounterStrikeSharp (.dll), atualmente apenas registra o carregamento.
- tests/NT.AI.Core.Tests: primeiros testes unitários.

## Arquitetura e documentação

- src/NT.AI.Core: lógica independente do jogo.
- docs/ARCHITECTURE.md: visão geral da arquitetura.
- docs/MOBILE_DEVELOPMENT.md: desenvolvimento pelo celular.
- docs/TEST_PLAN.md: plano de validação.
- docs/CS2_INTEGRATION_RESEARCH.md: pesquisa inicial sobre integração e limitações.
- docs/PLUGIN_BUILD.md: compilação, instalação de teste e limitações do plugin.

## Requisitos

- .NET 8 SDK para compilar o núcleo e executar os testes.

## Compilar e testar (quando estiver no PC)

```bash
dotnet build
dotnet test
```

## Roadmap

1. Integrar a captura de mensagens e marcações da equipe ao adaptador do servidor.
2. Revisar e validar os modelos atuais.
3. Executar os testes automatizados e corrigir falhas.
4. Fazer uma prova técnica do adaptador no servidor local.
5. Confirmar quais informações e ações são realmente suportadas pela API.
6. Validar o comportamento em partidas offline.

## Desenvolvimento pelo celular

É possível criar código, documentação e dados pelo GitHub no celular. Compilação, testes de integração e partidas de validação exigem um PC com o ambiente de desenvolvimento e CS2.

## Aviso

Nenhum módulo deve ser considerado validado apenas por ter sido escrito. A biblioteca de inteligência, por si só, não controla bots do CS2 até que exista uma integração funcional e testada com o jogo.
