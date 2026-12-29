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
        readonly List<PlayableGraph> graphs = new List<PlayableGraph>(); readonly List<AnimationClipPlayable> playables = new List<AnimationClipPlayable>(); bool paused; int renderedLanes;
        void Start() { for (var i = 0; i < lanes.Count; i++) { var lane = lanes[i]; if (!lane.prefab || !lane.clip) { Debug.LogWarning("Sprint comparison lane missing prefab or clip: " + lane.label); continue; } var position = new Vector3((i - 1) * 2.45f, 0, 0); var go = Instantiate(lane.prefab, position, Quaternion.identity); go.name = "Diagnostic_" + lane.label; var animator = go.GetComponentInChildren<Animator>(true); if (!animator) animator = go.AddComponent<Animator>(); animator.runtimeAnimatorController = null; animator.applyRootMotion = false; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; var graph = PlayableGraph.Create("Sprint Avatar Comparison " + lane.label); var output = AnimationPlayableOutput.Create(graph, lane.label, animator); var playable = AnimationClipPlayable.Create(graph, lane.clip); playable.SetApplyFootIK(false); playable.SetSpeed(playbackSpeed); output.SetSourcePlayable(playable); graph.Play(); graphs.Add(graph); playables.Add(playable); renderedLanes++; } var cam = Camera.main; if (cam) { cam.transform.position = new Vector3(0, 2.15f, 8.2f); cam.transform.LookAt(new Vector3(0, 1.25f, 0)); cam.fieldOfView = 42f; } Debug.Log("Sprint avatar comparison rendered lanes: " + renderedLanes + "/" + lanes.Count); }
        void OnGUI() { GUI.Box(new Rect(18, 18, 490, 155), "SPRINT AVATAR COMPARISON"); GUI.Label(new Rect(32, 48, 450, 24), "Lanes rendered: " + renderedLanes + "/" + lanes.Count); for (var i = 0; i < lanes.Count; i++) { var lane = lanes[i]; var x = 32 + i * 158; GUI.Box(new Rect(x, 78, 150, 48), "" ); GUI.Label(new Rect(x + 6, 82, 140, 40), lane.label + "\n" + lane.fbxName + "\n" + (lane.clip ? lane.clip.name : "clip ausente")); } if (GUI.Button(new Rect(32, 132, 150, 30), paused ? "Retomar 3 lanes" : "Pausar 3 lanes")) TogglePause(); if (GUI.Button(new Rect(192, 132, 150, 30), "Reiniciar 3 lanes")) Restart(); }
        void TogglePause() { paused = !paused; foreach (var playable in playables) if (playable.IsValid()) playable.SetSpeed(paused ? 0f : playbackSpeed); }
        void Restart() { paused = false; foreach (var playable in playables) if (playable.IsValid()) { playable.SetTime(0); playable.SetSpeed(playbackSpeed); } }
        void OnDestroy() { foreach (var graph in graphs) if (graph.IsValid()) graph.Destroy(); }
    }
}
