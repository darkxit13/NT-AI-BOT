# Arquitetura — NT AI BOT

## Objetivo

Substituição integral da lógica de decisão nativa dos bots por um cérebro NT AI independente. A substituição total é o objetivo final, não uma funcionalidade atualmente comprovada.

## Camadas

1. **NT.AI.Core:** memória, avaliação de contexto, métricas e dificuldade adaptativa, sem dependência direta do CS2.
2. **Game Observation Adapter:** recebe eventos e informações permitidas que a interface do servidor realmente disponibiliza.
3. **NT AI Brain:** transforma observações validadas em decisões abstratas, mantendo estado e memória próprios.
4. **Bot Control Adapter:** fronteira técnica para integração com os bots. Não presumir que CounterStrikeSharp ofereça controle total; a interface precisa ser descoberta e validada antes de implementar.
5. **Evaluation:** registra resultados, erros e estabilidade para testes repetíveis.

## Ciclo pretendido

Observação permitida -> validação -> atualização de memória -> avaliação de contexto -> decisão NT AI -> integração suportada -> avaliação do resultado.

## Requisitos para declarar substituição total

- Demonstrar em servidor offline que os bots gerenciados recebem decisões do NT AI.
- Demonstrar que a lógica nativa não está tomando as decisões desses bots ao mesmo tempo.
- Demonstrar estabilidade após reinício de rodada e mapa.
- Demonstrar que a IA usa apenas informações que poderia legitimamente observar.
- Ter testes automatizados e uma forma clara de desativar a integração experimental.

## Limites conhecidos

CounterStrikeSharp é uma camada de plugins do lado do servidor. Seus eventos e acesso a entidades não equivalem automaticamente a uma API completa para substituir a IA nativa, navegação e controle dos bots. A camada de controle permanece uma questão técnica em aberto até a prova no servidor.

Não anunciar nem distribuir a substituição total como pronta antes de passar por esses testes.
