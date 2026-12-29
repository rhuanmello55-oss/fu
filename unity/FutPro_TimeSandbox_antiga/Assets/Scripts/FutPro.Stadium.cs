using System.Collections.Generic;
using UnityEngine;

namespace FutPro
{
    public static class Stadium
    {
        static readonly Dictionary<int, Material> Materials = new Dictionary<int, Material>();

        public static GameObject Build(out Camera camera)
        {
            var loadedMeridiano = Resources.Load("Stadium/MeridianoFC_Stadium");
            var meridianoPrefab = loadedMeridiano as GameObject;
            if (meridianoPrefab != null)
                return BuildMeridiano(meridianoPrefab, out camera);

            if (loadedMeridiano != null)
                Debug.LogWarning("[FutPro.Stadium] MeridianoFC_Stadium foi encontrado, mas não é um GameObject utilizável; usando o fallback antigo.");

            Debug.LogWarning("[FutPro.Stadium] MeridianoFC_Stadium indisponível; usando o estádio visual antigo.");
            return BuildLegacy(out camera);
        }

        static GameObject BuildMeridiano(GameObject prefab, out Camera camera)
        {
            var world = new GameObject("MatchWorld");
            var sun = new GameObject("MatchSun").AddComponent<Light>();
            sun.transform.SetParent(world.transform, false);
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
            sun.shadows = QualitySettings.shadows == ShadowQuality.Disable ? LightShadows.None : LightShadows.Soft;
            RenderSettings.fog = false;
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);

            var stadium = Object.Instantiate(prefab, world.transform, false);
            stadium.name = "MeridianoFC_Stadium";

