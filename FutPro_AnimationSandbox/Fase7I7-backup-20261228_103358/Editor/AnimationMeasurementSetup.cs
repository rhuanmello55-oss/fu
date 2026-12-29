using UnityEditor;
using UnityEngine;

/// <summary>
/// Helper component que configura o Animator a partir de um AnimationClip.
/// Este componente é removido após a inicialização.
/// </summary>
public class AnimationMeasurementSetup : MonoBehaviour
{
    public HumanAvatar avatar;
    public bool initialized = false;
    
    // Referência temporária - será removida após setup
    [SerializeField] private AnimationClip sourceClip;
    
    // Para o inspector não mostrar warnings
    //[HideInInspector]
    //public bool showDefaults = false;
    
    /// <summary>
    /// Inicializa o animator carregando o avatar do clip de animação.
    /// </summary>
    /// <param name="clip">O AnimationClip de origem</param>
    public void SetupFromClip(AnimationClip clip)
    {
        if (clip == null) return;
        
        sourceClip = clip;
        
        // Build human avatar from the clip
        avatar = AvatarBuilder.BuildHumanAvatar(clip);
        
        if (avatar != null)
        {
            var animator = GetComponent<Animator>();
            if (animator != null)
            {
                animator.avatar = avatar;
                animator.applyRootMotion = false; // Crucial: FutProMobile controla displacement via gameplay
                animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
                initialized = true;
                
                Debug.Log($"[AnimationMeasurement] Avatar configurado para {clip.name}");
                Debug.Log($"[AnimationMeasurement] Avatar isValid: {avatar.isValid}");
                Debug.Log($"[AnimationMeasurement] Avatar isHuman: {avatar.isHuman}");
            }
            else
            {
                Debug.LogError("[AnimationMeasurement] Nenhum Animator encontrado no objeto");
            }
        }
        else
        {
            Debug.LogError($"[AnimationMeasurement] Falha ao construir avatar do clip {clip.name}");
        }
    }
    
    /// <summary>
    /// Remove o componente após a inicialização (cleanup).
    /// </summary>
    [ContextMenu("Cleanup e Remover")]
    public void Cleanup()
    {
        // Não destruir o objeto, apenas marcar para remoção
        // O objeto de preview será destruído pelo Measurement Lab
        initialized = false;
    }
    
#if UNITY_EDITOR
    [DidReloadScripts]
    private static void OnScriptsReloaded()
    {
        // Limpeza automática ao recarregar scripts
        var setupComponents = FindObjectsOfType<AnimationMeasurementSetup>();
        foreach (var comp in setupComponents)
        {
            if (comp == null || comp.initialized)
                DestroyImmediate(comp);
        }
#endif
#endif
    }