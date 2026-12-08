# Desenvolvimento pelo celular

O NT AI BOT pode avançar bastante pelo GitHub no celular. O celular serve para editar arquivos, organizar arquitetura, cadastrar dados e revisar alterações.

## O que já pode ser feito sem PC

- Criar e revisar classes C#.
- Definir os modelos de mapas e regiões.
- Cadastrar lineups de utilitárias verificadas.
- Escrever documentação e critérios de comportamento.
- Preparar testes automatizados para executar depois.

## O que depende de um PC com CS2

- Instalar o SDK do .NET 8 e compilar a solução.
- Executar testes e corrigir erros encontrados pelo compilador.
- Instalar um servidor local de CS2 e o framework de plugins escolhido.
- Testar eventos, leitura do estado da partida e execução de ações dentro do jogo.
- Medir desempenho e validar o comportamento dos bots em partidas offline.

## Regra de desenvolvimento

Não marcar uma funcionalidade como pronta só porque a classe foi escrita. Ela só será considerada validada depois de compilar, passar nos testes e funcionar em uma partida local.

## Próximas etapas

1. Completar os modelos de decisão e memória.
2. Criar testes unitários para cada módulo.
3. Escolher e validar a integração técnica com o servidor CS2.
4. Implementar um adaptador que forneça apenas informações legítimas da partida.
5. Testar primeiro uma ação simples em servidor local, depois ampliar gradualmente.