            var camObject = new GameObject("MatchCamera");
            camObject.transform.SetParent(world.transform, false);
            camObject.tag = "MainCamera";
            camera = camObject.AddComponent<Camera>();
            camera.fieldOfView = 42f;
            camera.nearClipPlane = 0.15f;
            camera.farClipPlane = 280f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.42f, 0.66f, 0.86f);
            camera.transform.position = new Vector3(-10f, 13.5f, 19f);
            camera.transform.LookAt(new Vector3(0f, 1.1f, 0f));
            return world;
        }

        static GameObject BuildLegacy(out Camera camera)
        {
            var world = new GameObject("MatchWorld");
            var sun = new GameObject("MatchSun").AddComponent<Light>();
            sun.transform.SetParent(world.transform, false);
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
            sun.shadows = QualitySettings.shadows == ShadowQuality.Disable ? LightShadows.None : LightShadows.Soft;
            RenderSettings.fog = false;

            Box(world, "Ground", new Vector3(0f, -0.42f, 0f), new Vector3(132f, 0.8f, 94f), new Color(0.05f, 0.09f, 0.14f));
            Box(world, "PitchBase", new Vector3(0f, -0.12f, 0f), new Vector3(106f, 0.3f, 70f), new Color(0.08f, 0.38f, 0.16f));
            for (var i = 0; i < 18; i++)
            {
                var x = -50f + i * (100f / 18f);
                var grass = i % 2 == 0 ? new Color(0.18f, 0.58f, 0.26f) : new Color(0.08f, 0.36f, 0.15f);
                Box(world, "GrassStripe", new Vector3(x + 2.78f, 0.045f, 0f), new Vector3(5.56f, 0.05f, 68f), grass);
            }
            Markings(world);
            Goal(world, 1f);
            Goal(world, -1f);
            Corners(world);
            Stands(world);
            Ads(world);

            var camObject = new GameObject("MatchCamera");
            camObject.transform.SetParent(world.transform, false);
            camObject.tag = "MainCamera";
            camera = camObject.AddComponent<Camera>();
            camera.fieldOfView = 42f;
            camera.nearClipPlane = 0.15f;
            camera.farClipPlane = 280f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.42f, 0.66f, 0.86f);
            camera.transform.position = new Vector3(-10f, 13.5f, 19f);
            camera.transform.LookAt(new Vector3(0f, 1.1f, 0f));
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);
            return world;
        }

        static void Markings(GameObject world)
        {
            var white = new Color(0.88f, 0.94f, 0.89f);
            Box(world, "Halfway", new Vector3(0f, 0.105f, 0f), new Vector3(0.16f, 0.035f, 68f), white);
            Box(world, "TouchNorth", new Vector3(0f, 0.105f, 34f), new Vector3(100f, 0.035f, 0.16f), white);
            Box(world, "TouchSouth", new Vector3(0f, 0.105f, -34f), new Vector3(100f, 0.035f, 0.16f), white);
            Box(world, "GoalLineEast", new Vector3(50f, 0.105f, 0f), new Vector3(0.16f, 0.035f, 68f), white);
            Box(world, "GoalLineWest", new Vector3(-50f, 0.105f, 0f), new Vector3(0.16f, 0.035f, 68f), white);
            Circle(world, "CenterCircle", new Vector3(0f, 0.14f, 0f), 9.15f, white);
            Box(world, "CenterSpot", new Vector3(0f, 0.155f, 0f), new Vector3(0.38f, 0.04f, 0.38f), white);
            for (var sign = -1; sign <= 1; sign += 2)
            {
                var x = sign * 41.5f;
                Box(world, "PenaltyTop", new Vector3(x, 0.105f, 20.2f), new Vector3(17f, 0.035f, 0.16f), white);
                Box(world, "PenaltyBottom", new Vector3(x, 0.105f, -20.2f), new Vector3(17f, 0.035f, 0.16f), white);
                Box(world, "PenaltySide", new Vector3(sign * 33f, 0.105f, 0f), new Vector3(0.16f, 0.035f, 40.4f), white);
                Box(world, "SixTop", new Vector3(sign * 47f, 0.105f, 9.2f), new Vector3(6f, 0.035f, 0.16f), white);
                Box(world, "SixBottom", new Vector3(sign * 47f, 0.105f, -9.2f), new Vector3(6f, 0.035f, 0.16f), white);
                Box(world, "SixSide", new Vector3(sign * 44f, 0.105f, 0f), new Vector3(0.16f, 0.035f, 18.4f), white);
                Box(world, "PenaltySpot", new Vector3(sign * 39f, 0.155f, 0f), new Vector3(0.32f, 0.04f, 0.32f), white);
            }
        }

        static void Corners(GameObject world)
        {
            var pole = new Color(0.92f, 0.92f, 0.88f);
            var flag = new Color(0.92f, 0.18f, 0.16f);
            for (var x = -1; x <= 1; x += 2)
            for (var z = -1; z <= 1; z += 2)
            {
                Box(world, "CornerPole", new Vector3(x * 50f, 0.75f, z * 34f), new Vector3(0.07f, 1.5f, 0.07f), pole);
                Box(world, "CornerFlag", new Vector3(x * 50f + x * 0.22f, 1.38f, z * 34f), new Vector3(0.42f, 0.24f, 0.04f), flag);
            }
        }

        static void Goal(GameObject world, float sign)
        {
            var x = sign * 50.5f;
            var metal = new Color(0.87f, 0.92f, 0.94f);
            Box(world, "GoalPost", new Vector3(x, 1.22f, -3.66f), new Vector3(0.18f, 2.44f, 0.18f), metal);
            Box(world, "GoalPost", new Vector3(x, 1.22f, 3.66f), new Vector3(0.18f, 2.44f, 0.18f), metal);
            Box(world, "GoalCrossbar", new Vector3(x, 2.44f, 0f), new Vector3(0.18f, 0.18f, 7.5f), metal);
            var backX = sign * 54.4f;
            var net = new Color(0.78f, 0.86f, 0.90f);
            for (var i = 0; i <= 10; i++)
            {
                var z = -3.65f + i * 0.73f;
                Box(world, "GoalNetVertical", new Vector3(Mathf.Lerp(x, backX, 0.5f), 1.22f, z), new Vector3(3.9f, 0.028f, 0.028f), net);
                Box(world, "GoalNetBack", new Vector3(backX, 1.22f, z), new Vector3(0.028f, 2.44f, 0.028f), net);
            }
            for (var i = 0; i <= 7; i++)
            {
                var y = 0.12f + i * 0.33f;
                Box(world, "GoalNetHorizontal", new Vector3(Mathf.Lerp(x, backX, 0.5f), y, 0f), new Vector3(3.9f, 0.028f, 7.3f), net);
                Box(world, "GoalNetBackRow", new Vector3(backX, y, 0f), new Vector3(0.028f, 0.028f, 7.3f), net);
            }
        }

        static void Stands(GameObject world)
        {
            var palette = new[] { new Color(0.10f, 0.17f, 0.27f), new Color(0.14f, 0.23f, 0.35f), new Color(0.19f, 0.29f, 0.40f) };
            for (var side = -1; side <= 1; side += 2)
            {
                for (var row = 0; row < 6; row++)
                for (var segment = 0; segment < 12; segment++)
                {
                    var crowd = (row + segment) % 3 == 0 ? new Color(0.72f, 0.22f, 0.18f) : palette[(row + segment) % palette.Length];
                    Box(world, "StandSection", new Vector3(-46f + segment * 8.35f, 1.05f + row * 0.95f, side * (38.6f + row * 1.45f)), new Vector3(8.05f, 0.9f, 2.3f), crowd);
                }
                Box(world, "StandRoof", new Vector3(0f, 7.4f, side * 43.2f), new Vector3(104f, 0.28f, 9.5f), new Color(0.12f, 0.16f, 0.22f));
            }
            for (var end = -1; end <= 1; end += 2)
            for (var row = 0; row < 4; row++)
                Box(world, "EndStand", new Vector3(end * (56f + row * 1.5f), 1.1f + row * 0.9f, 0f), new Vector3(2.4f, 0.85f, 62f), palette[row % palette.Length]);
        }

        static void Ads(GameObject world)
        {
            for (var side = -1; side <= 1; side += 2)
            for (var i = 0; i < 5; i++)
            {
                var x = -40f + i * 20f;
                Box(world, "FutProAdBoard", new Vector3(x, 0.8f, side * 36.2f), new Vector3(17f, 1.5f, 0.35f), new Color(0.02f, 0.13f, 0.22f));
                var textObject = new GameObject("FutProAdText");
                textObject.transform.SetParent(world.transform, false);
                textObject.transform.position = new Vector3(x, 0.85f, side * 36f);
                textObject.transform.rotation = Quaternion.Euler(0f, side < 0 ? 180f : 0f, 0f);
                var text = textObject.AddComponent<TextMesh>();
                text.text = "FUT PRO  ·  MOBILE";
                text.fontSize = 48;
                text.characterSize = 0.11f;
                text.anchor = TextAnchor.MiddleCenter;
                text.color = new Color(0.25f, 0.88f, 0.97f);
            }
        }

        static void Box(GameObject world, string name, Vector3 position, Vector3 scale, Color color)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(world.transform, false);
            box.transform.position = position;
            box.transform.localScale = scale;
            var collider = box.GetComponent<Collider>();
            if (collider != null) Object.Destroy(collider);
            var renderer = box.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = Material(color);
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                renderer.receiveShadows = true;
            }
        }

        static void Circle(GameObject world, string name, Vector3 center, float radius, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(world.transform, false);
            var line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 72;
            line.startWidth = line.endWidth = 0.12f;
            line.sharedMaterial = Material(color);
            for (var i = 0; i < 72; i++)
            {
                var angle = i * Mathf.PI * 2f / 72f;
                line.SetPosition(i, center + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
            }
        }

        public static Material Unlit(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            Paint(material, color);
            return material;
        }

        public static Material Material(Color color)
        {
            var key = color.GetHashCode();
            if (Materials.TryGetValue(key, out var cached) && cached != null) return cached;
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Standard");
            var material = new Material(shader);
            Paint(material, color);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.06f);
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0f);
            if (material.HasProperty("_EnvironmentReflections")) material.SetFloat("_EnvironmentReflections", 0f);
            if (material.HasProperty("_SpecularHighlights")) material.SetFloat("_SpecularHighlights", 0f);
            material.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            material.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            Materials[key] = material;
            return material;
        }

        static void Paint(Material material, Color color)
        {
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            material.color = color;
        }
    }
}

