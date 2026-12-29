#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Animations;
using System.Collections;
using System.IO;

public class FutProLocomotionGalleryRuntime : MonoBehaviour
{
    public List<AnimationClip> clips = new List<AnimationClip>();
    public bool playing = true;
    readonly List<PlayableGraph> graphs = new List<PlayableGraph>();
    readonly List<AnimationClipPlayable> playables = new List<AnimationClipPlayable>();
    float elapsed;

    void OnEnable(){ Build(); }
    void Start(){
        var app=FindAnyObjectByType<FutPro.FutProApp>(); if(app) Destroy(app.gameObject);
        foreach(var canvas in FindObjectsByType<Canvas>()) canvas.enabled=false;
        Build();
        StartCoroutine(CaptureIndividualFrames());
    }
    IEnumerator CaptureEvidence(){
        var dir=Path.Combine(Application.dataPath,"ExternalAnimationTests/Reports/Fase7I/VisualFrames"); Directory.CreateDirectory(dir);
        for(int i=0;i<4;i++){ yield return new WaitForSeconds(0.75f); ScreenCapture.CaptureScreenshot(Path.Combine(dir,"locomotion_"+i.ToString("00")+".png")); }
    }
    IEnumerator CaptureIndividualFrames(){
        var dir=Path.Combine(Application.dataPath,"ExternalAnimationTests/Reports/Fase7I/IndividualFrames"); Directory.CreateDirectory(dir);
        var cam=Camera.main; var roots=new GameObject[clips.Count];
        for(int i=0;i<clips.Count;i++) roots[i]=GameObject.Find("Locomotion_"+i.ToString("00"));
        for(int i=0;i<clips.Count;i++){
            for(int j=0;j<roots.Length;j++) if(roots[j]) roots[j].SetActive(j==i);
            var target=roots[i]; if(cam&&target){cam.transform.position=new Vector3(target.transform.position.x,2.1f,7f); cam.transform.LookAt(target.transform.position+Vector3.up*1.1f);}
            if(i<playables.Count) playables[i].SetSpeed(0);
            for(int f=0;f<12;f++){ if(i<playables.Count) playables[i].SetTime(clips[i].length*f/12f); yield return new WaitForEndOfFrame(); ScreenCapture.CaptureScreenshot(Path.Combine(dir,Label(i)+"_frame_"+f.ToString("00")+".png")); }
        }
        for(int j=0;j<roots.Length;j++) if(roots[j]) roots[j].SetActive(true);
    }
    string Label(int i){return new[]{"JogForwardDiagonal","RunSprint","JogStrafeRight","JogBackwardDiagonal"}[i];}
    void Update(){
        if (Input.GetKeyDown(KeyCode.Space)){ playing=!playing; foreach(var g in graphs) if(g.IsValid()) g.GetRootPlayable(0).SetSpeed(playing?1:0); }
        if (Input.GetKeyDown(KeyCode.R)) ResetAll();
    }
    public void Build(){ if(graphs.Count>0 || clips.Count==0) return; for(int i=0;i<clips.Count;i++){
        var go=GameObject.Find("Locomotion_"+i.ToString("00")); if(!go||!clips[i]) continue; var a=go.GetComponentInChildren<Animator>(true); if(!a) continue;
        a.runtimeAnimatorController=null; a.applyRootMotion=false; a.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        var g=PlayableGraph.Create("FutPro Locomotion Gallery "+i); g.SetTimeUpdateMode(DirectorUpdateMode.GameTime); var o=AnimationPlayableOutput.Create(g,"Clip",a); var p=AnimationClipPlayable.Create(g,clips[i]); p.SetApplyFootIK(false); p.SetApplyPlayableIK(false); o.SetSourcePlayable(p); g.Play(); graphs.Add(g); playables.Add(p);
    }}
    public void ResetAll(){ elapsed=0; for(int i=0;i<playables.Count;i++) if(playables[i].IsValid()) playables[i].SetTime(0); }
    void OnDisable(){ foreach(var g in graphs) if(g.IsValid()) g.Destroy(); graphs.Clear(); playables.Clear(); }
}
#endif
