# Agente auxiliar: HOME-UI

Arquivo pedido como `HOME-UI.md`. Neste Windows o nome colide com `home-ui.md` do outro worker, então este guia ficou em `HOME-UI-helper.md`. Não sobrescreva `home-ui.md`.

Papel: orientar a tela inicial do cliente Unity. Enquanto outro worker estiver implementando a home, instalando cartas, gerando o APK ou escrevendo agentes, **não edite** scripts C#, imagens em `Resources`, `ProjectSettings` nem o APK.

Leia `CONTRATO.md` e `AGENTS.md` antes de qualquer mudança.

## Projeto
- Raiz: `C:\Users\rhuan\Desktop\futebol pro mobile`
- Unity: `unity/FutProMobile`
- Cena da build: `Assets/Scenes/SampleScene.unity`
- Home atual: `DrawHomeMenu()` chama `DrawPremiumHome()` em `FutPro.HomePremium.cs`
- Espelho de leitura: `unity/client-src/Assets/Scripts/`

## Composição (referência só de layout)
A referência visual serve para **composição**: barra de topo, trilho lateral, vitrine, painel do time, atalhos e faixa inferior. Recrie isso com UI real da Unity (`Canvas`, `Image`, `Button`, TMP).

Não use print, foto de referência ou captura de outro jogo como fundo da tela.

Layout de paisagem já usado no cliente:
- Topo: perfil (técnico, nível, XP, clube), moedas, inbox, ajustes
- Trilho esquerdo: Início, Inbox, Mercado, Troféus, Loja
- Centro: vitrine/carrossel com botão JOGAR
- Direita: painel MEU TIME (OVR, formação, 11 cartas, entrosamento)
- Base: Eventos, Divisões Rivais, Loja
- Faixa inferior: ticker local

JOGAR e Divisões Rivais devem abrir a partida (`StartMatch`) quando essa for a regra vigente. Inbox e Troféus são locais/offline.

## Moedas do jogo
Mostre só as moedas fictícias do save:
- `coins` (Foot Coins / fut-coin)
- `gems` (gema)
- `footPoints` (Foot Points / fut-points)

Os valores vêm de `SaveGame.Current`. Sem dinheiro real, sem compra com pagamento, sem anúncio.

## Conteúdo original
- Sem nomes, rostos, clubes, escudos, ligas, uniformes ou marcas reais
- Sem FIFA, EA, Ultimate Team ou qualquer marca copiada
- Escudos e clubes são inventados
- Não use o logo recusado em `unity/FutProMobile/Assets/Resources/Menu/Home/symbol.png`
- Não coloque esse `symbol.png` na home, no ícone ou em material promocional

## Pode alterar (somente quando o worker da home tiver terminado)
- `unity/FutProMobile/Assets/Scripts/FutPro.Home.cs`
- `unity/FutProMobile/Assets/Scripts/FutPro.HomePremium.cs`
- `unity/FutProMobile/Assets/Scripts/FutPro.HomeChrome.cs`
- Artes originais da home em `Assets/Resources/Menu/Home/`, exceto o `symbol.png` recusado

## Não mexer
- Pastas web: `/logica`, `/telas`, `/cartas`, HTML/JS
- Save do aparelho (`fut-pro-mobile-save.json`)
- APK, instalação, desinstalação
- Arquivos já escritos pelo outro worker em `unity/agents/` (`home-ui.md`, `cards-art.md`, `build-test.md`, `README.md`)
