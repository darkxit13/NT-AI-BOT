# Arquitetura — NT AI BOT

## Camadas
1. **NT.AI.Core**: lógica pura, testável sem executar CS2.
2. **Game Adapter (futuro)**: recebe eventos e estado do servidor.
3. **Bot Actuator (futuro)**: traduz decisões em ações permitidas pela API.
4. **Map Knowledge (futuro)**: pontos de interesse, rotas e dados de utilitárias.

## Ciclo futuro
Estado observado -> validação de informação -> avaliação tática -> decisão -> ação -> avaliação do resultado.

## Limites
O núcleo não presume que plugins possam comandar qualquer bot. A API real de controle, navegação e utilitárias precisa ser confirmada em servidor de testes. Não usar informação oculta de adversários.
