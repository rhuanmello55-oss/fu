using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace FutPro.GameplaySandbox
{
    public sealed class GameplaySandboxUi : MonoBehaviour
    {
        public PlayerInputProvider input;
        void Start() { if (!EventSystem.current) { var e = new GameObject("Gameplay Sandbox EventSystem").AddComponent<EventSystem>(); e.gameObject.AddComponent<StandaloneInputModule>(); } var canvas = new GameObject("Gameplay Touch Controls").AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; var scaler = canvas.gameObject.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280, 720); canvas.gameObject.AddComponent<GraphicRaycaster>(); var pad = new GameObject("Virtual Movement Pad").AddComponent<Image>(); pad.transform.SetParent(canvas.transform, false); pad.color = new Color(.1f, .2f, .3f, .55f); Place(pad.rectTransform, new Vector2(30, 30), new Vector2(190, 190)); var control = pad.gameObject.AddComponent<GameplayVirtualControls>(); control.input = input; control.pad = pad.rectTransform; var label = new GameObject("Touch Instructions").AddComponent<Text>(); label.transform.SetParent(canvas.transform, false); label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); label.color = Color.white; label.text = "TOUCH PAD\nTeclado: WASD/Setas\nEspaço: tentar dominar\n1 Assistido | 2 Manual"; label.fontSize = 18; Place(label.rectTransform, new Vector2(235, 45), new Vector2(300, 120)); }
        static void Place(RectTransform r, Vector2 p, Vector2 s) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.zero; r.pivot = Vector2.zero; r.anchoredPosition = p; r.sizeDelta = s; }
    }
}
