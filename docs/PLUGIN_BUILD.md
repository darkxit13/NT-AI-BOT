# NT AI BOT — plugin do servidor

## Objetivo desta etapa

Este projeto gera uma biblioteca `.dll` para ser carregada pelo CounterStrikeSharp no servidor CS2.

A primeira versão é apenas uma prova de carregamento:
- declara nome, versão e descrição do plugin;
- registra uma mensagem no log quando é carregado;
- referencia o núcleo `NT.AI.Core`.

## Limitações atuais

Esta versão ainda NÃO:
- lê o chat dos jogadores;
- detecta marcações do mapa;
- envia respostas pelo chat;
- controla ou substitui os bots nativos do CS2.

Esses recursos dependem de eventos e operações realmente suportados pela API e precisam ser implementados e testados separadamente.

## Compilação

Com .NET 8 SDK instalado:

```bash
dotnet build src/NT.AI.Plugin/NT.AI.Plugin.csproj -c Release
```

A saída esperada é criada em:

```
src/NT.AI.Plugin/bin/Release/net8.0/
```

## Instalação no servidor de teste

Depois de compilar, copie os arquivos de saída necessários para a pasta de plugins do CounterStrikeSharp, dentro de uma pasta chamada `NT.AI.Plugin`. O servidor também precisa ter Metamod:Source e CounterStrikeSharp instalados e compatíveis.

Consulte a documentação oficial do CounterStrikeSharp antes de instalar ou atualizar o ambiente.

## Próxima prova técnica

1. Confirmar que o servidor carrega o plugin.
2. Confirmar quais eventos públicos de chat a versão instalada da API expõe.
3. Implementar a captura somente de mensagens da própria equipe.
4. Testar a recepção de eventos de marcação, se a API os disponibilizar.
5. Validar cada etapa no servidor offline.

Não considerar o plugin funcional até concluir os testes no servidor.
