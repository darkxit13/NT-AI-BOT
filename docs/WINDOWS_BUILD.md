# Compilacao para Windows

O workflow `.github/workflows/build-windows.yml` compila o plugin para .NET 8 e publica um pacote ZIP com o instalador `Setup.exe` e a pasta `plugin`.

O instalador copia os arquivos publicados para a pasta de plugins do CounterStrikeSharp informada pelo usuario.

A compilacao e experimental. O plugin atual apenas registra o carregamento; ainda nao implementa leitura do chat, marcações ou controle dos bots. O pacote so deve ser distribuido depois que o GitHub Actions terminar com sucesso e o artefato for validado.
