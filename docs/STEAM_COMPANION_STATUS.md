# NT Steam Companion — estado do protótipo

## O que esta primeira versão faz

- Detecta o processo local `cs2.exe` quando o Windows permite consultar seu caminho.
- Tenta localizar a pasta de configurações `game/csgo/cfg` a partir do executável.
- Cria arquivos ZIP de backup dessa pasta em `%LOCALAPPDATA%/NT-AI-BOT/SteamConfigBackups`.
- Restaura o backup mais recente copiando os arquivos de volta, sem apagar arquivos extras que tenham sido criados depois.

## O que não faz

- Não substitui arquivos binários, scripts internos ou dados protegidos do CS2.
- Não modifica memória do jogo, não injeta código e não contorna Trusted Mode ou VAC.
- Não controla bots e não substitui a IA nativa.
- A detecção depende de o Windows permitir acesso ao caminho do processo e da estrutura de pastas esperada.

## Segurança do backup

Este protótipo protege somente a pasta de configurações `cfg`. Ele não é um backup integral do jogo. O usuário deve fechar o CS2 antes de restaurar configurações para evitar que o jogo sobrescreva arquivos durante a sessão.

## Próximas etapas

1. Validar compilação e execução em Windows.
2. Testar detecção em diferentes instalações Steam.
3. Acrescentar seleção manual da pasta quando a detecção automática falhar.
4. Acrescentar histórico e verificação SHA-256 dos backups.
5. Continuar a pesquisa de interfaces oficialmente suportadas para o modo Treinamento, sem prometer controle de bots antes de uma prova técnica.
