using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FutPro;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

#if UNITY_EDITOR
namespace FutPro.Editor
{
    public sealed class TemporaryAnimationValidationHarness : MonoBehaviour
    {
        const int FieldCount = 20;
        readonly GameObject[] Actors = new GameObject[22];
        readonly Animator[] Animators = new Animator[22];
        readonly MatchPlayer[] Players = new MatchPlayer[22];
        readonly string[] Labels = new string[22];
        readonly string[] RequestedStates = new string[22];
        readonly string[] ExpectedStates = new string[22];
        readonly Text[] ActorLabels = new Text[22];
        int stage;
        Text statusLabel;

        void Start()
        {
            SpawnAndStart();
            StartCoroutine(RunValidation());
        }

        System.Collections.IEnumerator RunValidation()
        {
            yield return new WaitForSeconds(1.2f);
            Snapshot("initial");
            for (var wave = 1; wave <= 3; wave++)
            {
                // Leave enough time for the longest one-shot clip to finish before
                // requesting the next wave; this tests action completion instead of
                // intentionally interrupting Receive at its tail.
                yield return new WaitForSeconds(5.5f);
                stage = wave;
                SetActionWave(wave);
                ApplyAll();
                yield return new WaitForSeconds(0.8f);
                Snapshot("wave-" + wave);
            }
        }

        void SpawnAndStart()
        {
            // Hide the game's auto-boot UI so the validation actors fill the Game view.
            var app = Object.FindAnyObjectByType<FutProApp>();
            if (app != null) Object.Destroy(app.gameObject);
            var appUi = GameObject.Find("UI");
            if (appUi != null) Object.Destroy(appUi);
            var eventSystem = GameObject.Find("EventSystem");
            if (eventSystem != null) Object.Destroy(eventSystem);

            var cameraObject = Camera.main;
            if (cameraObject != null)
            {
                cameraObject.transform.position = new Vector3(0f, 10f, 24f);
                cameraObject.transform.LookAt(new Vector3(0f, 0.8f, 0f));
                cameraObject.fieldOfView = 45f;
            }
            foreach (var light in Object.FindObjectsByType<Light>())
                if (light.type == LightType.Directional) light.intensity = 1.5f;

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "TemporaryValidation22Floor";
            floor.transform.localScale = new Vector3(18f, 1f, 7f);
            floor.GetComponent<Renderer>().material.color = new Color(0.12f, 0.38f, 0.18f);

            var playerPrefab = Resources.Load<GameObject>("Player");
            var keeperPrefab = Resources.Load<GameObject>("Goalkeeper");
            if (playerPrefab == null || keeperPrefab == null)
            {
                Debug.LogError("[AnimationValidation22] Missing Resources/Player or Resources/Goalkeeper prefab.");
                enabled = false;
                return;
            }

            for (var i = 0; i < FieldCount; i++)
            {
                var row = i / 10;
                var col = i % 10;
                var position = new Vector3(-13.5f + col * 3f, 0f, row == 0 ? -3f : 3f);
                Actors[i] = Object.Instantiate(playerPrefab, position, Quaternion.identity);
                Actors[i].name = $"Validation22_Field_{i + 1:00}";
                Animators[i] = Actors[i].GetComponentInChildren<Animator>();
                ConfigureFieldPlayer(i);
            }

            for (var i = 0; i < 2; i++)
            {
                var index = FieldCount + i;
                Actors[index] = Object.Instantiate(keeperPrefab, new Vector3(i == 0 ? -16.5f : 16.5f, 0f, 0f), Quaternion.identity);
                Actors[index].name = $"Validation22_Goalkeeper_{i + 1:00}";
                Animators[index] = Actors[index].GetComponentInChildren<Animator>();
                ConfigureKeeper(index, i == 0, 0);
            }

            CreateOverlay();
            ApplyAll();
        }

