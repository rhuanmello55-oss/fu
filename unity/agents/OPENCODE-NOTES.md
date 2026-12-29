# Notas do OpenCode — revisão dos agentes auxiliares

- Data: 2026-12-27
- Fonte: OpenCode CLI `opencode v2.6.7`
- Executável: `C:\Users\rhuan\AppData\Roaming\rune-opencode.stable\cli\2.6.7-x64-28499b3e75ea\opencode-cli.exe`
- Comando: `opencode run --title "FUT PRO helper-agent review"`
- Modelo informado pelo CLI: `nvidia/nemotron-3.5-lightning-30b-a3b`
- Pedido: revisão curta dos papéis Home UI, Cards, Build/Test e Coordination
- O OpenCode leu os guias já existentes em `unity/agents/` antes de responder.

## Resposta do OpenCode

# Revisão de Papéis de Agentes — Futebol Pro Mobile

## 1. Home UI

**Objetivo**: Tela inicial e navegação do cliente Unity (nativo). Layout com UI real (Canvas, botões, TMP), exibindo moedas do jogo (coins, gems, footPoints) do `SaveGame.Current`, com conteúdo original (sem nomes/rostos/clubes reais).

**O que pode alterar**
- Scripts C#: `FutPro.Home.cs`, `FutPro.HomePremium.cs`, `FutPro.HomeChrome.cs`
- Composição da layout: topo (perfil, moedas, inbox, ajustes), trilho esquerdo (Início, Inbox, Mercado, Troféus, Loja), centro (vitrine/carrossel JOGAR), direita (Meu Time — OVR, formação, 11 cartas, entrosamento), base (Eventos, Divisões Rivais, Loja), faixa inferior (ticker local)

**O que não pode alterar**
- Pastas da versão web: `/logica`, `/telas`, `/cartas`
- `symbol.png` recusado, APK, instalação, desinstalação, save do aparelho
- Scripts e artes de outras áreas (cartas, lógica)
- Foto/print de referência como fundo

**Riscos de conflito**: Outro worker pode estar implementando a home, instalando cartas ou gerando APK simultaneamente. Risco de disputar scripts C# e Resources da home.

**Recomendações práticas**
1. Aguardar o worker da home terminar antes de alterar scripts da home
2. Usar o layout apenas como referência de composição, não como asset visual copiado

---

## 2. Cards

**Objetivo**: Molduras e leitura visual das cartas no APK. Orientar as molduras FUT MOBILE no cliente Unity, garantindo que OVR, posição e nome apareçam corretamente do catálogo/save.

**O que pode alterar**
- Recursos em `unity/Resources/cartas/` e `StreamingAssets/cartas/`
- Script `FutPro.Cards.cs` e overlays (`FutPro.TeamUi.cs`, `FutPro.App.cs`, `FutPro.MarketUi.cs`, `FutPro.Team3D.cs`)
- Nomes de arquivos esperados pelas raridades (bronze, prata, ouro, ouro-raro, elite, lendario, idolo-comum, ouro-classico)
- Mapas de raridade via `Catalog.FrameOf`

**O que não pode alterar**
- Pastas da versão web: `/logica`, `/telas`, `/cartas`
- Quebrar Meu Tempo, Mercado ou a escalação
- Usar molduras JUSTO MOBILE como arte principal depois que FUT MOBILE estiverem no APK
- Criar novos arquivos de raridade que não existam no lote FUT MOBILE

**Riscos de conflito**: Outro worker pode estar instalando a arte das cartas (substituindo PNGs em Resources/StreamingAssets). Risco de copiar/recortar/substituir indevidamente enquanto outro trabalha nelas.

**Recomendações práticas**
1. Ler `CARDS.md` antes de mexer em arquivos de carta para conhecer fontes e mapa de raridade
2. Não copiar/recortar/substituir PNGs em `Resources` ou `StreamingAssets` enquanto o worker de cartas estiver trabalhando neles

---

## 3. Build/Test

**Objetivo**: Compilar, instalar e registrar o que foi visto no APK Android. Garantir que a build rode, as cartas apareçam e o save seja preservado.

