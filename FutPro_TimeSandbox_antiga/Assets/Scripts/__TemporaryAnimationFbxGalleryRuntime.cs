#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Animations;

[System.Serializable]
public class TemporaryFbxGalleryEntry
{
    public string label;
    public string category;
    public GameObject prefab;
    public AnimationClip clip;
}

[ExecuteAlways]
public class TemporaryFbxGalleryDriver : MonoBehaviour
{
    public List<TemporaryFbxGalleryEntry> entries = new List<TemporaryFbxGalleryEntry>();
    private readonly List<PlayableGraph> graphs = new List<PlayableGraph>();
    private bool initialized;

    private void OnEnable() { if (!Application.isPlaying) BuildGraphs(); }
    private void Start()
    {
        var app = FindAnyObjectByType<FutPro.FutProApp>();
        if (app != null) Destroy(app.gameObject);
        foreach (var canvas in FindObjectsByType<Canvas>()) canvas.enabled = false;
        BuildGraphs();
        StartCoroutine(CaptureEvidence());
    }
    private void OnDisable() { StopGraphs(); }
    private void OnDestroy() { StopGraphs(); }

    private void BuildGraphs()
    {
        if (initialized || entries == null || entries.Count == 0) return;
        initialized = true;
        for (int i = 0; i < entries.Count; i++)
        {
            var entry = entries[i];
            var root = GameObject.Find("Preview_" + i.ToString("00"));
            if (root == null || entry.clip == null) continue;
            var animator = root.GetComponentInChildren<Animator>(true);
            if (animator == null) continue;
            animator.runtimeAnimatorController = null;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            var graph = PlayableGraph.Create("FBX Preview " + entry.label);
            graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            var output = AnimationPlayableOutput.Create(graph, entry.label, animator);
            var playable = AnimationClipPlayable.Create(graph, entry.clip);
            playable.SetApplyFootIK(false);
            playable.SetApplyPlayableIK(false);
            output.SetSourcePlayable(playable);
            graph.Play();
            graphs.Add(graph);
        }
    }


    private IEnumerator CaptureEvidence()
    {
        var evidence = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "AnimationAuditEvidence");
        Directory.CreateDirectory(evidence);
        for (int i = 1; i <= 3; i++)
        {
            yield return new WaitForSeconds(1.0f);
            ScreenCapture.CaptureScreenshot(Path.Combine(evidence, "gallery-frame-" + i.ToString("00") + ".png"));
        }
    }
    private void StopGraphs()
    {
        foreach (var graph in graphs) if (graph.IsValid()) graph.Destroy();
        graphs.Clear();
        initialized = false;
    }
}
#endif









