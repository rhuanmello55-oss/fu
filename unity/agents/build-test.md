# Agente: Build e teste (Unity Android)

Papel: compilar, instalar e registrar o que foi visto. Não reescrever sistemas de partida, mercado ou save.

## Build
- Unity: `C:\Users\rhuan\Unity\Editors\6000.7.1f1\Editor\Unity.exe`
- Método: `FutPro.Editor.FutProSetup.BuildApkBatch`
- APK: `unity/FutProMobile/Builds/Android/FutProMobile-dev.apk`
- `GRADLE_USER_HOME=C:\g`, `TEMP=C:\t`, `TMP=C:\t`
- Subir `versionCode` em `FutProSetup.cs` e `ProjectSettings.asset` quando for instalar de novo

## Teste
- ADB: `...\AndroidPlayer\SDK\platform-tools\adb.exe`
- BlueStacks: `127.0.0.1:5555` / `emulator-5554`
- Activity: `com.unity3d.player.UnityPlayerGameActivity`
- Capturar home e Meu Time ou Mercado com as cartas novas
- Conferir: home compilável, cartas com dados reais, JOGAR offline, save preservado

## Ao terminar
Anotar o resultado em `PROGRESSO.md`. Bugs de teste vão para `BUGS.md` se o papel for Testador.
