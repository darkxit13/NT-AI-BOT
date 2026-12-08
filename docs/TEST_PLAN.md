# Plano de testes do NT AI BOT

Nenhum módulo é considerado pronto até passar por testes automatizados e validação dentro de uma partida local.

## Testes unitários prioritários

### Decisão
- Estado nulo deve ser rejeitado.
- Ameaça ao objetivo e aliado precisando de suporte deve priorizar suporte.
- Posição comprometida deve sugerir recuo para cobertura.
- Equipe dividida com rotação segura deve sugerir regroup.

### Memória
- Respeitar o limite máximo de experiências.
- Ignorar resultados desconhecidos nas taxas de vitória.
- Retornar null quando não houver resultados conhecidos.
- O consultor deve usar fallback quando não houver histórico suficiente.

### Utilitárias
- Rejeitar cadastro sem mapa ou regiões.
- Evitar duplicatas.
- Filtrar por mapa, tipo e bombsite.
- Não sugerir utilitária que o bot não possui.

### Conhecimento de mapas
- Exigir que as regiões existam antes de cadastrar uma conexão.
- Rejeitar custo nulo, negativo ou não finito.
- Filtrar conexões por mapa e região inicial.

### Equipe e papéis
- Verificar cada condição de escolha de plano coletivo.
- Garantir que cada papel tenha parâmetros dentro do intervalo de 0 a 1.

## Testes de integração futuros

1. Iniciar servidor local de CS2 em ambiente offline.
2. Conectar o adaptador e confirmar leitura do estado da partida.
3. Confirmar que o bot só recebe informações que um jogador poderia obter legitimamente.
4. Executar uma ação simples e observar o resultado.
5. Repetir em mapas e situações diferentes.
6. Registrar erros, desempenho e decisões inesperadas.

## Critério de aprovação

- Build sem erros.
- Todos os testes automatizados passando.
- Sem exceções inesperadas em partidas de teste.
- Comportamento reproduzível e logs suficientes para investigar falhas.
