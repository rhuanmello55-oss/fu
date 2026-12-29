# FUT PRO MOBILE — cliente Unity

Este é o cliente nativo Android. O jogo web original permanece na raiz do projeto e não foi substituído.

## O que este cliente já faz

- Abre com splash e ícone próprios.
- MEU TIME tem as abas STARTING 11, PLAYERS e SKILL BOOSTS, com 3 escalações, química, travas e o catálogo real.
- O topo mostra energia, Foot Coins, gemas e Foot Points. Foot Coins são as moedas do save.
- A loja abre pacotes Bronze, Prata e Ouro com moedas fictícias.
- O mercado permite buscar cartas do catálogo, dar lance, comprar na hora, anunciar uma carta e propor troca. A taxa de venda é 10%. Tudo usa moedas fictícias.
- A partida 3D roda em paisagem, com joystick, chute, passe, enfiada, correr, desarme e troca.
- Salva progresso em arquivo local do aparelho.
- Tem qualidade Baixa/Média/Alta, FPS 30/45/60, escala de interface e volume.

## O que ainda falta para o jogo final

- Modelo humano rigado original e retarget das animações de `download/`.
- Áudio gravado de estádio, chute e torcida.
- Campanha e eventos no cliente nativo.
- Versão iOS.

## Build

O Editor precisa da licença Unity Personal ativa. No Windows, o cache do Gradle deve ficar num caminho curto:

```
$env:GRADLE_USER_HOME = "C:\g"
unity run ".\unity\FutProMobile" -- -nographics -executeMethod FutPro.Editor.FutProSetup.BuildApkBatch
```

APK de teste: `unity/FutProMobile/Builds/Android/FutProMobile-dev.apk`
AAB: `unity/FutProMobile/Builds/Android/FutProMobile.aab`

Pacote: `com.futpro.mobile`
