# NT Steam Companion — status

O protótipo separado foi removido para evitar dois aplicativos diferentes e confusão sobre a função de backup.

## Implementação atual

As funções de catálogo e backup de skins ficam na central única:

- Projeto: `tools/NT.AI.Desktop`
- Executável: `NT-AI-BOT.exe`
- Catálogo editável no GitHub: `data/skins/catalog.json`
- Preferências locais: `%LOCALAPPDATA%\\NT-AI-BOT\\skin-settings.json`
- Backups: `%LOCALAPPDATA%\\NT-AI-BOT\\SkinBackups`

O backup salva somente as seleções e os favoritos do NT Skin Catalog. Não copia nem substitui arquivos internos do CS2.

## Limite de integração

A central detecta o processo do CS2 e usa DEL para mostrar/ocultar sua própria janela. O catálogo ainda não aplica skins nos modelos dentro da partida. Isso exigiria uma integração suportada e validada pelo CS2; o projeto não tenta contornar Trusted Mode, antitrapaça ou proteções do jogo.
