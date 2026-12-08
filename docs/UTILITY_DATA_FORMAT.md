# Formato do catálogo de utilitárias

O arquivo `data/utilities/catalog.json` guarda lineups conhecidas para uso em partidas offline.

## Campos de cada lineup

- `map`: nome interno ou nome oficial do mapa.
- `site`: bombsite ou área relevante.
- `type`: `Smoke`, `Flashbang`, `HighExplosive` ou `Molotov`.
- `startArea`: região nomeada de onde a lineup começa.
- `targetArea`: região ou passagem que a utilitária deve afetar.
- `throwTechnique`: técnica de execução descrita em termos do jogo.
- `notes`: observações, limitações e versão do mapa.

## Qualidade dos dados

1. Não inventar lineups nem presumir que uma posição funciona em todas as versões do mapa.
2. Registrar somente dados verificados em treino offline.
3. Anotar se a lineup exige salto, corrida ou outro movimento específico do jogo.
4. Revalidar os dados quando o mapa receber atualização.
5. Começar com poucas lineups confiáveis antes de ampliar o catálogo.

O catálogo está vazio intencionalmente. Os modelos de código já permitem armazenar e pesquisar lineups, mas ainda não há um conjunto de dados validado incluído.
