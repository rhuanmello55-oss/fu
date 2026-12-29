using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace FutPro.AnimationChapter1
{
    public sealed class Chapter1AnimationLabRuntime : MonoBehaviour
    {
        [System.Serializable] public class ClipEntry { public string category; public string sourceFbx; public AnimationClip clip; }
        [SerializeField] GameObject playerPrefab, goalkeeperPrefab;
        [SerializeField] List<ClipEntry> clips = new List<ClipEntry>();
        readonly List<PlayableGraph> graphs = new List<PlayableGraph>();
        readonly List<Animator> animators = new List<Animator>();
        Text selectedLabel; GameObject player, keeper;

        void Start() { player = Spawn(playerPrefab, new Vector3(-2.4f, 0, 0), "PLAYER"); keeper = Spawn(goalkeeperPrefab, new Vector3(2.4f, 0, 0), "GOALKEEPER"); var camera = Camera.main; if (camera) { camera.transform.position = new Vector3(0, 2.5f, 10f); camera.transform.LookAt(new Vector3(0, 1.05f, 0)); camera.fieldOfView = 42f; } BuildUi(); if (clips.Count > 0) Play(0, 0); }
        GameObject Spawn(GameObject prefab, Vector3 position, string label) { if (!prefab) return null; var go = Instantiate(prefab, position, Quaternion.identity); go.name = "Lab_" + label; var a = go.GetComponentInChildren<Animator>(true); if (a) { a.runtimeAnimatorController = null; a.applyRootMotion = false; a.cullingMode = AnimatorCullingMode.AlwaysAnimate; animators.Add(a); } var t = new GameObject(label + " Label").AddComponent<TextMesh>(); t.text = label; t.characterSize = .05f; t.anchor = TextAnchor.MiddleCenter; t.transform.SetParent(go.transform, false); t.transform.localPosition = Vector3.up * 2.4f; return go; }
        void BuildUi() { EnsureEventSystem(); var canvas = new GameObject("Chapter1 Lab Controls").AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; var scaler = canvas.gameObject.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280, 720); canvas.gameObject.AddComponent<GraphicRaycaster>(); var panel = new GameObject("Controls Panel").AddComponent<Image>(); panel.color = new Color(.03f, .05f, .08f, .92f); panel.transform.SetParent(canvas.transform, false); var panelRect = panel.rectTransform; panelRect.anchorMin = new Vector2(0, 0); panelRect.anchorMax = new Vector2(0, 1); panelRect.pivot = new Vector2(0, .5f); panelRect.anchoredPosition = new Vector2(16, 0); panelRect.sizeDelta = new Vector2(360, -32); selectedLabel = MakeText(panel.transform, "SELECIONE UMA ANIMACAO"); selectedLabel.rectTransform.anchorMin = new Vector2(0, 1); selectedLabel.rectTransform.anchorMax = new Vector2(1, 1); selectedLabel.rectTransform.pivot = new Vector2(.5f, 1); selectedLabel.rectTransform.anchoredPosition = new Vector2(0, -12); selectedLabel.rectTransform.sizeDelta = new Vector2(-24, 62); selectedLabel.fontSize = 16; selectedLabel.alignment = TextAnchor.UpperLeft; var viewport = new GameObject("Clip Viewport").AddComponent<RectTransform>(); viewport.SetParent(panel.transform, false); viewport.anchorMin = new Vector2(0, 0); viewport.anchorMax = new Vector2(1, 1); viewport.offsetMin = new Vector2(12, 56); viewport.offsetMax = new Vector2(-12, -82); var mask = viewport.gameObject.AddComponent<Mask>(); mask.showMaskGraphic = false; viewport.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, .12f); var scroll = panel.gameObject.AddComponent<ScrollRect>(); scroll.viewport = viewport; scroll.movementType = ScrollRect.MovementType.Clamped; var content = new GameObject("Clip List").AddComponent<VerticalLayoutGroup>(); content.transform.SetParent(viewport, false); content.spacing = 5; content.padding = new RectOffset(6, 6, 8, 8); content.childControlWidth = true; content.childControlHeight = false; content.childForceExpandHeight = false; var contentRect = content.GetComponent<RectTransform>(); contentRect.anchorMin = new Vector2(0, 1); contentRect.anchorMax = new Vector2(1, 1); contentRect.pivot = new Vector2(.5f, 1); contentRect.sizeDelta = new Vector2(0, 900); scroll.content = contentRect; scroll.horizontal = false; scroll.vertical = true; string category = null; for (int i = 0; i < clips.Count; i++) { int index = i; if (clips[i].category != category) { category = clips[i].category; MakeHeader(content.transform, category); } var b = MakeButton(content.transform, clips[i].clip.name + "\n" + clips[i].sourceFbx); b.onClick.AddListener(() => Play(index, clips[index].category == "GOLEIRO" ? 1 : 0)); } var pause = MakeButton(canvas.transform, "PAUSAR / RETOMAR"); PlaceControl(pause.GetComponent<RectTransform>(), new Vector2(390, 28), new Vector2(0, 0)); pause.onClick.AddListener(TogglePause); var reset = MakeButton(canvas.transform, "REINICIAR"); PlaceControl(reset.GetComponent<RectTransform>(), new Vector2(390, 28), new Vector2(0, 0)); reset.GetComponent<RectTransform>().anchoredPosition = new Vector2(390, 66); reset.onClick.AddListener(() => { for (int i = 0; i < graphs.Count; i++) if (graphs[i].IsValid()) graphs[i].GetRootPlayable(0).SetTime(0); }); }
        void EnsureEventSystem()
        {
            var events = EventSystem.current;
            if (!events) events = new GameObject("Chapter1 Lab EventSystem").AddComponent<EventSystem>();
            if (events.GetComponent<BaseInputModule>() != null) return;
#if ENABLE_INPUT_SYSTEM
            events.gameObject.AddComponent<InputSystemUIInputModule>();
#else
            events.gameObject.AddComponent<StandaloneInputModule>();
#endif
        }
        Text MakeText(Transform parent, string value) { var go = new GameObject("Text"); go.transform.SetParent(parent, false); var text = go.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); text.color = Color.white; text.text = value; text.fontSize = 18; text.raycastTarget = false; text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Truncate; return text; }
        Text MakeHeader(Transform parent, string value) { var text = MakeText(parent, "  " + value); text.fontSize = 17; text.fontStyle = FontStyle.Bold; text.color = new Color(.35f, .85f, 1f); text.rectTransform.sizeDelta = new Vector2(0, 30); return text; }
        Button MakeButton(Transform parent, string value) { var go = new GameObject("Clip Button"); go.transform.SetParent(parent, false); var image = go.AddComponent<Image>(); image.color = new Color(.08f, .14f, .22f, 1f); var button = go.AddComponent<Button>(); var text = MakeText(go.transform, value); text.alignment = TextAnchor.MiddleLeft; text.fontSize = 14; text.rectTransform.anchorMin = Vector2.zero; text.rectTransform.anchorMax = Vector2.one; text.rectTransform.offsetMin = new Vector2(12, 4); text.rectTransform.offsetMax = new Vector2(-8, -4); var layout = go.AddComponent<LayoutElement>(); layout.minHeight = 44; layout.preferredHeight = 44; return button; }
        void PlaceControl(RectTransform rect, Vector2 size, Vector2 anchor) { rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = new Vector2(0, 0); rect.anchoredPosition = new Vector2(390, 18); rect.sizeDelta = size; }
        void Play(int index, int actor) { if (index < 0 || index >= clips.Count || !clips[index].clip || actor >= animators.Count) return; if (graphs.Count <= actor) while (graphs.Count <= actor) graphs.Add(default); if (graphs[actor].IsValid()) graphs[actor].Destroy(); var graph = PlayableGraph.Create("Chapter1 Lab " + actor); var output = AnimationPlayableOutput.Create(graph, "Clip", animators[actor]); var playable = AnimationClipPlayable.Create(graph, clips[index].clip); playable.SetApplyFootIK(false); output.SetSourcePlayable(playable); graph.Play(); graphs[actor] = graph; selectedLabel.text = clips[index].category + " | " + clips[index].clip.name + "\nFBX: " + clips[index].sourceFbx + "\nAnimator: " + animators[actor].gameObject.name; }
        void TogglePause() { for (int i = 0; i < graphs.Count; i++) if (graphs[i].IsValid()) { var root = graphs[i].GetRootPlayable(0); root.SetSpeed(root.GetSpeed() == 0 ? 1 : 0); } }
        void OnDestroy() { foreach (var graph in graphs) if (graph.IsValid()) graph.Destroy(); }
    }
}
