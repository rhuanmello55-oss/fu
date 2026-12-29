# Agente auxiliar: BUILD-TEST

Arquivo pedido como `BUILD-TEST.md`. Neste Windows o nome colide com `build-test.md` do outro worker, então este guia ficou em `BUILD-TEST-helper.md`. Não sobrescreva `build-test.md`.

Papel: compilar, instalar e capturar o APK **depois** que o worker atual terminar. Enquanto ele estiver gerando ou instalando o APK, não rode build, não instale e não desinstale.

## Unity
- Editor: `C:\Users\rhuan\Unity\Editors\6000.7.1f1\Editor\Unity.exe`
- Versão do projeto: `6000.7.1f1`
- Projeto: `C:\Users\rhuan\Desktop\futebol pro mobile\unity\FutProMobile`
- Método batch: `FutPro.Editor.FutProSetup.BuildApkBatch`
- APK: `unity/FutProMobile/Builds/Android/FutProMobile-dev.apk`
- Pacote: `com.futpro.mobile`
- Activity: `com.unity3d.player.UnityPlayerGameActivity`

Antes do Unity/Gradle:

```
GRADLE_USER_HOME=C:\g
TEMP=C:\t
TMP=C:\t
```

`C:\g` e `C:\t` já existem nesta máquina. Não apague essas pastas.

Exemplo de build (só quando ninguém mais estiver compilando):

```
$env:GRADLE_USER_HOME = "C:\g"
$env:TEMP = "C:\t"
$env:TMP = "C:\t"
& "C:\Users\rhuan\Unity\Editors\6000.7.1f1\Editor\Unity.exe" -quit -batchmode -projectPath "C:\Users\rhuan\Desktop\futebol pro mobile\unity\FutProMobile" -executeMethod FutPro.Editor.FutProSetup.BuildApkBatch -logFile "C:\Users\rhuan\Desktop\futebol pro mobile\unity\FutProMobile\Logs\helper-apk.log"
```

Se o Editor já estiver aberto no mesmo projeto (`UnityLockfile`), não force o fechamento.

## ADB e BlueStacks
- ADB do Unity: `C:\Users\rhuan\Unity\Editors\6000.7.1f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe`
- BlueStacks: `C:\Program Files\BlueStacks_msi5\HD-Player.exe`
- ADB do BlueStacks: `C:\Program Files\BlueStacks_msi5\HD-Adb.exe`
- Alvos comuns: `127.0.0.1:5555` e `emulator-5554`

```
adb devices
adb connect 127.0.0.1:5555
adb -s emulator-5554 shell screencap -p /sdcard/futpro-home.png
adb -s emulator-5554 pull /sdcard/futpro-home.png "C:\Users\rhuan\Desktop\futebol pro mobile\unity\FutProMobile\Builds\Android\emu-home-helper.png"
```

Use o serial que `adb devices` mostrar como `device`. Aparelho `offline` não serve para captura.

## Save
Não apague o save. Não use `adb uninstall`, `pm clear` nem delete `fut-pro-mobile-save.json`.
O arquivo fica em `Application.persistentDataPath` do app `com.futpro.mobile`.
Reinstalar por cima (`adb install -r`) só quando o worker atual tiver terminado e o teste pedir APK novo.

## Conferir
- Home montada com UI real, sem print de referência como fundo
- Cartas com moldura FUT MOBILE e dados reais
- JOGAR offline
- Save preservado
- Sem logo recusado `Menu/Home/symbol.png`

## Não mexer
- Pastas web `/logica`, `/telas`, `/cartas`
- Scripts e artes enquanto o outro worker estiver neles
