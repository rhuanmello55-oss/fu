using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor-only preparation and validation for the existing FutPro match bootstrap.
/// This intentionally does not add runtime gameplay components: FutProApp, MatchSim,
/// and Stadium already own the match lifecycle and are created/used at runtime.
/// </summary>
public static class FutProMatchMvpSetup
{
    private const string ScenePath = "Assets/FutPro_Match_MVP.unity";

    [MenuItem("Tools/FutPro/Prepare Match MVP Scene")]
    public static void PrepareMatchMvpScene()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var root = GameObject.Find("Match_Root");
        if (root == null)
        {
            root = new GameObject("Match_Root");
            Undo.RegisterCreatedObjectUndo(root, "Create Match_Root");
        }

        root.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        root.transform.localScale = Vector3.one;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("FutPro: Match MVP preparada. Match_Root é apenas um marcador; o gameplay existente continua sendo inicializado por FutProApp/MatchSim/Stadium.");
    }

    [MenuItem("Tools/FutPro/Validate Match MVP Scene")]
    public static void ValidateMatchMvpScene()
    {
        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.path != ScenePath)
        {
            Debug.LogError($"FutPro: abra {ScenePath} antes de validar a cena MVP.");
            return;
        }

        var root = GameObject.Find("Match_Root");
        var camera = Object.FindFirstObjectByType<Camera>();
        var light = Object.FindFirstObjectByType<Light>();
        var appType = System.Type.GetType("FutPro.FutProApp, Assembly-CSharp");
        var simType = System.Type.GetType("FutPro.MatchSim, Assembly-CSharp");
        var stadiumType = System.Type.GetType("FutPro.Stadium, Assembly-CSharp");

        if (root == null) Debug.LogError("FutPro: Match_Root ausente.");
        else Debug.Log("FutPro: Match_Root encontrado.");
        if (camera == null) Debug.LogError("FutPro: câmera inicial ausente.");
        else Debug.Log($"FutPro: câmera inicial encontrada ({camera.name}).");
        if (light == null) Debug.LogError("FutPro: iluminação inicial ausente.");
        else Debug.Log($"FutPro: iluminação inicial encontrada ({light.name}).");

        Debug.Log($"FutPro: FutProApp={(appType != null ? "encontrado" : "não encontrado")}, MatchSim={(simType != null ? "encontrado" : "não encontrado")}, Stadium={(stadiumType != null ? "encontrado" : "não encontrado")}.");
        Debug.Log("FutPro: a partida real cria campo, jogadores, bola, câmera e HUD em runtime; nenhum sistema paralelo foi adicionado.");
    }
}