**O que pode alterar**
- Versão `versionCode` em `FutProSetup.cs` e `ProjectSettings.asset` para reinstall
- Processo de build com Unity Editor `6000.7.1f1` via `FutPro.Editor.FutProSetup.BuildApkBatch`
- Ambiente: `GRADLE_USER_HOME=C:\g`, `TEMP=C:\t`, `TMP=C:\t`
- Capturas de tela via ADB/BlueStacks (home, Meu Time com cartas novas)
- Registro em `PROGRESSO.md`

**O que não pode alterar**
- Sistemas de partida, mercado ou save
- Pastas da versão web: `/logica`, `/telas`, `/cartas`
- Scripts C# de outras áreas
- APK enquanto outro worker estiver compilando/instalando
- Pastas `C:\g`, `C:\t` (temp do Gradle)

**Riscos de conflito**: Outro worker pode estar compilando ou instalando o APK simultaneamente. Risco de corrupção do save se build/install falhar/for interrompido. Conflito de lockfile do Unity.

**Recomendações práticas**
1. Verificar se ninguém está compilando antes de iniciar build (checar processos Unity/lockfile)
2. Preservar o save: nunca usar `adb uninstall`, `pm clear` nem deletar `fut-pro-mobile-save.json`

---

## 4. Coordenação

**Objetivo**: Dividir o trabalho entre os agentes Unity, garantindo que uma área ocupada não seja disputada e que todas as etapas (home, cartas, build) avancem sem conflitos.

**O que pode alterar**
- Seguir a divisão de áreas definida em `COORDENACAO.md`
- Anotar resultados em `PROGRESSO.md`
- Ler `CONTRATO.md` e `AGENTS.md` antes de começar

**O que não pode alterar**
- Pastas da versão web: `/logica`, `/telas`, `/cartas`, HTML/JS
- C#, `Resources`, `ProjectSettings` ou APK se outra tarefa já estiver ocupada
- Instalar nem desinstalar o APK nesse intervalo
- Logo recusado `symbol.png`

**Riscos de conflito**: Disputa de arquivo se mais de um worker tentar mexer na mesma área simultaneamente. Worker pode "pular" etapas se não conferir quem está trabalhando em cada área.

**Recomendações práticas**
1. Somente um worker por área de código — se a área estiver ocupada, só ler e anotar o pedido, não disputar arquivo
2. Não editar C#, Resources, ProjectSettings ou APK se essa tarefa já estiver com outro worker (consultar `AGENTS.md` e `COORDENACAO.md`)

---

## Recomendações gerais de coordenação (4-6)

1. **Comunicar início/fim** — anotar em `PROGRESSO.md` ao iniciar/trabalhar em uma área; marcar como concluído para que outros saibam que pode prosseguir.
2. **Bloqueio por área** — respeitar que apenas um agente trabalha em cada área (home, cartas, build) por vez; se ocupada, aguardar ou apenas ler/registrar.
3. **Evitar pastas compartilhadas** — `/logica`, `/telas`, `/cartas` da versão web ficam totalmente fora deste fluxo Unity; não mexer sob nenhuma circunstância.
4. **Preservar o save** — builds e instalações devem cuidar de não apagar ou limpar o save do aparelho (`fut-pro-mobile-save.json`).
5. **Usar guias oficiais** — sempre conferir `home-ui.md`, `cards-art.md`, `build-test.md`, `README.md` e os arquivos helper antes de agir; foram escritos para evitar conflitos.
6. **Symbol.png proibido** — o logo em `unity/FutProMobile/Assets/Resources/Menu/Home/symbol.png` nunca deve ser usado; ele é recusado para monetização.

## Correções de transcrição
- No texto original do OpenCode apareceu `Meu Tempo`; o nome correto da tela é `Meu Time`.
- O caminho das cartas no cliente Unity é `unity/FutProMobile/Assets/Resources/cartas/` e `unity/FutProMobile/Assets/StreamingAssets/cartas/`, não `unity/Resources/cartas/`.
