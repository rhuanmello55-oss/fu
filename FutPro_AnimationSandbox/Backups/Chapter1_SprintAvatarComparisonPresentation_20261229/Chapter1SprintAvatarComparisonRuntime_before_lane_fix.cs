using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace FutPro.AnimationChapter1
{
    public sealed class Chapter1SprintAvatarComparisonRuntime : MonoBehaviour
    {
        [System.Serializable] public class Lane { public string label; public string fbxName; public GameObject prefab; public AnimationClip clip; public Vector3 position; }
        [SerializeField] List<Lane> lanes = new List<Lane>(); [SerializeField] float playbackSpeed = 1f;
        readonly List<PlayableGraph> graphs = new List<PlayableGraph>(); readonly List<AnimationClipPlayable> playables = new List<AnimationClipPlayable>(); readonly List<TextMesh> labels = new List<TextMesh>(); bool paused;
        void Start() { for (var i = 0; i < lanes.Count; i++) { var lane = lanes[i]; if (!lane.prefab || !lane.clip) continue; var position = new Vector3((i - 1) * 2.45f, 0, 0); var go = Instantiate(lane.prefab, position, Quaternion.identity); go.name = "Diagnostic_" + lane.label; var animator = go.GetComponentInChildren<Animator>(true); if (!animator) { Debug.LogWarning("Sprint comparison lane has no Animator: " + lane.label); continue; } animator.runtimeAnimatorController = null; animator.applyRootMotion = false; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; var label = new GameObject(lane.label + " Label").AddComponent<TextMesh>(); var fbxName = string.IsNullOrEmpty(lane.fbxName) ? "FBX: " + lane.clip.name : lane.fbxName; label.text = lane.label + "\n" + fbxName + "\nClip: " + lane.clip.name; label.characterSize = .075f; label.fontSize = 64; label.color = Color.white; label.anchor = TextAnchor.MiddleCenter; label.alignment = TextAlignment.Center; label.transform.SetParent(go.transform, false); label.transform.localPosition = Vector3.up * 2.55f; labels.Add(label); var graph = PlayableGraph.Create("Sprint Avatar Comparison " + lane.label); var output = AnimationPlayableOutput.Create(graph, lane.label, animator); var playable = AnimationClipPlayable.Create(graph, lane.clip); playable.SetApplyFootIK(false); playable.SetSpeed(playbackSpeed); output.SetSourcePlayable(playable); graph.Play(); graphs.Add(graph); playables.Add(playable); } var cam = Camera.main; if (cam) { cam.transform.position = new Vector3(0, 2.15f, 8.2f); cam.transform.LookAt(new Vector3(0, 1.25f, 0)); cam.fieldOfView = 42f; } Debug.Log("Sprint avatar comparison rendered lanes: " + playables.Count + "/" + lanes.Count); }
        void LateUpdate() { var camera = Camera.main; if (!camera) return; foreach (var label in labels) if (label) label.transform.rotation = Quaternion.LookRotation(label.transform.position - camera.transform.position); }
        void OnGUI() { GUI.Box(new Rect(18, 18, 350, 112), "SPRINT AVATAR COMPARISON"); GUI.Label(new Rect(32, 47, 300, 22), "Lanes rendered: " + playables.Count + "/" + lanes.Count); if (GUI.Button(new Rect(32, 75, 150, 32), paused ? "Retomar 3 lanes" : "Pausar 3 lanes")) TogglePause(); if (GUI.Button(new Rect(192, 75, 150, 32), "Reiniciar 3 lanes")) Restart(); }
        void TogglePause() { paused = !paused; foreach (var playable in playables) if (playable.IsValid()) playable.SetSpeed(paused ? 0f : playbackSpeed); }
        void Restart() { paused = false; foreach (var playable in playables) if (playable.IsValid()) { playable.SetTime(0); playable.SetSpeed(playbackSpeed); } }
        void OnDestroy() { foreach (var graph in graphs) if (graph.IsValid()) graph.Destroy(); }
    }
}
