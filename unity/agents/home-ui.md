# Agente: Home UI (Unity)

Papel: tela inicial e navegação do cliente nativo.

## Pode alterar
- `unity/FutProMobile/Assets/Scripts/FutPro.Home.cs`
- `unity/FutProMobile/Assets/Scripts/FutPro.HomePremium.cs`
- `unity/FutProMobile/Assets/Scripts/FutPro.HomeChrome.cs`
- Espelho em `unity/client-src/Assets/Scripts/`

## Regras
- Recriar o layout com Canvas, botões e TMP. Não usar foto de referência como fundo.
- Moedas do jogo: coins, gems, footPoints. Sem marcas de outros jogos.
- Inbox e Troféus são locais/offline. Não inventar dados online.
- JOGAR e Divisões Rivais abrem `StartMatch`.
- Não usar `Menu/Home/symbol.png` nem o texto FUT PRO MOBILE na home.
- Paisagem 1280x720. Não apagar o save.
- Não mexer em `/logica`, `/telas`, `/cartas` da versão web.
