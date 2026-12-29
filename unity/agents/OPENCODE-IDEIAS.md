# Ideias do OpenCode — home e overlay das cartas

- Data: 2026-12-27
- Fonte: OpenCode CLI `opencode v2.6.7`
- Executável: `C:\Users\rhuan\AppData\Roaming\rune-opencode.stable\cli\2.6.7-x64-28499b3e75ea\opencode-cli.exe`
- Comando: `opencode run --auto --title "FUT PRO home and card ideas"`
- Modelo informado pelo CLI: `nvidia/nemotron-3.5-lightning-30b-a3b`
- Pedido: ideias práticas de UI/implementação da home e do overlay das cartas (OVR gravado na arte vs dados vivos)
- O OpenCode respondeu. Não editou arquivos do projeto nesta consulta.

## Resposta do OpenCode

# Futebol Pro Mobile – UI & Implementation Ideas (Unity – Mobile, Landscape)

## 1) Home-Screen (Canvas) – 6-8 practical ideas

1. **Modular rail-plus-center hierarchy** — Vertical/Horizontal Layout Group for the left rail (Inicio, Inbox, Mercado, Trofeus, Loja). Each button is a child with Button + TMP. Rail width fixed (e.g. 120 px), anchored left, respecting `Screen.safeArea`. Canvas Screen Space Overlay; Layout Group avoids hard-coded gaps.

2. **Top profile bar** — Thin bar (~80 px) with profile image, name, and fictional currencies Coins / Gems / FootPoints as Icon + TMP. Canvas Group for fade. Original currency sprites. TMP dynamic font for small phones.

3. **Center fictional-players carousel** — Horizontal Scroll Rect or Grid showing 3–5 cards. New FUT MOBILE frames as Mask over a placeholder. Horizontal Layout Group + Content Size Fitter. Mask/clip so baked OVR/position underneath is covered.

4. **Meu Time panel (right)** — Vertical panel ~180 px, starting XI as small card thumbnails. Each thumbnail Button opens player detail. Grid Layout Group. Anchor right, respect safe-area.

5. **Bottom navigation** — Eventos/Jornada, Divisões Rivais, Loja. Large icons + labels. Sit above bottom safe-area / home indicator. Canvas Group for highlight on new event.

6. **News ticker** — Horizontal TMP moving with a Coroutine, fed by local JSON/ScriptableObject. Subtle alpha. Loop `anchoredPosition`.

7. **Dynamic safe-area** — At runtime read `Screen.safeArea` and CanvasScaler reference resolution. Adjust rail and bottom bar offsets so notch/round displays do not clip UI.

8. **Theme ScriptableObject** — Colors for rail, buttons, currency icons, ticker. Optional day/night. Shared TMP styles.

## 2) Card overlay – covering baked OVR/position and showing live data

A. **Frame + overlay** — Frame Image on top of interior; child TMP for live OVR, name, position.

B. **Live OVR TMP** — Overwrite baked OVR with TMP sized to the OVR well. Update from player/save data.

C. **Position under the name** — Smaller position line. OpenCode suggested GK/DEF/MID/ATT; this project uses GOL/ZAG/LAT/VOL/MEI/ATA.

D. **Rarity contrast plate** — Solid/gradient plate behind live numbers, hue by rarity (bronze, prata, ouro, elite, lendario, idolo). Keep frame visible.

E. **Tap popup** — On tap, show live stats (overall, age, fictional club, attributes). Canvas Group + animation.

F. **Reuse one card prefab** — Same prefab in Meu Time, Market, and home. Bind save vs catalog. Do not make separate prefabs per screen.

G. **Upgrade animation** — Optional mask/fill animation when rarity changes. Extra, not required for the first pass.

H. **TMP shadow/outline** — Dark translucent shadow on live OVR/name so numbers stay readable on bronze and gold frames.

## 3) Risks to avoid

1. Baked OVR/position showing through. Always cover the baked well with an opaque plate, then paint live TMP.
2. Real faces, crests, FIFA/EA branding.
3. Rejected gold shield logo. Do not reuse it, even as decoration.
4. Hard-coded positions that clip on some phones. Use safe-area.
5. Currency icons that look like real-money or gambling symbols. Keep original football-game icons.
6. Long fictional names overflowing. TMP best-fit or ellipsis.
7. Too many Canvas Group animations on low-end phones.
8. Bottom bar clipped by home indicator.

### Hierarchy sketch from OpenCode

```
Canvas (Screen Space – Overlay, Scale With Screen Size)
└─ SafeArea
    ├─ Top Profile Bar (profile, name, coins, gems, footPoints)
    ├─ News Ticker
    ├─ Left Rail (Inicio, Inbox, Mercado, Trofeus, Loja)
    ├─ Center Player Carousel (card prefab + live overlay)
    ├─ Meu Time Panel (same card prefab)
    └─ Bottom Nav (Eventos/Jornada, Divisões Rivais, Loja)
```

## Filtro para o worker Unity

Usar:
- Safe-area + hierarquia Canvas (trilho, topo, centro, Meu Time, base, ticker).
- Moedas só `coins`, `gems`, `footPoints`.
- Um prefab de carta reutilizado na home, Meu Time e Mercado.
- Placa opaca por cima do OVR/posição gravados na arte, depois TMP vivo.
- Sombra/contorno no TMP para contraste.
- Não usar o logo recusado `Menu/Home/symbol.png`.

Ajustar ao cliente atual:
- Posições do jogo: GOL, ZAG, LAT, VOL, MEI, ATA.
- `PaintLiveCard` já cobre a área da nota com `CardArt.CoverColor` e pinta OVR/posição/sobrenome vivos. Qualquer ideia nova deve reforçar essa cobertura, não substituí-la por um Mask genérico sem conferir se a PNG tem miolo transparente.
- Paisagem 1280x720, UI real da Unity, sem print de referência como fundo.
