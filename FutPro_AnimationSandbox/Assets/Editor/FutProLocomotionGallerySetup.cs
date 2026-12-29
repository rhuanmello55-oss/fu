using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class FutProLocomotionGallerySetup
{
    const string ScenePath="Assets/__TemporaryLocomotionGallery.unity";
    const string PrefabPath="Assets/ExternalAnimationTests/Player_Sandbox.prefab";
    static readonly string[] Labels={"JOG","SPRINT","LATERAL","BACKWARD"};
    static readonly string[] Paths={"Assets/ExternalAnimationTests/Jog Forward Diagonal_Humanoid_Test.fbx","Assets/ExternalAnimationTests/Run_sprint_Humanoid_Test.fbx","Assets/ExternalAnimationTests/Jog Strafe Right_Humanoid_Test.fbx","Assets/ExternalAnimationTests/Jog Backward Diagonal_Humanoid_Test.fbx"};
    [MenuItem("Tools/FutPro/Build Locomotion Comparison Gallery")]
    public static void Build(){
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath); if(!prefab){Debug.LogError("Player_Sandbox.prefab não encontrado");return;}
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single); scene.name="__TemporaryLocomotionGallery";
        var root=new GameObject("FutPro Locomotion Gallery"); var driver=root.AddComponent<FutProLocomotionGalleryRuntime>();
        for(int i=0;i<Paths.Length;i++){ AnimationClip clip=null; foreach(var o in AssetDatabase.LoadAllAssetsAtPath(Paths[i])) if(o is AnimationClip c){clip=c;break;} var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab); go.name="Locomotion_"+i.ToString("00")+"_"+Labels[i]; go.transform.position=new Vector3((i-1.5f)*2.4f,0,0); go.transform.SetParent(root.transform); if(clip) driver.clips.Add(clip); var text=new GameObject("Label_"+Labels[i]); text.transform.position=go.transform.position+Vector3.up*2.5f; text.transform.SetParent(root.transform); var tm=text.AddComponent<TextMesh>(); tm.text=Labels[i]; tm.characterSize=.12f; tm.anchor=TextAnchor.MiddleCenter; tm.alignment=TextAlignment.Center; }
        var floor=GameObject.CreatePrimitive(PrimitiveType.Plane); floor.name="Comparison Floor"; floor.transform.localScale=new Vector3(1.2f,1,1.2f); floor.transform.SetParent(root.transform);
        var cam=new GameObject("Comparison Camera"); cam.tag="MainCamera"; cam.transform.position=new Vector3(0,2.1f,11f); cam.transform.rotation=Quaternion.Euler(8,180,0); var camera=cam.AddComponent<Camera>(); camera.orthographic=true; camera.orthographicSize=3.4f; camera.transform.LookAt(new Vector3(0,1,0));
        var light=new GameObject("Comparison Key Light"); light.transform.rotation=Quaternion.Euler(35,-25,0); var l=light.AddComponent<Light>(); l.type=LightType.Directional; l.intensity=1.2f;
        EditorSceneManager.SaveScene(scene,ScenePath); AssetDatabase.Refresh(); Debug.Log("Locomotion gallery created: "+ScenePath);
    }
}
