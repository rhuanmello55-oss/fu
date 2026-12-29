using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace FutPro.VisualLab
{
    public sealed class FutProPlayerVisualLabRuntime : MonoBehaviour
    {
        public GameObject playerPrefab;
        public AnimationClip idleClip;
        public Transform target;
        Camera viewCamera;
        PlayableGraph graph;
        int view;
        Bounds modelBounds;
        void Start()
        {
            if (!playerPrefab) { Debug.LogError("Player Visual Lab: Player prefab missing"); return; }
            var player = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity); player.name = "VisualLab_PlayerPrefab_Instance"; target = player.transform;
            foreach (var behaviour in player.GetComponentsInChildren<MonoBehaviour>(true)) behaviour.enabled = false;
            var animator = player.GetComponentInChildren<Animator>(true);
            var renderers = player.GetComponentsInChildren<Renderer>(true);
            var active = 0; var bounds = new Bounds(Vector3.zero, Vector3.zero); var hasBounds = false; foreach (var renderer in renderers) if (renderer && renderer.enabled && renderer.gameObject.activeInHierarchy) { active++; if (!hasBounds) { bounds = renderer.bounds; hasBounds = true; } else bounds.Encapsulate(renderer.bounds); Debug.Log("Player Visual Lab renderer | " + renderer.GetType().Name + " | " + renderer.name + " | bounds=" + renderer.bounds); }
            Debug.Log("Player Visual Lab | model=" + playerPrefab.name + " | renderers=" + active + " | combinedBounds=" + bounds + " | rootScale=" + player.transform.localScale + " | animator=" + (animator != null) + " | enabled=" + (animator && animator.enabled) + " | avatar=" + (animator && animator.avatar ? animator.avatar.name : "null") + " | controller=" + (animator && animator.runtimeAnimatorController ? animator.runtimeAnimatorController.name : "null"));
            if (animator && idleClip) { animator.runtimeAnimatorController = null; graph = PlayableGraph.Create("Player Visual Lab Idle"); var output = AnimationPlayableOutput.Create(graph, "Visual Lab Idle", animator); output.SetSourcePlayable(AnimationClipPlayable.Create(graph, idleClip)); graph.Play(); }
            modelBounds = bounds; viewCamera = Camera.main; if (viewCamera && hasBounds) { target.position = new Vector3(0, -bounds.min.y, 0); ApplyView(modelBounds); }
        }
        void ApplyView() { ApplyView(modelBounds.size.y > 0.01f ? modelBounds : new Bounds(new Vector3(0, 1, 0), new Vector3(1, 2, 1))); }
        void ApplyView(Bounds bounds) { var angle = view == 0 ? 0f : view == 1 ? 90f : 180f; var height = Mathf.Max(bounds.size.y, 1f); var distance = height / (2f * Mathf.Tan(19f * Mathf.Deg2Rad)); viewCamera.transform.position = Quaternion.Euler(0, angle, 0) * new Vector3(0, height * .5f, -distance * 1.08f); viewCamera.transform.LookAt(new Vector3(0, height * .5f, 0)); viewCamera.fieldOfView = 38f; }
        void OnGUI() { GUI.Box(new Rect(16, 16, 320, 150), "FUTPRO PLAYER VISUAL LAB"); GUI.Label(new Rect(30, 46, 290, 25), "Player.prefab original — cópia isolada"); if (GUI.Button(new Rect(30, 78, 85, 32), "Frontal")) { view = 0; ApplyView(); } if (GUI.Button(new Rect(125, 78, 85, 32), "Lateral")) { view = 1; ApplyView(); } if (GUI.Button(new Rect(220, 78, 85, 32), "Traseira")) { view = 2; ApplyView(); } GUI.Label(new Rect(30, 120, 290, 25), "Representação real, sem primitivas"); }
        void OnDestroy() { if (graph.IsValid()) graph.Destroy(); }
    }
}
