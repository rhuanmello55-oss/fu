using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Animations;
using System;
using System.IO;

public sealed class FutProLocomotionLab : EditorWindow
{
    const string PrefabPath="Assets/ExternalAnimationTests/Player_Sandbox.prefab";
    readonly string[] labels={"TESTAR JOG","TESTAR SPRINT","TESTAR LATERAL","TESTAR BACKWARD"};
    readonly string[] paths={
        "Assets/ExternalAnimationTests/Jog Forward Diagonal_Humanoid_Test.fbx",
        "Assets/ExternalAnimationTests/Run_sprint_Humanoid_Test.fbx",
        "Assets/ExternalAnimationTests/Jog Strafe Right_Humanoid_Test.fbx",
        "Assets/ExternalAnimationTests/Jog Backward Diagonal_Humanoid_Test.fbx"};
    GameObject prefab, instance; AnimationClip clip; string source; PreviewRenderUtility preview; PlayableGraph graph; AnimationClipPlayable playable; bool playing; float time;

    [MenuItem("Tools/FutPro/Locomotion Lab")]
    public static void Open(){ GetWindow<FutProLocomotionLab>("FutPro Locomotion Lab"); }
    void OnEnable(){ prefab=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath); preview=new PreviewRenderUtility(); preview.cameraFieldOfView=30; }
    void OnDisable(){ Stop(); if(preview!=null) preview.Cleanup(); }
    void OnGUI(){
        EditorGUILayout.LabelField("FUTPRO LOCOMOTION LAB",EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(prefab?"Player_Sandbox carregado: "+PrefabPath:"Player_Sandbox não encontrado.",prefab?MessageType.Info:MessageType.Error);
        for(int i=0;i<labels.Length;i++) if(GUILayout.Button(labels[i],GUILayout.Height(34))) Load(paths[i]);
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("FBX",source??"Nenhum selecionado");
        EditorGUILayout.LabelField("Clip",clip?clip.name:"Nenhum carregado");
        EditorGUILayout.LabelField("Avatar",Status());
        using(new EditorGUI.DisabledScope(clip==null)){ GUILayout.BeginHorizontal(); if(GUILayout.Button(playing?"PAUSE":"PLAY")) playing=!playing; if(GUILayout.Button("RESET")){time=0;playing=false;ApplyTime();} if(GUILayout.Button("FRAME -")){time=Mathf.Max(0,time-1f/30f);ApplyTime();} if(GUILayout.Button("FRAME +")){time=Mathf.Min(clip.length,time+1f/30f);ApplyTime();} GUILayout.EndHorizontal(); EditorGUILayout.LabelField($"Tempo {time:0.000}s / {(clip?clip.length:0):0.000}s | Frame {(int)(time*30f)}"); }
        var rect=GUILayoutUtility.GetRect(10,300,GUILayout.ExpandWidth(true)); if(preview!=null){ EditorGUI.DrawRect(rect,new Color(.12f,.13f,.15f)); }
        if(playing&&clip!=null){time+=(float)(EditorApplication.timeSinceStartup-lastTick); if(time>clip.length)time=0; ApplyTime(); lastTick=EditorApplication.timeSinceStartup; Repaint();}
    }
    double lastTick;
    string Status(){ if(instance==null)return "Selecione uma animação"; var a=instance.GetComponentInChildren<Animator>(); return a&&a.avatar&&a.avatar.isValid&&a.avatar.isHuman?"Avatar Humanoid válido":"Avatar inválido ou não Humanoid"; }
    void Load(string path){ Stop(); source=path; clip=null; if(!File.Exists(path)){Repaint();return;} foreach(var o in AssetDatabase.LoadAllAssetsAtPath(path)) if(o is AnimationClip c){clip=c;break;} if(prefab!=null){instance=(GameObject)PrefabUtility.InstantiatePrefab(prefab); instance.hideFlags=HideFlags.HideAndDontSave; var a=instance.GetComponentInChildren<Animator>(); if(a!=null&&clip!=null){graph=PlayableGraph.Create("LocomotionLab"); playable=AnimationClipPlayable.Create(graph,clip); var output=AnimationPlayableOutput.Create(graph,"Locomotion",a); output.SetSourcePlayable(playable); graph.Play(); ApplyTime();}} Repaint();}
    void ApplyTime(){if(graph.IsValid())playable.SetTime(time);}
    void Stop(){if(graph.IsValid())graph.Destroy(); if(instance!=null)DestroyImmediate(instance);instance=null;}
}
