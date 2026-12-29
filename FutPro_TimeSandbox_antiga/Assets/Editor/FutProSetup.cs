using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FutPro.Editor
{
    public static class FutProSetup
    {
        const string PackageId = "com.futpro.mobile";

        [MenuItem("FUT PRO/Configurar Android")]
        public static void ConfigureAndroid()
        {
            PlayerSettings.companyName = "FUT PRO";
            PlayerSettings.productName = "FUT PRO MOBILE";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, PackageId);
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 30;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.Android.preferredInstallLocation = AndroidPreferredInstallLocation.Auto;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.fullscreenMode = FullScreenMode.FullScreenWindow;
            EditorUserBuildSettings.buildAppBundle = false;
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/AppIcon.jpg");
            if (icon != null) PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android, new[] { icon });
            var splash = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Splash.jpg");
            if (splash != null)
            {
                PlayerSettings.SplashScreen.show = true;
                PlayerSettings.SplashScreen.backgroundColor = new Color(0.03f, 0.06f, 0.12f);
            }
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            var scenes = new[] { new EditorBuildSettingsScene("Assets/Game/Scenes/Main.unity", true) };
            EditorBuildSettings.scenes = scenes;
            Debug.Log("FUT PRO MOBILE configurado para Android.");
        }

        public static void CompileCheck()
        {
            if (EditorUtility.scriptCompilationFailed) throw new Exception("Falha de compilação.");
            Debug.Log("FUT PRO MOBILE compilou.");
        }

        [MenuItem("FUT PRO/Gerar APK de desenvolvimento")]
        public static void BuildApk()
        {
            ConfigureAndroid();
            Directory.CreateDirectory("Builds/Android");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Length > 0 ? System.Array.ConvertAll(EditorBuildSettings.scenes, s => s.path) : new[] { "Assets/Game/Scenes/Main.unity" },
                locationPathName = "Builds/Android/FutProMobile-dev.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            Debug.Log("APK: " + report.summary.result + " " + report.summary.outputPath);
            if (report.summary.result != BuildResult.Succeeded) throw new Exception("Falha ao gerar o APK: " + report.summary.result);
        }

        [MenuItem("FUT PRO/Gerar AAB")]
        public static void BuildAab()
        {
            ConfigureAndroid();
            EditorUserBuildSettings.buildAppBundle = true;
            Directory.CreateDirectory("Builds/Android");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Length > 0 ? System.Array.ConvertAll(EditorBuildSettings.scenes, s => s.path) : new[] { "Assets/Game/Scenes/Main.unity" },
                locationPathName = "Builds/Android/FutProMobile.aab",
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            Debug.Log("AAB: " + report.summary.result + " " + report.summary.outputPath);
            if (report.summary.result != BuildResult.Succeeded) throw new Exception("Falha ao gerar o AAB: " + report.summary.result);
        }

        [MenuItem("FUT PRO/Gerar APK da etapa 1")]
        public static void BuildStage1Apk()
        {
            ConfigureAndroid();
            Directory.CreateDirectory("Builds/Android");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Length > 0 ? System.Array.ConvertAll(EditorBuildSettings.scenes, s => s.path) : new[] { "Assets/Game/Scenes/Main.unity" },
                locationPathName = "Builds/Android/FutProMobile-stage1.apk",
                target = BuildTarget.Android,
                options = BuildOptions.Development
            });
            Debug.Log("APK etapa 1: " + report.summary.result + " " + report.summary.outputPath);
            if (report.summary.result != BuildResult.Succeeded) throw new Exception("Falha ao gerar o APK da etapa 1: " + report.summary.result);
            File.Copy("Builds/Android/FutProMobile-stage1.apk", "Builds/Android/FutProMobile-dev.apk", true);
        }

        public static void CaptureStage1()
        {
            var hidden = Camera.allCameras;
            foreach (var camera in hidden) if (camera != null) camera.enabled = false;
            var volume = GameObject.Find("Global Volume");
            if (volume != null) volume.SetActive(false);

            var canvasGo = new GameObject("Stage1CaptureCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.planeDistance = 1.2f;
            var scaler = canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvas.GetComponent<RectTransform>();
            root.sizeDelta = new Vector2(1280, 720);

            var training = new TrainingMatch(root, 1f, new PlayerDto { nome = "Rafael Nunes", ritmo = 78 }, () => { });
            training.Start();
            var matchCamera = GameObject.Find("TrainingSideCamera")?.GetComponent<Camera>();
            if (matchCamera == null) throw new Exception("Câmera do treino não foi criada.");
            canvas.worldCamera = matchCamera;
            Canvas.ForceUpdateCanvases();
            training.Tick(0.05f);
            training.Tick(0.05f);
            var pitch = GameObject.Find("GrassStripe");
            var pitchRenderer = pitch != null ? pitch.GetComponent<Renderer>() : null;
            if (pitchRenderer != null)
            {
                var mat = pitchRenderer.sharedMaterial;
                Debug.Log("Gramado shader=" + (mat != null && mat.shader != null ? mat.shader.name : "none") + " color=" + (mat != null ? mat.color.ToString() : "none"));
            }

            var target = new RenderTexture(1280, 720, 24);
            matchCamera.targetTexture = target;
            matchCamera.Render();
            RenderTexture.active = target;
            var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            image.Apply();
            Directory.CreateDirectory("Builds/Android");
            File.WriteAllBytes("Builds/Android/stage1-preview.png", image.EncodeToPNG());
            matchCamera.targetTexture = null;
            RenderTexture.active = null;
            training.Dispose();
            UnityEngine.Object.DestroyImmediate(canvasGo);
            UnityEngine.Object.DestroyImmediate(target);
            UnityEngine.Object.DestroyImmediate(image);
            foreach (var camera in hidden) if (camera != null) camera.enabled = true;
            if (volume != null) volume.SetActive(true);
            Debug.Log("Prévia da etapa 1 salva em Builds/Android/stage1-preview.png");
        }

        public static void CaptureMatch()
        {
            var hidden = Camera.allCameras;
            foreach (var camera in hidden) if (camera != null) camera.enabled = false;
            var volume = GameObject.Find("Global Volume");
            if (volume != null) volume.SetActive(false);

            var world = global::FutPro.Stadium.Build(out var matchCamera);
            float[] homeX = { -47, -30, -30, -27, -27, -15, 0, 0, 20, 24, 20 };
            float[] homeZ = { 0, -9, 9, -24, 24, 0, -12, 12, -16, 0, 16 };
            var playerPrefab = Resources.Load<GameObject>("Player");
            var keeperPrefab = Resources.Load<GameObject>("Goalkeeper");
            for (var team = 0; team < 2; team++)
            for (var i = 0; i < 11; i++)
            {
                var sign = team == 0 ? 1f : -1f;
                var prefab = i == 0 ? keeperPrefab : playerPrefab;
                if (prefab == null) continue;
                var actor = UnityEngine.Object.Instantiate(prefab, world.transform);
                actor.transform.position = new Vector3(homeX[i] * sign, 0f, homeZ[i] * sign);
                actor.transform.rotation = Quaternion.Euler(0f, sign > 0 ? 90f : -90f, 0f);
            }
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.transform.SetParent(world.transform, false);
            ball.transform.position = new Vector3(0f, 0.26f, 0f);
            ball.transform.localScale = Vector3.one * 0.92f;
            ball.transform.position = new Vector3(-6f, 0.46f, 0f);
            ball.GetComponent<Renderer>().sharedMaterial = global::FutPro.Stadium.Unlit(Color.white);

            var canvasGo = new GameObject("MatchCaptureCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = matchCamera;
            canvas.planeDistance = 1.2f;
            var scaler = canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            var root = canvas.GetComponent<RectTransform>();
            root.sizeDelta = new Vector2(1280, 720);
            Place(root, "Controls/joystick_base", new Vector2(-500, -220), new Vector2(192, 192));
            var radar = new GameObject("Radar");
            radar.transform.SetParent(root, false);
            var radarImage = radar.AddComponent<UnityEngine.UI.Image>();
            radarImage.color = new Color(0.08f, 0.28f, 0.16f, 0.9f);
            var radarRect = radarImage.rectTransform;
            radarRect.anchorMin = radarRect.anchorMax = new Vector2(0.5f, 0.5f);
            radarRect.anchoredPosition = new Vector2(0f, -268f);
            radarRect.sizeDelta = new Vector2(148f, 148f);
            Place(root, "Controls/joystick_pino", new Vector2(-500, -220), new Vector2(74, 74));
            Place(root, "Controls/botao_passe", new Vector2(380, -245), new Vector2(132, 132));
            Place(root, "Controls/botao_chute", new Vector2(535, -245), new Vector2(132, 132));
            Place(root, "Controls/botao_enfiado", new Vector2(535, -95), new Vector2(132, 132));
            Place(root, "Controls/botao_drible", new Vector2(380, -95), new Vector2(132, 132));
            Canvas.ForceUpdateCanvases();

            matchCamera.fieldOfView = 46f;
            matchCamera.transform.position = new Vector3(-18f, 8.5f, 14f);
            matchCamera.transform.LookAt(new Vector3(-8f, 1f, 0f));
            var target = new RenderTexture(1280, 720, 24);
            matchCamera.targetTexture = target;
            matchCamera.Render();
            RenderTexture.active = target;
            var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            image.Apply();
            Directory.CreateDirectory("Builds/Android");
            File.WriteAllBytes("Builds/Android/match-preview.png", image.EncodeToPNG());
            matchCamera.targetTexture = null;
            RenderTexture.active = null;
            UnityEngine.Object.DestroyImmediate(world);
            UnityEngine.Object.DestroyImmediate(canvasGo);
            UnityEngine.Object.DestroyImmediate(target);
            UnityEngine.Object.DestroyImmediate(image);
            foreach (var camera in hidden) if (camera != null) camera.enabled = true;
            if (volume != null) volume.SetActive(true);
            Debug.Log("Prévia da partida salva em Builds/Android/match-preview.png");
        }

        static void Place(Transform parent, string spritePath, Vector2 position, Vector2 size)
        {
            var go = new GameObject(spritePath);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<UnityEngine.UI.Image>();
            image.sprite = Resources.Load<Sprite>(spritePath);
            image.preserveAspect = true;
            var rect = image.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        public static void ConfigureAndroidBatch() => ConfigureAndroid();
        public static void BuildApkBatch() => BuildApk();
        public static void BuildAabBatch() => BuildAab();
        public static void BuildStage1ApkBatch() => BuildStage1Apk();
        public static void CaptureStage1Batch() => CaptureStage1();
        public static void CaptureMatchBatch() => CaptureMatch();
    }
}