        void ConfigureFieldPlayer(int index)
        {
            string action = null;
            var speed = 0f;
            var vx = 0f;
            var vz = 0f;
            var possession = false;
            string requested;
            var expected = "Idle";
            switch (index)
            {
                case 0: requested = "Idle"; break;
                case 1: requested = "Walk (clip missing)"; speed = 0.9f; vz = speed; expected = "Idle"; break;
                case 2: requested = "Jog"; speed = 2.4f; vz = speed; expected = "Run"; break;
                case 3: requested = "Run"; speed = 4.4f; vz = speed; expected = "Run"; break;
                case 4: requested = "Sprint (dedicated clip missing)"; speed = 5.8f; vz = speed; expected = "Run"; break;
                case 5: requested = "Dribble"; action = "drible"; speed = 2.4f; vz = speed; possession = true; expected = "Dribble"; break;
                case 6: requested = "Pass"; action = "passe"; expected = "Pass"; break;
                case 7: requested = "Shoot"; action = "chute"; expected = "Kick"; break;
                case 8: requested = "Receive"; action = "controle"; expected = "Receive"; break;
                case 9: requested = "Tackle"; action = "carrinho"; expected = "Tackle"; break;
                case 10: requested = "Header"; action = "cabeceio"; expected = "Header"; break;
                case 11: requested = "Strafe Right (clip missing)"; speed = 2f; vx = speed; expected = "Idle"; break;
                case 12: requested = "Backward (clip missing)"; speed = 2f; vz = -speed; expected = "Idle"; break;
                case 13: requested = "Diagonal change (clip missing)"; speed = 2.8f; vx = 2f; vz = 2f; expected = "Idle"; break;
                case 14: requested = "Stop"; expected = "Idle"; break;
                case 15: requested = "Jog"; speed = 1.8f; vz = speed; expected = "Run"; break;
                case 16: requested = "Run"; speed = 3.8f; vz = speed; expected = "Run"; break;
                case 17: requested = "Pass"; action = "passe_longo"; expected = "Pass"; break;
                case 18: requested = "Shoot"; action = "chute_colocado"; expected = "Kick"; break;
                default: requested = "Receive"; action = "controle"; expected = "Receive"; break;
            }

            Labels[index] = $"F{index + 1:00}";
            RequestedStates[index] = requested;
            ExpectedStates[index] = expected;
            Players[index] = MakePlayer(index, speed, vx, vz, action);
            Players[index].dir = 0f;
            Players[index].team = index < 10 ? 0 : 1;
            Actors[index].GetComponent<FutProActor>()?.Apply(Players[index], possession);
        }

        void ConfigureKeeper(int index, bool idle, int keeperAction)
        {
            Labels[index] = index == 20 ? "GK01" : "GK02";
            Players[index] = MakePlayer(index, 0f, 0f, 0f, null);
            if (idle) { RequestedStates[index] = "Goalkeeper Idle"; ExpectedStates[index] = "Idle"; }
            else SetKeeperAction(index, keeperAction);
        }

        void SetKeeperAction(int index, int actionIndex)
        {
            var actions = new[] { "defesa", "mergulho", "bloqueio", "reposicao" };
            var states = new[] { "Catch", "Dive", "Block", "Throw" };
            Players[index].action = actions[actionIndex % actions.Length];
            Players[index].actionTime = 2f;
            RequestedStates[index] = "Goalkeeper " + states[actionIndex % states.Length];
            ExpectedStates[index] = states[actionIndex % states.Length];
        }

        void SetActionWave(int wave)
        {
            var swapPairs = wave % 2 == 1;
            var firstAction = swapPairs ? "controle" : "passe";
            var firstState = swapPairs ? "Receive" : "Pass";
            var secondAction = swapPairs ? "carrinho" : "chute";
            var secondState = swapPairs ? "Tackle" : "Kick";
            for (var i = 11; i < 13; i++) { Players[i].action = firstAction; RequestedStates[i] = firstState; ExpectedStates[i] = firstState; }
            for (var i = 15; i < 17; i++) { Players[i].action = swapPairs ? "passe" : "controle"; RequestedStates[i] = swapPairs ? "Pass" : "Receive"; ExpectedStates[i] = RequestedStates[i]; }
            for (var i = 13; i < 15; i++) { Players[i].action = secondAction; RequestedStates[i] = swapPairs ? "Tackle" : "Shoot"; ExpectedStates[i] = secondState; }
            for (var i = 17; i < 19; i++) { Players[i].action = swapPairs ? "chute" : "carrinho"; RequestedStates[i] = swapPairs ? "Shoot" : "Tackle"; ExpectedStates[i] = swapPairs ? "Kick" : "Tackle"; }
            Players[21].action = new[] { "defesa", "mergulho", "bloqueio", "reposicao" }[wave % 4];
            RequestedStates[21] = "Goalkeeper " + new[] { "Catch", "Dive", "Block", "Throw" }[wave % 4];
            ExpectedStates[21] = new[] { "Catch", "Dive", "Block", "Throw" }[wave % 4];
            UpdateLabels();
        }

