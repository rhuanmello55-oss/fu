using UnityEngine;
using UnityEngine.UI;

namespace FutPro
{
    public class TeamStage
    {
        public GameObject world;
        public Camera cam;
        readonly Transform[] cards = new Transform[11];
        readonly Transform[] shines = new Transform[11];
        readonly Vector3[] homes = new Vector3[11];
        readonly LineRenderer[] links = new LineRenderer[24];
        readonly float[] linkScore = new float[24];
        int linkCount;
        int selected = -1;
        float born;
        float swapUntil;
        int swapA = -1;
        int swapB = -1;
        Vector3 swapFromA;
        Vector3 swapFromB;
        Texture2D linkTex;
        Material linkMat;

        public void Build()
        {
            world = Stadium.Build(out cam);
            cam.fieldOfView = 36f;
            cam.transform.position = new Vector3(0f, 15.5f, -26f);
            cam.transform.LookAt(new Vector3(0f, 1.4f, 1f));
            RenderSettings.ambientLight = new Color(0.62f, 0.66f, 0.7f);
            born = Time.unscaledTime;
            linkTex = MakeLinkTexture();
            linkMat = Stadium.Unlit(Color.white);
            if (linkMat.HasProperty("_BaseMap")) linkMat.SetTexture("_BaseMap", linkTex);
            linkMat.mainTexture = linkTex;
            Rebuild();
        }

        public void Rebuild()
        {
            ClearCards();
            var lineup = Squad.CurrentLineup;
            var formation = Squad.Formations[lineup.formation];
            for (var i = 0; i < 11; i++)
            {
                homes[i] = SlotPosition(formation, i);
                cards[i] = MakeCard(i, lineup.slots[i], formation.labels[i], formation.roles[i], homes[i]);
            }
            BuildLinks(lineup, formation);
            selected = -1;
        }

        public void Tick()
        {
            if (cam == null) return;
            var t = Time.unscaledTime;
            cam.transform.position = new Vector3(Mathf.Sin(t * 0.35f) * 0.55f, 15.5f + Mathf.Sin(t * 0.22f) * 0.18f, -26f);
            cam.transform.LookAt(new Vector3(0f, 1.4f, 1f));

            if (linkMat != null)
            {
                var offset = new Vector2(-(t * 0.55f) % 1f, 0f);
                linkMat.mainTextureOffset = offset;
                if (linkMat.HasProperty("_BaseMap")) linkMat.SetTextureOffset("_BaseMap", offset);
            }

            for (var i = 0; i < 11; i++)
            {
                if (cards[i] == null) continue;
                var delay = i * 0.045f;
                var enter = Mathf.Clamp01((t - born - delay) / 0.42f);
                var ease = 1f - Mathf.Pow(1f - enter, 3f);
                var home = homes[i];
                if (swapUntil > t && (i == swapA || i == swapB))
                {
                    var u = 1f - Mathf.Clamp01((swapUntil - t) / 0.4f);
                    var from = i == swapA ? swapFromA : swapFromB;
                    cards[i].position = Vector3.Lerp(from, home, u) + Vector3.up * Mathf.Sin(u * Mathf.PI) * 1.4f;
                }
                else
                {
                    var lift = selected == i ? 0.85f : 0f;
                    var start = home + new Vector3(0f, 7.5f, -2f);
                    cards[i].position = Vector3.Lerp(start, home + Vector3.up * lift, ease);
                }
                var face = cam.transform.position - cards[i].position;
                face.y = 0f;
                if (face.sqrMagnitude > 0.01f)
                {
                    var look = Quaternion.LookRotation(face.normalized, Vector3.up);
                    var tilt = selected == i ? 12f : 0f;
                    cards[i].rotation = Quaternion.Slerp(cards[i].rotation, look * Quaternion.Euler(-8f, tilt, 0f), 0.18f);
                }
                if (shines[i] != null)
                {
                    var pulse = selected == i ? 0.35f + Mathf.PingPong(t * 2.2f, 0.35f) : 0f;
                    var renderer = shines[i].GetComponent<Renderer>();
                    if (renderer != null) renderer.sharedMaterial = Stadium.Unlit(new Color(1f, 0.95f, 0.7f, pulse));
                }
            }
        }

