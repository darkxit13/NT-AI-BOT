# NT AI BOT

Inteligência artificial experimental para bots em partidas offline de Counter-Strike 2.

## Objetivo
Desenvolver bots com comportamento inspirado em jogadores competitivos, decisões contextualizadas, trabalho em equipe e dificuldade adaptativa.

## Estado atual
**Versão:** 0.1 — fundação do projeto.

Este repositório contém o núcleo de decisão inicial e modelos independentes do jogo. Ainda não é um bot funcional dentro do CS2. A integração exige um servidor compatível e testes da API disponível.

## Arquitetura
- `src/NT.AI.Core`: lógica independente de jogo.
- `docs`: arquitetura e próximos passos.

## Requisitos
- .NET 8 SDK para compilar o núcleo.

## Compilar
```bash
dotnet build
```

## Roadmap
1. Núcleo de decisão e dificuldade adaptativa.
2. Modelo de estado da partida e eventos.
3. Memória curta e avaliação de desempenho.
4. Estratégias de equipe e conhecimento de mapas/utilitárias.
5. Adaptador de servidor CS2 e testes offline.

## Aviso
O projeto está em desenvolvimento. A biblioteca de inteligência, por si só, não controla bots do CS2 até que exista uma integração funcional com o jogo.