        MatchPlayer MakePlayer(int index, float speed, float vx, float vz, string action)
        {
            return new MatchPlayer
            {
                team = 0,
                index = index,
                dir = 0f,
                speed = speed,
                vx = vx,
                vz = vz,
                action = action,
                actionTime = action == null ? 0f : 2f
            };
        }

        void ApplyAll()
        {
            for (var i = 0; i < Actors.Length; i++)
            {
                if (Actors[i] == null) continue;
                var hasPossession = i == 5 || i == 9 || i == 10;
                Actors[i].GetComponent<FutProActor>()?.Apply(Players[i], hasPossession);
            }
        }

        void Snapshot(string wave)
        {
            var unique = new HashSet<Animator>();
            var passed = 0;
            Debug.Log($"[AnimationValidation22] SNAPSHOT {wave}; records=22");
            for (var i = 0; i < Actors.Length; i++)
            {
                var animator = Animators[i];
                if (animator == null)
                {
                    Debug.LogError($"[AnimationValidation22] {Labels[i]} missing Animator");
                    continue;
                }
                unique.Add(animator);
                var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                var clips = animator.GetCurrentAnimatorClipInfo(0);
                var clipName = clips.Length > 0 && clips[0].clip != null ? clips[0].clip.name : "<none>";
                var clipPath = clips.Length > 0 && clips[0].clip != null ? AssetDatabase.GetAssetPath(clips[0].clip) : "<none>";
                var activeState = stateInfo.IsName(ExpectedStates[i]) ? ExpectedStates[i] : "<transition/other>";
                if (activeState != "<transition/other>") passed++;
                var bridge = Actors[i].GetComponent<PlayerAnimationBridge>();
                var logical = bridge != null ? bridge.RequestedState.ToString() : "NO_BRIDGE";
                var gap = bridge != null && bridge.MissingDedicatedClipFor != PlayerAnimationState.None ? " missing=" + bridge.MissingDedicatedClipFor : "";
                var source = bridge != null ? bridge.ActionOrigin.ToString() : "none";
                var record = $"{Labels[i]} animator={RuntimeHelpers.GetHashCode(animator)} requested={RequestedStates[i]} logical={logical} active={activeState}{gap} source={source} clip={clipName} asset={clipPath} speed={animator.speed:F2} progress={stateInfo.normalizedTime:F2} simulatedSpeed={Players[i].speed:F2}m/s root={Actors[i].transform.position}";
                if (activeState == "<transition/other>") Debug.LogWarning("[AnimationValidation22] " + record);
                else Debug.Log("[AnimationValidation22] " + record);
            }
            statusLabel.text = $"{wave}: {passed}/22 states; {unique.Count}/22 independent Animator instances";
            if (unique.Count != 22) Debug.LogError("[AnimationValidation22] Animator independence failure: " + unique.Count + "/22");
            Debug.Log("[AnimationValidation22] SUMMARY " + statusLabel.text);
        }

        void CreateOverlay()
        {
            var canvasObject = new GameObject("Validation22Overlay", typeof(Canvas), typeof(CanvasScaler));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            statusLabel = AddLabel(canvas.transform, "Waiting for initial snapshot...", 18, 16f, 16f, 1200f);
            for (var i = 0; i < Labels.Length; i++)
            {
                var row = i < 20 ? i / 10 : 2;
                var col = i < 20 ? i % 10 : i - 20;
                var x = 16f + col * (i < 20 ? 124f : 166f);
                var y = 58f + row * 24f;
                ActorLabels[i] = AddLabel(canvas.transform, Labels[i] + " · " + RequestedStates[i] + (RequestedStates[i] == ExpectedStates[i] ? "" : " → " + ExpectedStates[i]), 14, x, y, 170f);
            }
        }

        void UpdateLabels()
        {
            for (var i = 0; i < ActorLabels.Length; i++)
                if (ActorLabels[i] != null) ActorLabels[i].text = Labels[i] + " · " + RequestedStates[i] + (RequestedStates[i] == ExpectedStates[i] ? "" : " → " + ExpectedStates[i]);
        }

        Text AddLabel(Transform parent, string value, int size, float x, float y, float width)
        {
            var go = new GameObject("ValidationLabel", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, 22f);
            var text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.color = Color.white;
            text.text = value;
            text.raycastTarget = false;
            return text;
        }
    }
}
#endif
