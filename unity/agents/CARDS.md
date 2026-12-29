# Agente auxiliar: CARDS

Papel: orientar as molduras FUT MOBILE no cliente Unity. Enquanto outro worker estiver instalando a arte das cartas, **não copie, não recorte e não substitua** PNGs em `Resources` ou `StreamingAssets`.

Leia `CONTRATO.md`. Conteúdo original. Sem rostos, clubes ou marcas reais.

## Fontes aprovadas
As artes novas estão na pasta `unity/`, com prefixo `VeniceAI_`:

| Raridade | Arquivo fonte |
|---|---|
| bronze | `unity/VeniceAI_uF_pbYbF5OQOao_0.png` |
| prata | `unity/VeniceAI_uF_pbYbF5OQOao_1.png` |
| ouro (`ouro-comum`) | `unity/VeniceAI_h3qPDyCEzmvPN0_1.png` |
| ouro, variante OURO | `unity/VeniceAI_h3qPDyCEzmvPN0_0.png` |
| elite | `unity/VeniceAI_h3qPDyCEzmvPN0_2.png` |
| lendario | `unity/VeniceAI_h3qPDyCEzmvPN0_3.png` |
| idolo comum (`idolo-comum`) | `unity/VeniceAI_jK1GZxnk7bQCks_0.png` |
| ouro raro (`ouro-raro`) | `unity/VeniceAI_jK1GZxnk7bQCks_1.png` |

A variante OURO (`h3qPDyCEzmvPN0_0`) é arte extra de ouro. No cliente ela aparece como `ouro-classico` quando o worker da arte a tiver instalado. Não invente um arquivo `idolo-raro` novo: o lote FUT MOBILE não trouxe essa raridade.

## Destino no APK (depois da instalação)
- `unity/FutProMobile/Assets/Resources/cartas/`
- `unity/FutProMobile/Assets/StreamingAssets/cartas/`
- Nomes esperados: `bronze`, `prata`, `ouro`, `ouro-raro`, `elite`, `lendario`, `idolo-comum`, `ouro-classico`
- `idolo-lendario` pode continuar sendo a moldura antiga, porque não há fonte nova para `idolo-raro`

Mapeamento de código (somente leitura): `Catalog.FrameOf` em `FutPro.Catalog.cs`.

## Arte antiga
As molduras JUSTO MOBILE **não** são a arte nova. Não as use como visual principal depois que as FUT MOBILE estiverem no APK.

## Dados vivos na carta
As artes novas já trazem nota e posição de exemplo. A UI deve cobrir esses números e mostrar OVR, posição e nome reais do catálogo/save (`CardArt.HasBakedStats`, `PaintLiveCard` em `FutPro.Cards.cs`). `idolo-raro` / `idolo-lendario` segue o fluxo da moldura antiga.

Não quebre Meu Time, Mercado ou a escalação.

## Não mexer
- Pastas web: `/logica`, `/telas`, `/cartas`
- `home-ui.md`, `cards-art.md`, `build-test.md` já existentes
- Save, APK, `ProjectSettings`
- Logo recusado `Menu/Home/symbol.png`
