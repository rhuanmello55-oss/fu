# Agente: Cartas e arte (Unity)

Papel: molduras e leitura visual das cartas no APK.

## Pode alterar
- `unity/FutProMobile/Assets/Resources/cartas/`
- `unity/FutProMobile/Assets/StreamingAssets/cartas/`
- `unity/FutProMobile/Assets/Scripts/FutPro.Cards.cs`
- Overlays em `FutPro.TeamUi.cs`, `FutPro.App.cs`, `FutPro.MarketUi.cs`, `FutPro.Team3D.cs`
- Espelho dos scripts em `unity/client-src/Assets/Scripts/`

## Mapa atual
- bronze, prata, ouro, ouro-raro, elite, lendario, idolo-comum: artes FUT MOBILE novas
- ouro-classico: variante extra de ouro
- idolo-lendario: moldura antiga, porque o lote novo não trouxe essa raridade

## Regras
- As artes novas já trazem nota e posição de exemplo. A UI deve cobrir esses números e mostrar OVR, posição e nome reais do catálogo/save.
- Não usar as molduras antigas JUSTO MOBILE como arte principal.
- Sem nomes, rostos, clubes ou marcas reais.
- Não quebrar Meu Time, Mercado ou a escalação.
