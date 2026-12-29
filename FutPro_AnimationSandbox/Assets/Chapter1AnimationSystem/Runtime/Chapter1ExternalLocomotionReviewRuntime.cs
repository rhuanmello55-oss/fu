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
    public sealed class Chapter1ExternalLocomotionReviewRuntime : MonoBehaviour
    {
        [System.Serializable] public class Entry { public string fbx; public AnimationClip clip; }
        [SerializeField] GameObject playerPrefab; [SerializeField] List<Entry> entries = new List<Entry>();
        Animator animator; readonly List<PlayableGraph> graphs = new List<PlayableGraph>(); Text status;
        void Start() { var go = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity); go.name = "External Locomotion Review Player"; animator = go.GetComponentInChildren<Animator>(true); if (animator) { animator.runtimeAnimatorController = null; animator.applyRootMotion = false; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; } var cam = Camera.main; if (cam) { cam.transform.position = new Vector3(0, 2.3f, 7.5f); cam.transform.LookAt(new Vector3(0, 1.05f, 0)); cam.fieldOfView = 35f; } BuildUi(); if (entries.Count > 0) Play(0); }
        void BuildUi() { EnsureEventSystem(); var canvas = new GameObject("External Locomotion Controls").AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; var scaler = canvas.gameObject.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280, 720); canvas.gameObject.AddComponent<GraphicRaycaster>(); var panel = new GameObject("Review Panel").AddComponent<Image>(); panel.color = new Color(.03f, .05f, .08f, .93f); panel.transform.SetParent(canvas.transform, false); var pr = panel.rectTransform; pr.anchorMin = new Vector2(0, 0); pr.anchorMax = new Vector2(0, 1); pr.pivot = new Vector2(0, .5f); pr.anchoredPosition = new Vector2(16, 0); pr.sizeDelta = new Vector2(350, -32); status = MakeText(panel.transform, "EXTERNAL LOCOMOTION REVIEW"); status.rectTransform.anchorMin = new Vector2(0, 1); status.rectTransform.anchorMax = new Vector2(1, 1); status.rectTransform.anchoredPosition = new Vector2(0, -14); status.rectTransform.sizeDelta = new Vector2(-24, 58); status.alignment = TextAnchor.UpperLeft; var list = new GameObject("Candidates").AddComponent<VerticalLayoutGroup>(); list.transform.SetParent(panel.transform, false); var lr = list.GetComponent<RectTransform>(); lr.anchorMin = new Vector2(0, 1); lr.anchorMax = new Vector2(1, 1); lr.pivot = new Vector2(.5f, 1); lr.anchoredPosition = new Vector2(0, -86); lr.sizeDelta = new Vector2(-24, 300); list.spacing = 6; list.childControlWidth = true; list.childControlHeight = false; list.childForceExpandHeight = false; for (int i = 0; i < entries.Count; i++) { int index = i; var b = MakeButton(list.transform, entries[i].fbx + "\n" + entries[i].clip.name); b.onClick.AddListener(() => Play(index)); } var pause = MakeButton(panel.transform, "PAUSAR / RETOMAR"); Place(pause.gameObject.GetComponent<RectTransform>(), new Vector2(0, 0), new Vector2(326, 44)); pause.onClick.AddListener(TogglePause); var reset = MakeButton(panel.transform, "REINICIAR"); Place(reset.gameObject.GetComponent<RectTransform>(), new Vector2(0, 0), new Vector2(326, 94)); reset.onClick.AddListener(Reset); }
        void Play(int index) { if (index < 0 || index >= entries.Count || !animator || !entries[index].clip) return; if (graphs.Count > 0 && graphs[0].IsValid()) graphs[0].Destroy(); var g = PlayableGraph.Create("External Locomotion Review"); var o = AnimationPlayableOutput.Create(g, "Candidate", animator); var p = AnimationClipPlayable.Create(g, entries[index].clip); p.SetApplyFootIK(false); o.SetSourcePlayable(p); g.Play(); graphs.Clear(); graphs.Add(g); status.text = "FBX: " + entries[index].fbx + "\nCLIP: " + entries[index].clip.name + "\nHumanoid: Player.prefab"; }
        void TogglePause() { if (graphs.Count == 0 || !graphs[0].IsValid()) return; var root = graphs[0].GetRootPlayable(0); root.SetSpeed(root.GetSpeed() == 0 ? 1 : 0); }
        void Reset() { if (graphs.Count > 0 && graphs[0].IsValid()) graphs[0].GetRootPlayable(0).SetTime(0); }
        Text MakeText(Transform parent, string value) { var go = new GameObject("Text"); go.transform.SetParent(parent, false); var t = go.AddComponent<Text>(); t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); t.color = Color.white; t.text = value; t.fontSize = 16; t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Wrap; return t; }
        Button MakeButton(Transform parent, string value) { var go = new GameObject("Candidate Button"); go.transform.SetParent(parent, false); var image = go.AddComponent<Image>(); image.color = new Color(.08f, .14f, .22f, 1); var b = go.AddComponent<Button>(); var t = MakeText(go.transform, value); t.alignment = TextAnchor.MiddleLeft; t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one; t.rectTransform.offsetMin = new Vector2(10, 4); t.rectTransform.offsetMax = new Vector2(-8, -4); var le = go.AddComponent<LayoutElement>(); le.minHeight = 46; le.preferredHeight = 46; return b; }
        void Place(RectTransform rect, Vector2 anchor, Vector2 position) { rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = new Vector2(0, 0); rect.anchoredPosition = position; rect.sizeDelta = new Vector2(326, 42); }
        void EnsureEventSystem() { var e = EventSystem.current; if (!e) e = new GameObject("External Review EventSystem").AddComponent<EventSystem>(); if (e.GetComponent<BaseInputModule>()) return;
#if ENABLE_INPUT_SYSTEM
            e.gameObject.AddComponent<InputSystemUIInputModule>();
#else
            e.gameObject.AddComponent<StandaloneInputModule>();
#endif
        }
        void OnDestroy() { foreach (var g in graphs) if (g.IsValid()) g.Destroy(); }
    }
}
