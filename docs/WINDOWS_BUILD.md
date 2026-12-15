# Compilacao para Windows

O workflow `.github/workflows/build-windows.yml` compila o plugin para .NET 8 e publica um pacote ZIP com o instalador `Setup.exe` e a pasta `plugin`.

O instalador copia os arquivos publicados para a pasta de plugins do CounterStrikeSharp informada pelo usuario.

A compilacao e experimental. O plugin atual apenas registra o carregamento; ainda nao implementa leitura do chat, marcações ou controle dos bots. O pacote so deve ser distribuido depois que o GitHub Actions terminar com sucesso e o artefato for validado.


## Limitação do instalador

O instalador exige a raiz de um servidor CS2 dedicado que já contenha `game/csgo/addons/metamod` e `game/csgo/addons/counterstrikesharp`. Se essas pastas não existirem, ele cancela sem criar diretórios nem copiar arquivos. A instalação comum do CS2 pela Steam não é um destino válido para este plugin de servidor. O plugin atual também não substitui a IA nativa dos bots.
