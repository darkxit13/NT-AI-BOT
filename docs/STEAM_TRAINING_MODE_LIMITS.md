# Compatibilidade com Treinamento do CS2 pela Steam

## Pedido do projeto

O alvo desejado é iniciar o CS2 pela Steam, abrir **Jogar → Treinamento** e usar a NT AI BOT na partida local, sem criar ou contratar um servidor dedicado.

## Resultado da verificação técnica

A integração existente usa CounterStrikeSharp. A documentação oficial descreve o CounterStrikeSharp como um framework de plugins **server-side**, instalado sobre Metamod:Source no servidor CS2. O procedimento oficial coloca os arquivos em `game/csgo`, altera `gameinfo.gi` e reinicia o servidor.

Fontes oficiais:
- https://docs.cssharp.dev/docs/guides/getting-started
- https://github.com/roflmuffin/CounterStrikeSharp

Essas fontes não documentam uma API suportada para um aplicativo externo assumir a IA nativa dos bots no modo Treinamento da instalação padrão da Steam. Portanto, não há base técnica suficiente para prometer que a NT AI BOT possa substituir os bots nesse modo.

## Estado real

- O plugin atual é um plugin server-side e apenas confirma o carregamento.
- O instalador atual é para servidor dedicado com Metamod:Source e CounterStrikeSharp.
- O instalador atual **não** instala a NT AI BOT no modo Treinamento padrão da Steam.
- A substituição integral da IA nativa continua sendo uma meta não comprovada.
- Não usar injeção de código, alteração de memória do processo ou contorno de mecanismos de proteção para tentar obter esse controle.

## Próximas etapas seguras

1. Manter o instalador de servidor dedicado identificado claramente como tal, sem apresentá-lo como solução para Treinamento.
2. Desenvolver separadamente uma interface local que detecte se o CS2 está aberto e mostre o estado do aplicativo, sem interferir no processo do jogo.
3. Implementar apenas recursos de comunicação e registro quando existir uma interface documentada e suportada que os exponha no modo pretendido.
4. Só anunciar compatibilidade com Treinamento depois de um teste reproduzível no CS2 padrão da Steam.

## Critério para considerar compatível

A compatibilidade exige evidência de que a integração inicia no modo Treinamento, recebe apenas dados permitidos, funciona após reiniciar a partida e não depende de alterações não suportadas no processo do jogo. Até lá, a compatibilidade deve ser marcada como **não implementada / não validada**.
