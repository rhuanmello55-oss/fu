using UnityEditor;
using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;

public static class FutProPhase7IAutomation
{
    [MenuItem("Tools/FutPro/Run Fase 7I Automated Audit")]
    public static void Run()
    {
        string folder="Assets/ExternalAnimationTests/Reports/Fase7I";
        Directory.CreateDirectory(Path.Combine(Application.dataPath,"ExternalAnimationTests/Reports/Fase7I"));
        string[] labels={"Jog","Sprint","Lateral","Backward"};
        string[] paths={
            "Assets/ExternalAnimationTests/Jog Forward Diagonal_Humanoid_Test.fbx",
            "Assets/ExternalAnimationTests/Run_sprint_Humanoid_Test.fbx",
            "Assets/ExternalAnimationTests/Jog Strafe Right_Humanoid_Test.fbx",
            "Assets/ExternalAnimationTests/Jog Backward Diagonal_Humanoid_Test.fbx"};
        var rows=new List<string>{"# Fase 7I - Auditoria automatizada","","Player: Assets/ExternalAnimationTests/Player_Sandbox.prefab","","| Movimento | FBX | Clip | Duração | FPS | Frames | Avatar | Status visual |","|---|---|---|---:|---:|---:|---|---|"};
        string json="[";
        for(int i=0;i<paths.Length;i++)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ExternalAnimationTests/Player_Sandbox.prefab");
            var animator=prefab?prefab.GetComponentInChildren<Animator>(true):null;
            var avatar=animator?animator.avatar:null;
            var assets=AssetDatabase.LoadAllAssetsAtPath(paths[i]);
            AnimationClip clip=null;
            foreach(var a in assets) if(a is AnimationClip){clip=(AnimationClip)a;break;}
            var valid=avatar&&avatar.isValid&&avatar.isHuman&&clip;
            float dur=clip?clip.length:0; int frames=clip?Mathf.CeilToInt(dur*clip.frameRate):0;
            if(i>0)json+=",";
            json+="{\"movement\":\""+labels[i]+"\",\"fbx\":\""+paths[i]+"\",\"clip\":\""+(clip?clip.name:"missing")+"\",\"duration\":"+dur.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+",\"fps\":"+(clip?clip.frameRate:0).ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+",\"frames\":"+frames+",\"avatarValid\":"+(avatar&&avatar.isValid?"true":"false")+",\"avatarHuman\":"+(avatar&&avatar.isHuman?"true":"false")+",\"loaded\":"+(valid?"true":"false")+",\"visualStatus\":\"PENDENTE\"}";
            rows.Add("| "+labels[i]+" | "+Path.GetFileName(paths[i])+" | "+(clip?clip.name:"missing")+" | "+dur.ToString("F3")+" | "+(clip?clip.frameRate:0).ToString("F2")+" | "+frames+" | "+(avatar&&avatar.isValid&&avatar.isHuman?"válido":"inválido")+" | PENDENTE |");
        }
        json+="]";
        rows.Add(""); rows.Add("## Vídeos"); rows.Add(""); rows.Add("MP4 não gerados: o projeto não possui Unity Recorder e não há uma sequência renderizada real disponível para o FFmpeg. Nenhum vídeo falso foi criado."); rows.Add(""); rows.Add("A validade técnica foi automatizada; a aprovação visual continua pendente.");
        File.WriteAllText(Path.Combine(Application.dataPath,"ExternalAnimationTests/Reports/Fase7I/Fase7I_Technical.json"),json);
        File.WriteAllLines(Path.Combine(Application.dataPath,"ExternalAnimationTests/Reports/Fase7I/Fase7I_Report.md"),rows);
        AssetDatabase.Refresh();
        Debug.Log("[Fase7I] Automated audit complete");
    }
}
