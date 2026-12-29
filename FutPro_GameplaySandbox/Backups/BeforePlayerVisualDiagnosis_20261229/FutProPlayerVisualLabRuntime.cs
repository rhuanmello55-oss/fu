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
        void Start()
        {
            if (!playerPrefab) { Debug.LogError("Player Visual Lab: Player prefab missing"); return; }
            var player = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity); player.name = "VisualLab_PlayerPrefab_Instance"; target = player.transform;
            var animator = player.GetComponentInChildren<Animator>(true);
            var renderers = player.GetComponentsInChildren<Renderer>(true);
            var active = 0; foreach (var renderer in renderers) if (renderer && renderer.enabled && renderer.gameObject.activeInHierarchy) active++;
            Debug.Log("Player Visual Lab | model=" + playerPrefab.name + " | renderers=" + active + " | animator=" + (animator != null) + " | avatar=" + (animator && animator.avatar ? animator.avatar.name : "null") + " | controller=" + (animator && animator.runtimeAnimatorController ? animator.runtimeAnimatorController.name : "null"));
            if (animator && idleClip) { animator.runtimeAnimatorController = null; graph = PlayableGraph.Create("Player Visual Lab Idle"); var output = AnimationPlayableOutput.Create(graph, "Visual Lab Idle", animator); output.SetSourcePlayable(AnimationClipPlayable.Create(graph, idleClip)); graph.Play(); }
            viewCamera = Camera.main; if (viewCamera) ApplyView();
        }
        void ApplyView() { var angle = view == 0 ? 0f : view == 1 ? 90f : 180f; viewCamera.transform.position = Quaternion.Euler(0, angle, 0) * new Vector3(0, 1.35f, -3.2f); viewCamera.transform.LookAt(new Vector3(0, 1.05f, 0)); viewCamera.fieldOfView = 38f; }
        void OnGUI() { GUI.Box(new Rect(16, 16, 320, 150), "FUTPRO PLAYER VISUAL LAB"); GUI.Label(new Rect(30, 46, 290, 25), "Player.prefab original — cópia isolada"); if (GUI.Button(new Rect(30, 78, 85, 32), "Frontal")) { view = 0; ApplyView(); } if (GUI.Button(new Rect(125, 78, 85, 32), "Lateral")) { view = 1; ApplyView(); } if (GUI.Button(new Rect(220, 78, 85, 32), "Traseira")) { view = 2; ApplyView(); } GUI.Label(new Rect(30, 120, 290, 25), "Representação real, sem primitivas"); }
        void OnDestroy() { if (graph.IsValid()) graph.Destroy(); }
    }
}
