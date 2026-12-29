using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace FutPro.AnimationChapter1
{
    public sealed class Chapter1SprintAvatarComparisonRuntime : MonoBehaviour
    {
        [System.Serializable] public class Lane { public string label; public GameObject prefab; public AnimationClip clip; public Vector3 position; }
        [SerializeField] List<Lane> lanes = new List<Lane>(); [SerializeField] float playbackSpeed = 1f;
        readonly List<PlayableGraph> graphs = new List<PlayableGraph>();
        void Start() { foreach (var lane in lanes) { if (!lane.prefab || !lane.clip) continue; var go = Instantiate(lane.prefab, lane.position, Quaternion.identity); go.name = lane.label; var animator = go.GetComponentInChildren<Animator>(true); if (!animator) continue; animator.runtimeAnimatorController = null; animator.applyRootMotion = false; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; var label = new GameObject(lane.label + " Label").AddComponent<TextMesh>(); label.text = lane.label + "\n" + lane.clip.name; label.characterSize = .045f; label.anchor = TextAnchor.MiddleCenter; label.transform.SetParent(go.transform, false); label.transform.localPosition = Vector3.up * 2.5f; var graph = PlayableGraph.Create("Sprint Avatar Comparison " + lane.label); var output = AnimationPlayableOutput.Create(graph, lane.label, animator); var playable = AnimationClipPlayable.Create(graph, lane.clip); playable.SetApplyFootIK(false); playable.SetSpeed(playbackSpeed); output.SetSourcePlayable(playable); graph.Play(); graphs.Add(graph); } var cam = Camera.main; if (cam) { cam.transform.position = new Vector3(0, 2.8f, 12); cam.transform.LookAt(new Vector3(0, 1.15f, 0)); cam.fieldOfView = 38f; } }
        void OnDestroy() { foreach (var graph in graphs) if (graph.IsValid()) graph.Destroy(); }
    }
}
