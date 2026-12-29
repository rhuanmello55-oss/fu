# Coordenação dos agentes Unity

Este arquivo divide o trabalho do cliente nativo. A versão web fica de fora.

Leia `CONTRATO.md` e `AGENTS.md`. Conteúdo original. Sem dinheiro real. Sem anúncios. Sem marcas copiadas.

## Pastas
| Área | Quem mexe | Observação |
|---|---|---|
| `unity/FutProMobile` | workers do APK | Home, cartas, build |
| `unity/client-src` | espelho de leitura/cópia do cliente | Não é a versão web |
| `unity/agents` | instruções dos agentes | Não sobrescrever arquivo de outro worker |
| `/logica`, `/telas`, `/cartas`, HTML/JS | papéis da versão web | **Não alterar neste fluxo Unity** |

## Arquivos desta pasta
Já existiam, escritos pelo worker da home/cartas/APK. Não sobrescrever:
- `home-ui.md`
- `cards-art.md`
- `build-test.md`
- `README.md`

Guias auxiliares novos:
- `HOME-UI-helper.md` — pedido como `HOME-UI.md`; o Windows trata esse nome como o mesmo arquivo que `home-ui.md`
- `CARDS.md`
- `BUILD-TEST-helper.md` — pedido como `BUILD-TEST.md`; colide com `build-test.md`
- `COORDENACAO.md`

## Divisão
1. **Home UI** — layout da tela inicial com UI real da Unity. Referência só de composição. Moedas `coins`, `gems`, `footPoints`. Sem `symbol.png`.
2. **Cards** — fontes `unity/VeniceAI_*.png` e o mapa de raridade em `CARDS.md`. JUSTO MOBILE não é a arte nova.
3. **Build/teste** — Unity `6000.7.1f1`, `BuildApkBatch`, `GRADLE_USER_HOME=C:\g`, `TEMP`/`TMP=C:\t`, ADB, BlueStacks, `screencap`. Não apagar o save.
4. **Coordenação** — um worker por área de código. Se a área estiver ocupada, só leia e anote o pedido.

## Regras de convivência
- Outro worker pode estar na home, nas cartas, no APK e nestes agentes. Não dispute o mesmo arquivo.
- Não edite C#, `Resources`, `ProjectSettings` ou o APK se essa tarefa já estiver com outro worker.
- Não instale nem desinstale o APK nesse intervalo.
- Não use o logo recusado `unity/FutProMobile/Assets/Resources/Menu/Home/symbol.png`.
- Pedidos para a versão web vão para `PROGRESSO.md` pelos papéis da web. Este fluxo Unity não mexe em `/logica`, `/telas` nem `/cartas`.
