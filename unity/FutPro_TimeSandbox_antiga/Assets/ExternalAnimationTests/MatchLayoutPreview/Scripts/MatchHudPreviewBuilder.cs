using UnityEngine;
using UnityEngine.UI;

namespace FootballLegends.MatchLayoutPreview
{
    /// <summary>
    /// Capítulo B: Constrói a nova apresentação visual da partida 3D mobile
    /// com identidade Meridiano FC — VÉRTICE (somente visual, sem alterar física/IA).
    /// </summary>
    public class MatchHudPreviewBuilder : MonoBehaviour
    {
        private static readonly Color Marinho = Hex("#0E2240");
        private static readonly Color Marfim = Hex("#F3EEE4");
        private static readonly Color Cobre = Hex("#C9842A");
        private static readonly Color Carvao = Hex("#2A2E33");
        private static readonly Color Musgo = Hex("#2F5A3A");
        private static readonly Color Ardosia = Hex("#5C6B78");
        private static readonly Color VerdeGramado = Hex("#4B8954");

        private GameObject pausePanel;

        private void Awake()
        {
            SetupBroadcastPreview();
            BuildHudCanvas();
        }

        private void SetupBroadcastPreview()
        {
            if (Camera.main != null)
            {
                Camera.main.transform.position = new Vector3(0f, 22f, -34f);
                Camera.main.transform.rotation = Quaternion.Euler(34f, 0f, 0f);
                Camera.main.backgroundColor = Marinho;
            }

            var pitch = GameObject.CreatePrimitive(PrimitiveType.Plane);
            pitch.name = "PreviewPitch";
            pitch.transform.localScale = new Vector3(10.5f, 1f, 6.8f);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            mat.color = VerdeGramado;
            pitch.GetComponent<Renderer>().material = mat;
        }

        private void BuildHudCanvas()
        {
            var canvasGo = new GameObject("MatchHudCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            BuildTopScoreboard(canvasGo.transform);
            BuildPauseButton(canvasGo.transform);
            BuildLeftJoystick(canvasGo.transform);
            BuildBottomRadar(canvasGo.transform);
            BuildRightActionButtons(canvasGo.transform);
            BuildSelectedPlayerIndicator(canvasGo.transform);
            BuildPauseOverlay(canvasGo.transform);
        }

        private void BuildTopScoreboard(Transform parent)
        {
            var bar = CreatePanel("Scoreboard", parent, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(540f, 64f), Marinho);
            CreateText("HomeTag", bar, "MFC", 24, FontStyle.Bold, Cobre, new Vector2(-190f, 0f), new Vector2(90f, 44f));
            CreateText("Score", bar, "0  -  0", 30, FontStyle.Bold, Marfim, new Vector2(-45f, 0f), new Vector2(140f, 48f));
            CreateText("AwayTag", bar, "VRT", 24, FontStyle.Bold, Ardosia, new Vector2(95f, 0f), new Vector2(90f, 44f));
            CreateText("Clock", bar, "1ºT  12:34", 22, FontStyle.Bold, Marfim, new Vector2(205f, 0f), new Vector2(120f, 44f));
        }

        private void BuildPauseButton(Transform parent)
        {
            var btnGo = CreatePanel("PauseButton", parent, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-52f, -52f), new Vector2(68f, 68f), Carvao);
            CreateText("PauseIcon", btnGo, "II", 26, FontStyle.Bold, Marfim, Vector2.zero, new Vector2(50f, 50f));
            var btn = btnGo.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(() => { if (pausePanel != null) pausePanel.SetActive(!pausePanel.activeSelf); });
        }

        private void BuildLeftJoystick(Transform parent)
        {
            var joyBase = CreatePanel("JoystickBase", parent, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(180f, 170f), new Vector2(210f, 210f), new Color(Marinho.r, Marinho.g, Marinho.b, 0.55f));
            CreatePanel("JoystickKnob", joyBase, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(86f, 86f), new Color(Marfim.r, Marfim.g, Marfim.b, 0.85f));
        }

        private void BuildBottomRadar(Transform parent)
        {
            var radar = CreatePanel("TacticalRadar", parent, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 92f), new Vector2(300f, 150f), new Color(Musgo.r, Musgo.g, Musgo.b, 0.85f));
            CreatePanel("MidLine", radar, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(2f, 136f), new Color(Marfim.r, Marfim.g, Marfim.b, 0.5f));
            CreatePanel("BallDot", radar, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, 10f), Cobre);
        }

        private void BuildRightActionButtons(Transform parent)
        {
            CreateActionBtn("BtnChute", parent, "CHUTE", new Vector2(-115f, 145f), 118f, Cobre, Marinho);
            CreateActionBtn("BtnPasse", parent, "PASSE", new Vector2(-260f, 120f), 102f, Marinho, Marfim);
            CreateActionBtn("BtnEnfiada", parent, "ENFIADA", new Vector2(-245f, 240f), 94f, Carvao, Marfim);
            CreateActionBtn("BtnDrible", parent, "DRIBLE", new Vector2(-115f, 275f), 94f, Carvao, Marfim);
            CreateActionBtn("BtnPique", parent, "PIQUE", new Vector2(-375f, 135f), 92f, Musgo, Marfim);
            CreateActionBtn("BtnTroca", parent, "TROCAR", new Vector2(-365f, 250f), 88f, Ardosia, Marfim);
        }

        private void CreateActionBtn(string name, Transform parent, string label, Vector2 pos, float size, Color bg, Color fg)
        {
            var btn = CreatePanel(name, parent, new Vector2(1f, 0f), new Vector2(1f, 0f), pos, new Vector2(size, size), bg);
            CreateText("Label", btn, label, 18, FontStyle.Bold, fg, Vector2.zero, new Vector2(size - 10f, 36f));
        }

        private void BuildSelectedPlayerIndicator(Transform parent)
        {
            var pill = CreatePanel("SelectedPlayer", parent, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(150f, -54f), new Vector2(240f, 44f), Carvao);
            CreateText("PlayerName", pill, "9  JONAS KAIQUE", 18, FontStyle.Bold, Cobre, Vector2.zero, new Vector2(220f, 34f));
        }

        private void BuildPauseOverlay(Transform parent)
        {
            var overlay = CreatePanel("PauseMenuOverlay", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460f, 300f), new Color(Marinho.r, Marinho.g, Marinho.b, 0.95f));
            CreateText("Title", overlay, "PAUSA — MERIDIANO FC", 26, FontStyle.Bold, Cobre, new Vector2(0f, 80f), new Vector2(400f, 48f));
            CreateText("Info", overlay, "Prévia visual da partida 3D (Capítulo B)", 18, FontStyle.Normal, Marfim, new Vector2(0f, 15f), new Vector2(400f, 40f));
            var resume = CreatePanel("BtnResume", overlay, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -75f), new Vector2(220f, 52f), Cobre);
            CreateText("ResumeText", resume, "CONTINUAR", 20, FontStyle.Bold, Marinho, Vector2.zero, new Vector2(200f, 40f));
            resume.gameObject.AddComponent<Button>().onClick.AddListener(() => overlay.gameObject.SetActive(false));
            pausePanel = overlay.gameObject;
            pausePanel.SetActive(false);
        }

        private static RectTransform CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.color = color;
            return rt;
        }

        private static void CreateText(string name, Transform parent, string content, int fontSize, FontStyle style, Color color, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var txt = go.AddComponent<Text>();
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            return c;
        }
    }
}
