using System;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Fase 7I.2 (sandbox): adiciona estados de locomoção ao Player.controller do
// sandbox com os clips da Fase 7I (humanoid válido; visual = AJUSTAR/PENDENTE
// na 7I.1 — nenhum aprovado). Não toca no projeto principal.
// Uso: -executeMethod Fase7I2Setup.AddLocomotionStates
public static class Fase7I2Setup
{
    const string ControllerPath = "Assets/Resources/Player.controller";

    static AnimationClip LoadClip(string assetPath)
    {
        AnimationClip fallback = null;
        foreach (var a in AssetDatabase.LoadAllAssetsAtPath(assetPath))
        {
            if (!(a is AnimationClip clip)) continue;
            if (clip.name.StartsWith("__preview__")) return clip;
            if (fallback == null) fallback = clip;
        }
        return fallback;
    }

    static AnimatorState FindState(AnimatorStateMachine sm, string name)
    {
        foreach (var child in sm.states)
            if (child.state != null && child.state.name == name) return child.state;
        return null;
    }

    public static void AddLocomotionStates()
    {
        EditorApplication.Exit(AddLocomotionStatesCore());
    }

    // Sem Exit: seguro para rodar na instancia aberta do Editor (Fase 7I.3).
    public static int AddLocomotionStatesCore()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null) { Debug.LogError("[Fase7I2] controller nao encontrado: " + ControllerPath); return 2; }
        var sm = controller.layers[0].stateMachine;

        var additions = new[]
        {
            // estado, FBX humanoid-test da Fase 7I
            new { State = "Walk",     Fbx = "Assets/ExternalAnimationTests/Jog Forward Diagonal_Humanoid_Test.fbx" },
            new { State = "Jog",      Fbx = "Assets/ExternalAnimationTests/Jog Forward Diagonal_Humanoid_Test.fbx" },
            new { State = "Sprint",   Fbx = "Assets/ExternalAnimationTests/Run_sprint_Humanoid_Test.fbx" },
            new { State = "Lateral",  Fbx = "Assets/ExternalAnimationTests/Jog Strafe Right_Humanoid_Test.fbx" },
            new { State = "Backward", Fbx = "Assets/ExternalAnimationTests/Jog Backward Diagonal_Humanoid_Test.fbx" },
        };

        foreach (var add in additions)
        {
            if (FindState(sm, add.State) != null)
            {
                Debug.Log($"[Fase7I2] estado {add.State} ja existe, ignorado");
                continue;
            }
            var clip = LoadClip(add.Fbx);
            if (clip == null) { Debug.LogError($"[Fase7I2] clip nao encontrado em {add.Fbx}"); return 3; }
            var state = sm.AddState(add.State);
            state.motion = clip;
            state.speed = 1f;
            Debug.Log($"[Fase7I2] estado {add.State} <- {add.Fbx} clip={clip.name} len={clip.length:F2}s loop={clip.isLooping}");
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("[Fase7I2] Player.controller do sandbox atualizado");
        return 0;
    }
}