        public int HitSlot(Vector2 screen)
        {
            if (cam == null) return -1;
            var ray = cam.ScreenPointToRay(screen);
            if (!Physics.Raycast(ray, out var hit, 120f)) return -1;
            for (var i = 0; i < 11; i++)
                if (cards[i] != null && (hit.transform == cards[i] || hit.transform.IsChildOf(cards[i]))) return i;
            return -1;
        }

        public void Select(int slot) => selected = slot;

        public void PlaySwap(int a, int b)
        {
            if (a < 0 || b < 0 || a > 10 || b > 10 || cards[a] == null || cards[b] == null) return;
            swapA = a;
            swapB = b;
            swapFromA = homes[b];
            swapFromB = homes[a];
            swapUntil = Time.unscaledTime + 0.4f;
        }

        public void Dispose()
        {
            if (world != null) Object.Destroy(world);
            world = null;
            cam = null;
        }

        void ClearCards()
        {
            for (var i = 0; i < 11; i++)
            {
                if (cards[i] != null) Object.Destroy(cards[i].gameObject);
                cards[i] = null;
                shines[i] = null;
            }
            for (var i = 0; i < links.Length; i++)
            {
                if (links[i] != null) Object.Destroy(links[i].gameObject);
                links[i] = null;
            }
            linkCount = 0;
        }

        Transform MakeCard(int slot, string uid, string label, string role, Vector3 home)
        {
            var root = new GameObject("Carta" + slot);
            root.transform.SetParent(world.transform, false);
            root.transform.position = home + new Vector3(0f, 7.5f, -2f);

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Corpo";
            body.transform.SetParent(root.transform, false);
            body.transform.localScale = new Vector3(2.15f, 2.95f, 0.1f);
            body.GetComponent<Renderer>().sharedMaterial = Stadium.Material(new Color(0.08f, 0.09f, 0.12f));

            var shadow = GameObject.CreatePrimitive(PrimitiveType.Quad);
            shadow.name = "Sombra";
            shadow.transform.SetParent(root.transform, false);
            shadow.transform.localPosition = new Vector3(0.18f, -1.52f, 0.25f);
            shadow.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            shadow.transform.localScale = new Vector3(2.3f, 1.4f, 1f);
            Object.Destroy(shadow.GetComponent<Collider>());
            shadow.GetComponent<Renderer>().sharedMaterial = Stadium.Unlit(new Color(0f, 0f, 0f, 0.45f));

            var shine = GameObject.CreatePrimitive(PrimitiveType.Quad);
            shine.name = "Brilho";
            shine.transform.SetParent(root.transform, false);
            shine.transform.localPosition = new Vector3(0f, 0f, -0.08f);
            shine.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            shine.transform.localScale = new Vector3(2.22f, 3.02f, 1f);
            Object.Destroy(shine.GetComponent<Collider>());
            shine.GetComponent<Renderer>().sharedMaterial = Stadium.Unlit(new Color(1f, 0.95f, 0.7f, 0f));
            shines[slot] = shine.transform;

            var canvasGo = new GameObject("Face");
            canvasGo.transform.SetParent(root.transform, false);
            canvasGo.transform.localPosition = new Vector3(0f, 0f, -0.07f);
            canvasGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = cam;
            var rect = canvas.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(160f, 220f);
            rect.localScale = Vector3.one * 0.0135f;

            var card = SaveGame.Card(uid);
            var player = Catalog.ById(card?.playerId);
            var frame = Raw(canvasGo.transform, player == null ? null : CardArt.Frame(player.raridade));
            Stretch(frame.rectTransform);
            if (player == null) frame.color = new Color(0.12f, 0.2f, 0.32f, 0.95f);

            if (player != null)
            {
                if (CardArt.HasBakedStats(player.raridade))
                {
                    var coverGo = new GameObject("CoverStats");
                    coverGo.transform.SetParent(canvasGo.transform, false);
                    var cover = coverGo.AddComponent<UnityEngine.UI.Image>();
                    cover.color = CardArt.CoverColor(player.raridade);
                    cover.raycastTarget = false;
                    var coverRect = cover.rectTransform;
                    coverRect.anchorMin = new Vector2(0.07f, 0.50f);
                    coverRect.anchorMax = new Vector2(0.44f, 0.84f);
                    coverRect.offsetMin = Vector2.zero;
                    coverRect.offsetMax = Vector2.zero;
                }
                var ovr = Squad.CardOvr(card, role, label);
                Text(canvasGo.transform, ovr.ToString(), 28, new Vector2(-42f, 72f), new Vector2(60f, 34f));
                Text(canvasGo.transform, player.posicao, 16, new Vector2(-42f, 46f), new Vector2(60f, 22f));
                Text(canvasGo.transform, CardArt.Surname(player.nome), 16, new Vector2(0f, -78f), new Vector2(140f, 24f));
            }

            var tag = new GameObject("Vaga");
            tag.transform.SetParent(root.transform, false);
            tag.transform.localPosition = new Vector3(0f, 1.85f, 0f);
            tag.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var tagText = tag.AddComponent<TextMesh>();
            tagText.text = label + " +0";
            tagText.fontSize = 42;
            tagText.characterSize = 0.06f;
            tagText.anchor = TextAnchor.MiddleCenter;
            tagText.color = new Color(0.55f, 0.95f, 0.45f);
            return root.transform;
        }

