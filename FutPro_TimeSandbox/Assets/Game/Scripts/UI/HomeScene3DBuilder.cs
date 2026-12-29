using UnityEngine;

namespace FootballLegends.UI
{
    /// <summary>
    /// Constrói a cena 3D da Home Screen no Unity: estádio, gramado, traves,
    /// refletores, iluminação e jogador 3D em destaque.
    /// </summary>
    public class HomeScene3DBuilder : MonoBehaviour
    {
        [Header("External 3D Models (FBX/GLB)")]
        [SerializeField] private GameObject stadiumPrefab;
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private RuntimeAnimatorController playerAnimatorController;

        [Header("Materials & Shaders")]
        [SerializeField] private Material pitchMaterial;
        [SerializeField] private Material stadiumMaterial;

        [Header("Showcase Player")]
        [SerializeField] private Color kitPrimaryColor = new Color(0.11f, 0.30f, 0.85f);
        [SerializeField] private Color kitSecondaryColor = new Color(0.06f, 0.09f, 0.16f);
        [SerializeField] private Color skinColor = new Color(0.84f, 0.61f, 0.40f);

        private Transform showcasePlayerRoot;
        private Transform cameraTransform;

        private void Awake()
        {
            BuildLighting();
            BuildPitch();
            BuildStadium();
            BuildShowcasePlayer();
            SetupCamera();
        }

        private void Update()
        {
            float t = Time.time;
            if (showcasePlayerRoot != null)
            {
                showcasePlayerRoot.position = new Vector3(0f, Mathf.Sin(t * 2f) * 0.015f, 8.2f);
            }
            if (cameraTransform != null)
            {
                cameraTransform.position = new Vector3(Mathf.Sin(t * 0.25f) * 0.7f, 2.2f, 13.8f);
                cameraTransform.LookAt(new Vector3(0f, 1.35f, 6.5f));
            }
        }

        private void SetupCamera()
        {
            if (Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
                cameraTransform.position = new Vector3(0f, 2.2f, 13.8f);
                cameraTransform.LookAt(new Vector3(0f, 1.35f, 6.5f));
            }
        }

        private void BuildLighting()
        {
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.05f, 0.10f, 0.19f);
            RenderSettings.fogDensity = 0.0042f;

            var sunGo = new GameObject("StadiumKeyLight");
            sunGo.transform.SetParent(transform);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.96f, 0.89f);
            sun.intensity = 1.6f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        }

        private void BuildPitch()
        {
            var pitch = GameObject.CreatePrimitive(PrimitiveType.Plane);
            pitch.name = "Pitch3D";
            pitch.transform.SetParent(transform);
            pitch.transform.localScale = new Vector3(7.6f, 1f, 11.5f);
            var mat = pitchMaterial != null ? pitchMaterial : new Material(Shader.Find("Standard"));
            if (pitchMaterial == null)
            {
                mat.color = new Color(0.17f, 0.43f, 0.16f);
                mat.SetFloat("_Glossiness", 0.15f);
            }
            pitch.GetComponent<Renderer>().material = mat;
        }

        private void BuildStadium()
        {
            if (stadiumPrefab != null)
            {
                var inst = Instantiate(stadiumPrefab, transform);
                inst.name = "Stadium3D_Model";
                return;
            }

            var standMat = stadiumMaterial != null ? stadiumMaterial : new Material(Shader.Find("Standard"));
            if (stadiumMaterial == null) standMat.color = new Color(0.09f, 0.13f, 0.21f);

            CreateStand("StandNorth", new Vector3(0f, 8f, -68f), new Vector3(106f, 16f, 22f), standMat);
            CreateStand("StandSouth", new Vector3(0f, 8f, 68f), new Vector3(106f, 16f, 22f), standMat);
            CreateStand("StandEast", new Vector3(52f, 8f, 0f), new Vector3(22f, 16f, 120f), standMat);
            CreateStand("StandWest", new Vector3(-52f, 8f, 0f), new Vector3(22f, 16f, 120f), standMat);
        }

        private void CreateStand(string standName, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = standName;
            go.transform.SetParent(transform);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().material = mat;
        }

        private void BuildShowcasePlayer()
        {
            if (playerPrefab != null)
            {
                var inst = Instantiate(playerPrefab, new Vector3(0f, 0f, 8.2f), Quaternion.identity, transform);
                inst.name = "ShowcasePlayer3D_Model";
                var animator = inst.GetComponentInChildren<Animator>();
                if (animator == null) animator = inst.AddComponent<Animator>();
                if (playerAnimatorController != null) animator.runtimeAnimatorController = playerAnimatorController;
                showcasePlayerRoot = inst.transform;
                return;
            }

            var root = new GameObject("ShowcasePlayer3D");
            root.transform.SetParent(transform);
            root.transform.position = new Vector3(0f, 0f, 8.2f);
            showcasePlayerRoot = root.transform;

            var matKit = new Material(Shader.Find("Standard")) { color = kitPrimaryColor };
            var matShorts = new Material(Shader.Find("Standard")) { color = kitSecondaryColor };
            var matSkin = new Material(Shader.Find("Standard")) { color = skinColor };

            CreatePart("Torso", PrimitiveType.Cylinder, root.transform, new Vector3(0f, 1.25f, 0f), new Vector3(0.42f, 0.28f, 0.30f), matKit);
            CreatePart("Head", PrimitiveType.Sphere, root.transform, new Vector3(0f, 1.72f, 0f), new Vector3(0.24f, 0.27f, 0.24f), matSkin);
            CreatePart("Shorts", PrimitiveType.Cylinder, root.transform, new Vector3(0f, 0.92f, 0f), new Vector3(0.32f, 0.14f, 0.26f), matShorts);
            CreatePart("LegLeft", PrimitiveType.Cylinder, root.transform, new Vector3(-0.11f, 0.45f, 0f), new Vector3(0.12f, 0.38f, 0.12f), matSkin);
            CreatePart("LegRight", PrimitiveType.Cylinder, root.transform, new Vector3(0.11f, 0.45f, 0f), new Vector3(0.12f, 0.38f, 0.12f), matSkin);
            CreatePart("ArmLeft", PrimitiveType.Cylinder, root.transform, new Vector3(-0.28f, 1.22f, 0f), new Vector3(0.09f, 0.26f, 0.09f), matSkin);
            CreatePart("ArmRight", PrimitiveType.Cylinder, root.transform, new Vector3(0.28f, 1.22f, 0f), new Vector3(0.09f, 0.26f, 0.09f), matSkin);
        }

        private void CreatePart(string partName, PrimitiveType type, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = partName;
            go.transform.SetParent(parent);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().material = mat;
        }
    }
}
