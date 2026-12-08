# Pesquisa inicial de integração com CS2

## Caminho técnico avaliado

O projeto está em C# e usa .NET 8. Uma opção coerente para investigar é o CounterStrikeSharp, um framework de plugins do lado do servidor para Counter-Strike 2.

Documentação oficial:
- Getting started: https://docs.cssharp.dev/docs/guides/getting-started
- Hello World plugin: https://docs.cssharp.dev/docs/guides/hello-world-plugin.html
- Repositório: https://github.com/roflmuffin/CounterStrikeSharp

## O que a documentação confirma

- CounterStrikeSharp é uma camada de plugins C# executada no servidor CS2.
- A instalação documentada usa Metamod:Source e CounterStrikeSharp.
- O guia de plugin usa .NET 8.
- A API documenta eventos de jogo, listeners, timers, informações do servidor e acesso a propriedades de entidades.

## O que ainda NÃO está confirmado

A documentação consultada não comprova que um plugin consiga substituir ou comandar integralmente a IA dos bots nativos do CS2, controlar toda a navegação deles ou reproduzir qualquer ação de jogador.

Por isso, não devemos prometer que o NT AI BOT já vai controlar os bots padrão. Primeiro precisamos fazer uma prova técnica pequena no servidor local e verificar quais operações a API realmente permite.

## Arquitetura proposta

1. Adaptador CounterStrikeSharp: recebe eventos e estado permitido do servidor.
2. Contrato GameObservation: converte dados do servidor para modelos independentes do jogo.
3. NT.AI.Core: escolhe uma intenção tática.
4. Camada de execução: só será implementada depois de confirmar uma API segura e suportada para a ação pretendida.
5. Testes: valida cada etapa em servidor offline.

## Regra contra informação privilegiada

O núcleo deve receber apenas informações que o bot poderia legitimamente observar: visão direta, sons recentes ou comunicação de equipe. Não deve receber posições ocultas de adversários por meio de dados administrativos do servidor.

## Prova técnica futura

O primeiro plugin deve apenas carregar, registrar sua versão e observar um evento simples de rodada. Depois disso, podemos testar a leitura de informações públicas e, só então, investigar formas suportadas de interação com bots.

## Requisitos que dependem de PC

A documentação oficial exige um servidor CS2, Metamod:Source, CounterStrikeSharp e ambiente .NET para compilar e testar o plugin. Essas etapas ficam para quando houver acesso ao PC.