        void BuildLinks(LineupSave lineup, SquadFormation formation)
        {
            if (!Squad.State.chemistryView) return;
            for (var i = 0; i + 1 < formation.links.Length && linkCount < links.Length; i += 2)
            {
                var a = formation.links[i];
                var b = formation.links[i + 1];
                var score = Squad.LinkScore(lineup, a, b);
                var go = new GameObject("Elo");
                go.transform.SetParent(world.transform, false);
                var line = go.AddComponent<LineRenderer>();
                line.positionCount = 2;
                line.startWidth = line.endWidth = score >= 3 ? 0.16f : 0.1f;
                line.sharedMaterial = linkMat;
                var color = score >= 3 ? new Color(0.25f, 0.95f, 0.4f) : score == 2 ? new Color(0.95f, 0.82f, 0.25f) : score == 1 ? new Color(0.9f, 0.5f, 0.2f) : new Color(0.7f, 0.75f, 0.8f, 0.55f);
                line.startColor = line.endColor = color;
                line.SetPosition(0, homes[a] + Vector3.up * 0.05f);
                line.SetPosition(1, homes[b] + Vector3.up * 0.05f);
                line.textureMode = LineTextureMode.Tile;
                links[linkCount] = line;
                linkScore[linkCount] = score;
                linkCount++;
            }
        }

        static Vector3 SlotPosition(SquadFormation formation, int i)
        {
            var x = (formation.xy[i * 2] - 50f) * 0.48f;
            var z = (formation.xy[i * 2 + 1] - 50f) * -0.36f;
            return new Vector3(x, 1.7f, z);
        }

        static Texture2D MakeLinkTexture()
        {
            var tex = new Texture2D(32, 4, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Repeat;
            for (var x = 0; x < 32; x++)
            for (var y = 0; y < 4; y++)
            {
                var glow = x < 8 ? 1f : 0.25f;
                tex.SetPixel(x, y, new Color(glow, glow, glow, 1f));
            }
            tex.Apply();
            return tex;
        }

        static RawImage Raw(Transform parent, Texture texture)
        {
            var go = new GameObject("Arte");
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<RawImage>();
            image.texture = texture != null ? texture : Texture2D.whiteTexture;
            image.raycastTarget = false;
            return image;
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        static void Text(Transform parent, string value, int size, Vector2 pos, Vector2 dim)
        {
            var go = new GameObject("Texto");
            go.transform.SetParent(parent, false);
            var label = go.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.text = value;
            label.fontSize = size;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.raycastTarget = false;
            var rect = label.rectTransform;
            rect.anchoredPosition = pos;
            rect.sizeDelta = dim;
        }
    }
}
