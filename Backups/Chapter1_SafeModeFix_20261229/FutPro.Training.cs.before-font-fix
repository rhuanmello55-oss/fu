using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FutPro
{
    /// <summary>Single-player 3D control prototype. It intentionally does not alter MatchSim's 11v11 flow.</summary>
    public sealed class TrainingMatch
    {
        readonly RectTransform uiRoot;
        readonly float uiScale;
        readonly PlayerDto playerInfo;
        readonly Action onExit;
        readonly List<GameObject> worldObjects = new List<GameObject>();
        readonly Dictionary<int, Material> materialCache = new Dictionary<int, Material>();
        GameObject world;
        Transform player;
        FutProActor actor;
        Rigidbody ballBody;
        Camera camera;
        Transform marker;
        Vector2 moveInput;
        bool sprint;
        bool hasBall = true;
        bool paused;
        float elapsed;
        float stamina = 1f;
        float currentSpeed;
        string action;
        float actionUntil;
        Text clockLabel;
        Text statusLabel;
        RectTransform staminaFill;
        RectTransform radarPlayer;
        RectTransform radarBall;
        RectTransform namePanel;
        GameObject pauseLayer;

        const float HalfLength = 52f;
        const float HalfWidth = 35f;

        public TrainingMatch(RectTransform uiRoot, float uiScale, PlayerDto playerInfo, Action onExit)
        {
            this.uiRoot = uiRoot;
            this.uiScale = uiScale;
            this.playerInfo = playerInfo;
            this.onExit = onExit;
        }

        public void Start()
        {
            BuildStadium();
            BuildPlayerAndBall();
            BuildHud();
        }

        public void Tick(float deltaTime)
        {
            if (paused || player == null || ballBody == null) return;
            float dt = Mathf.Clamp(deltaTime, 0f, 0.05f);
            elapsed += dt;

            Vector3 direction = new Vector3(moveInput.y, 0f, moveInput.x);
            float inputStrength = Mathf.Clamp01(direction.magnitude);
            if (inputStrength > 0.03f)
            {
                direction.Normalize();
                float pace = playerInfo == null ? 5.4f : Mathf.Lerp(4.2f, 7f, Mathf.InverseLerp(45f, 95f, playerInfo.ritmo));
                float desiredSpeed = pace * (sprint && stamina > 0f ? 1.38f : 1f) * inputStrength;
                currentSpeed = Mathf.MoveTowards(currentSpeed, desiredSpeed, 18f * dt);
                Vector3 next = player.position + direction * currentSpeed * dt;
                next.x = Mathf.Clamp(next.x, -HalfLength + 2f, HalfLength - 3f);
                next.z = Mathf.Clamp(next.z, -HalfWidth + 2f, HalfWidth - 2f);
                player.position = next;
                player.rotation = Quaternion.Slerp(player.rotation, Quaternion.LookRotation(direction, Vector3.up), 1f - Mathf.Exp(-14f * dt));
                if (hasBall && actionUntil <= elapsed) action = sprint ? "drible" : null;
            }
            else
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, 20f * dt);
                if (actionUntil <= elapsed && action == "drible") action = null;
            }

            if (sprint && inputStrength > 0.03f) stamina = Mathf.Max(0f, stamina - dt * 0.075f);
            else stamina = Mathf.Min(1f, stamina + dt * 0.035f);

            if (actionUntil <= elapsed && action != "drible") action = null;
            UpdateBall(dt);
            UpdateActor();
            UpdateCamera(dt);
            UpdateHud();
        }

        void BuildStadium()
        {
            world = new GameObject("TrainingMatchWorld");
            var sun = new GameObject("TrainingSun").AddComponent<Light>();
            sun.transform.SetParent(world.transform, false);
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
            sun.shadows = QualitySettings.shadows == ShadowQuality.Disable ? LightShadows.None : LightShadows.Soft;

            Box("Ground", new Vector3(0f, -0.42f, 0f), new Vector3(132f, 0.8f, 94f), new Color(0.06f, 0.10f, 0.16f), false);
            Box("PitchBase", new Vector3(0f, -0.12f, 0f), new Vector3(106f, 0.3f, 70f), new Color(0.10f, 0.35f, 0.17f), true);
            for (int i = 0; i < 18; i++)
            {
                float x = -50f + i * (100f / 18f);
                Color grass = i % 2 == 0 ? new Color(0.16f, 0.52f, 0.24f) : new Color(0.07f, 0.30f, 0.13f);
                Box("GrassStripe", new Vector3(x + 2.78f, 0.045f, 0f), new Vector3(5.56f, 0.05f, 68f), grass, false);
            }
            Markings();
            BuildGoal(1f);
            BuildGoal(-1f);
            BuildStands();
            BuildAds();

            var camObject = new GameObject("TrainingSideCamera");
            camObject.transform.SetParent(world.transform, false);
            camObject.tag = "MainCamera";
            camera = camObject.AddComponent<Camera>();
            camera.fieldOfView = 46f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 260f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.45f, 0.67f, 0.82f);
            camera.transform.position = new Vector3(-18f, 8.5f, 14f);
            camera.transform.LookAt(new Vector3(-8f, 1f, 0f));
            RenderSettings.ambientLight = new Color(0.46f, 0.49f, 0.54f);
        }

        void Markings()
        {
            Color white = new Color(0.88f, 0.94f, 0.89f);
            Box("Halfway", new Vector3(0f, 0.105f, 0f), new Vector3(0.16f, 0.035f, 68f), white, false);
            Box("TouchNorth", new Vector3(0f, 0.105f, 34f), new Vector3(100f, 0.035f, 0.16f), white, false);
            Box("TouchSouth", new Vector3(0f, 0.105f, -34f), new Vector3(100f, 0.035f, 0.16f), white, false);
            Box("GoalLineEast", new Vector3(50f, 0.105f, 0f), new Vector3(0.16f, 0.035f, 68f), white, false);
            Box("GoalLineWest", new Vector3(-50f, 0.105f, 0f), new Vector3(0.16f, 0.035f, 68f), white, false);
            Circle("CenterCircle", new Vector3(0f, 0.14f, 0f), 9.15f, white);
            Circle("CenterSpot", new Vector3(0f, 0.16f, 0f), 0.28f, white);
            Box("CenterSpotFill", new Vector3(0f, 0.155f, 0f), new Vector3(0.38f, 0.04f, 0.38f), white, false);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                float x = sign * 41.5f;
                Box("PenaltyTop", new Vector3(x, 0.105f, 20.2f), new Vector3(17f, 0.035f, 0.16f), white, false);
                Box("PenaltyBottom", new Vector3(x, 0.105f, -20.2f), new Vector3(17f, 0.035f, 0.16f), white, false);
                Box("PenaltySide", new Vector3(sign * 33f, 0.105f, 0f), new Vector3(0.16f, 0.035f, 40.4f), white, false);
                Box("SixTop", new Vector3(sign * 47f, 0.105f, 9.2f), new Vector3(6f, 0.035f, 0.16f), white, false);
                Box("SixBottom", new Vector3(sign * 47f, 0.105f, -9.2f), new Vector3(6f, 0.035f, 0.16f), white, false);
                Box("SixSide", new Vector3(sign * 44f, 0.105f, 0f), new Vector3(0.16f, 0.035f, 18.4f), white, false);
            }
        }

        void BuildGoal(float sign)
        {
            float x = sign * 50.5f;
            Color metal = new Color(0.87f, 0.92f, 0.94f);
            Box("GoalPost", new Vector3(x, 1.22f, -3.66f), new Vector3(0.18f, 2.44f, 0.18f), metal, true);
            Box("GoalPost", new Vector3(x, 1.22f, 3.66f), new Vector3(0.18f, 2.44f, 0.18f), metal, true);
            Box("GoalCrossbar", new Vector3(x, 2.44f, 0f), new Vector3(0.18f, 0.18f, 7.5f), metal, true);
            float backX = sign * 54.4f;
            Color net = new Color(0.64f, 0.76f, 0.80f);
            for (int i = 0; i <= 6; i++)
            {
                float z = -3.65f + i * 1.22f;
                Box("GoalNetVertical", new Vector3(Mathf.Lerp(x, backX, 0.5f), 1.22f, z), new Vector3(3.9f, 0.035f, 0.035f), net, false);
            }
            for (int i = 0; i <= 4; i++)
            {
                float y = 0.12f + i * 0.58f;
                Box("GoalNetHorizontal", new Vector3(Mathf.Lerp(x, backX, 0.5f), y, 0f), new Vector3(3.9f, 0.035f, 7.3f), net, false);
            }
            Box("GoalNetBackTop", new Vector3(backX, 2.35f, 0f), new Vector3(0.04f, 0.04f, 7.3f), net, false);
            Box("GoalNetBackFloor", new Vector3(backX, 0.12f, 0f), new Vector3(0.04f, 0.04f, 7.3f), net, false);
        }

        void BuildStands()
        {
            var group = new GameObject("CombinedStands");
            group.transform.SetParent(world.transform, false);
            var temp = new List<GameObject>();
            Color[] palette = { new Color(0.10f, 0.17f, 0.27f), new Color(0.14f, 0.23f, 0.35f), new Color(0.19f, 0.29f, 0.40f) };
            for (int side = -1; side <= 1; side += 2)
            for (int row = 0; row < 5; row++)
            for (int segment = 0; segment < 12; segment++)
            {
                var seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                seat.name = "StandSection";
                seat.transform.SetParent(group.transform, false);
                seat.transform.localPosition = new Vector3(-46f + segment * 8.35f, 2.1f + row * 1.25f, side * (38.7f + row * 1.6f));
                seat.transform.localScale = new Vector3(8.05f, 1.05f, 2.5f);
                var collider = seat.GetComponent<Collider>();
                if (collider != null) UnityEngine.Object.Destroy(collider);
                Paint(seat, palette[(row + segment) % palette.Length]);
                temp.Add(seat);
            }
            var meshFilter = group.AddComponent<MeshFilter>();
            var meshRenderer = group.AddComponent<MeshRenderer>();
            var combine = new CombineInstance[temp.Count];
            for (int i = 0; i < temp.Count; i++)
            {
                combine[i] = new CombineInstance { mesh = temp[i].GetComponent<MeshFilter>().sharedMesh, transform = temp[i].transform.localToWorldMatrix };
            }
            var mesh = new Mesh { name = "LowPolyStands" };
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.CombineMeshes(combine, true, true);
            meshFilter.sharedMesh = mesh;
            meshRenderer.sharedMaterial = Material(new Color(0.15f, 0.23f, 0.33f));
            foreach (var item in temp) UnityEngine.Object.Destroy(item);
        }

        void BuildAds()
        {
            for (int side = -1; side <= 1; side += 2)
            for (int i = 0; i < 5; i++)
            {
                float x = -40f + i * 20f;
                var board = Box("FutProAdBoard", new Vector3(x, 0.8f, side * 36.2f), new Vector3(17f, 1.5f, 0.35f), new Color(0.02f, 0.13f, 0.22f), false);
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
                _ = board;
            }
        }

        void BuildPlayerAndBall()
        {
            var prefab = Resources.Load<GameObject>("Player");
            if (prefab != null) player = UnityEngine.Object.Instantiate(prefab, new Vector3(-10f, 0f, 0f), Quaternion.Euler(0f, 90f, 0f), world.transform).transform;
            else
            {
                var fallback = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                fallback.name = "TrainingPlayerFallback";
                fallback.transform.SetParent(world.transform, false);
                fallback.transform.position = new Vector3(-10f, 0f, 0f);
                fallback.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                player = fallback.transform;
            }
            player.name = "ControlledPlayer";
            var bounds = new Bounds(player.position, Vector3.zero);
            foreach (var renderer in player.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
            if (bounds.size.y > 0.2f && bounds.size.y < 1.45f) player.localScale *= 1.75f / bounds.size.y;
            else if (bounds.size.y > 2.4f) player.localScale *= 1.8f / bounds.size.y;
            else player.localScale *= 1.2f;
            actor = player.GetComponent<FutProActor>() ?? player.gameObject.AddComponent<FutProActor>();
            actor.goalkeeper = false;

            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "TrainingBall";
            ball.transform.SetParent(world.transform, false);
            ball.transform.localScale = Vector3.one * 0.52f;
            Paint(ball, Color.white);
            ballBody = ball.AddComponent<Rigidbody>();
            ballBody.mass = 0.43f;
            ballBody.linearDamping = 0.12f;
            ballBody.angularDamping = 0.06f;
            ballBody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            ballBody.interpolation = RigidbodyInterpolation.Interpolate;
            ballBody.isKinematic = true;
            ballBody.position = player.position + player.forward * 1.05f + Vector3.up * 0.22f;

            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "ControlledPlayerMarker";
            ring.transform.SetParent(world.transform, false);
            ring.transform.localScale = new Vector3(1.45f, 0.025f, 1.45f);
            marker = ring.transform;
            Paint(ring, new Color(0.20f, 0.90f, 0.96f));
        }

        void BuildHud()
        {
            AddPanel("MatchTopBar", new Color(0.015f, 0.045f, 0.085f, 0.84f), new Vector2(0f, 323f), new Vector2(490f, 48f));
            clockLabel = AddLabel("0 - 0   00:00", 24, new Vector2(0f, 323f), new Vector2(430f, 42f), FontStyle.Bold, Color.white);
            statusLabel = AddLabel("COM A BOLA", 15, new Vector2(0f, 286f), new Vector2(330f, 28f), FontStyle.Bold, new Color(0.35f, 0.91f, 0.98f));
            AddControlButton("Pause", "", new Vector2(585f, 323f), new Vector2(60f, 54f), null, true);
            AddLabel("Ⅱ", 28, new Vector2(585f, 323f), new Vector2(50f, 50f), FontStyle.Bold, Color.white);

            var radar = AddPanel("Radar", new Color(0.015f, 0.05f, 0.08f, 0.82f), new Vector2(520f, 233f), new Vector2(170f, 112f));
            AddPanel("RadarPitch", new Color(0.10f, 0.34f, 0.20f, 0.96f), Vector2.zero, new Vector2(128f, 78f), radar);
            AddImage("RadarPlayer", new Vector2(-40f, 0f), new Vector2(11f, 11f), null, radar).color = new Color(0.15f, 0.92f, 1f);
            AddImage("RadarBall", new Vector2(40f, 0f), new Vector2(8f, 8f), null, radar).color = new Color(1f, 0.82f, 0.22f);
            radarPlayer = radar.Find("RadarPlayer") as RectTransform;
            radarBall = radar.Find("RadarBall") as RectTransform;

            namePanel = AddPanel("PlayerNamePanel", new Color(0.015f, 0.05f, 0.09f, 0.82f), new Vector2(0f, 80f), new Vector2(280f, 46f));
            string name = string.IsNullOrWhiteSpace(playerInfo?.nome) ? "JOGADOR" : playerInfo.nome.ToUpperInvariant();
            AddLabel(name, 16, new Vector2(-42f, 8f), new Vector2(180f, 28f), FontStyle.Bold, Color.white, namePanel);
            var bar = AddPanel("StaminaBar", new Color(0.05f, 0.10f, 0.13f), new Vector2(0f, -12f), new Vector2(150f, 12f), namePanel);
            staminaFill = AddPanel("StaminaFill", new Color(0.17f, 0.91f, 0.61f), Vector2.zero, new Vector2(146f, 8f), bar);
            staminaFill.anchorMin = staminaFill.anchorMax = new Vector2(0f, 0.5f);
            staminaFill.pivot = new Vector2(0f, 0.5f);
            staminaFill.anchoredPosition = Vector2.zero;

            var joystickBase = AddImage("JoystickBase", new Vector2(-500f, -220f), new Vector2(192f, 192f) * uiScale, Resources.Load<Sprite>("Controls/joystick_base"), uiRoot);
            joystickBase.raycastTarget = true;
            var knob = AddImage("JoystickKnob", Vector2.zero, new Vector2(74f, 74f) * uiScale, Resources.Load<Sprite>("Controls/joystick_pino"), joystickBase.rectTransform);
            knob.raycastTarget = false;
            var joystick = joystickBase.gameObject.AddComponent<TrainingJoystick>();
            joystick.knob = knob.rectTransform;
            joystick.onMove = value => moveInput = value;

            AddControlButton("PassButton", "Controls/botao_passe", new Vector2(380f, -245f), new Vector2(132f, 132f), TipoBotao.Passe);
            AddControlButton("ShootButton", "Controls/botao_chute", new Vector2(535f, -245f), new Vector2(132f, 132f), TipoBotao.Chute);
            AddControlButton("ThroughButton", "Controls/botao_enfiado", new Vector2(535f, -95f), new Vector2(132f, 132f), TipoBotao.Enfiado);
            AddControlButton("DribbleButton", "Controls/botao_drible", new Vector2(380f, -95f), new Vector2(132f, 132f), TipoBotao.Drible);
        }

        void AddControlButton(string name, string spritePath, Vector2 position, Vector2 size, TipoBotao? type, bool pause = false)
        {
            Image image = AddImage(name, position, size * uiScale, string.IsNullOrEmpty(spritePath) ? null : Resources.Load<Sprite>(spritePath), uiRoot);
            image.raycastTarget = true;
            if (pause)
            {
                var button = image.gameObject.AddComponent<Button>();
                button.onClick.AddListener(TogglePause);
                if (image.sprite == null) image.color = new Color(0.04f, 0.15f, 0.23f, 0.95f);
                return;
            }
            if (type.HasValue)
            {
                var actionButton = image.gameObject.AddComponent<BotaoAcao>();
                actionButton.tipo = type.Value;
                actionButton.AoComando += OnAction;
                if (type.Value == TipoBotao.Drible) actionButton.AoCorrer += value => sprint = value;
                if (image.sprite == null) AddLabel(type.Value.ToString().ToUpperInvariant(), 16, position, size, FontStyle.Bold, Color.white);
            }
        }

        void OnAction(Comando command)
        {
            switch (command)
            {
                case Comando.ChuteNormal: Shoot(16f, 0.8f, "chute"); break;
                case Comando.ChuteColocado: Shoot(14f, 1.4f, "chute"); break;
                case Comando.SuperChute: Shoot(25f, 1.8f, "chute"); break;
                case Comando.ChuteFolhaSeca: Shoot(21f, 2.8f, "chute"); break;
                case Comando.Cavadinha: Shoot(13f, 5.6f, "chute"); break;
                case Comando.PasseCurto: Shoot(11f, 0.25f, "passe"); break;
                case Comando.PasseRasteiroForte: Shoot(18f, 0.18f, "passe"); break;
                case Comando.PassePorCima: Shoot(13f, 3.2f, "passe"); break;
                case Comando.PasseFatiado: Shoot(15f, 2.0f, "passe"); break;
                case Comando.Enfiado: Shoot(17f, 0.35f, "passe"); break;
                case Comando.EnfiadoRasteiroLongo: Shoot(21f, 0.2f, "passe"); break;
                case Comando.EnfiadoPorCima: Shoot(16f, 3.5f, "passe"); break;
                case Comando.EnfiadoMeiaAlturaEsquerda: Shoot(15f, 1.9f, "passe"); break;
                case Comando.EnfiadoMeiaAlturaDireita: Shoot(15f, 1.9f, "passe"); break;
                case Comando.DribleEsquerda: SkillMove(-1); break;
                case Comando.DribleDireita: SkillMove(1); break;
                case Comando.DribleCima: SkillMove(0); break;
                case Comando.DribleBaixo: SkillMove(0); break;
                case Comando.DribleDuploToque: SkillMove(0); break;
            }
        }

        void Shoot(float power, float lift, string nextAction)
        {
            if (!hasBall)
            {
                if (statusLabel != null) statusLabel.text = "TOQUE A BOLA PARA CONTROLAR";
                return;
            }
            hasBall = false;
            ballBody.isKinematic = false;
            ballBody.position = player.position + player.forward * 0.82f + Vector3.up * 0.28f;
            ballBody.linearVelocity = player.forward * power + Vector3.up * lift;
            ballBody.angularVelocity = Vector3.Cross(Vector3.up, player.forward) * power * 0.9f;
            action = nextAction;
            actionUntil = elapsed + 0.58f;
            if (statusLabel != null) statusLabel.text = nextAction == "chute" ? "FINALIZAÇÃO" : "PASSE";
        }

        void SkillMove(int side)
        {
            if (!hasBall) return;
            if (side != 0) player.Rotate(Vector3.up, side * 48f, Space.World);
            action = "drible";
            actionUntil = elapsed + 0.38f;
            if (statusLabel != null) statusLabel.text = "DRIBLE";
        }

        void UpdateBall(float dt)
        {
            if (hasBall)
            {
                ballBody.isKinematic = true;
                Vector3 target = player.position + player.forward * 0.95f + Vector3.up * 0.22f;
                ballBody.position = Vector3.Lerp(ballBody.position, target, 1f - Mathf.Exp(-18f * dt));
            }
            else
            {
                Vector3 ballPosition = ballBody.position;
                if (Mathf.Abs(ballPosition.x) > HalfLength + 4f || Mathf.Abs(ballPosition.z) > HalfWidth + 4f || ballPosition.y < -2f)
                {
                    hasBall = true;
                    ballBody.isKinematic = true;
                    ballBody.linearVelocity = Vector3.zero;
                    ballBody.angularVelocity = Vector3.zero;
                    ballBody.position = player.position + player.forward * 0.95f + Vector3.up * 0.22f;
                    if (statusLabel != null) statusLabel.text = "BOLA DE VOLTA";
                }
                else if (ballPosition.y < 0.46f && Vector3.Distance(ballPosition, player.position + Vector3.up * 0.25f) < 1.12f && ballBody.linearVelocity.magnitude < 19f)
                {
                    hasBall = true;
                    action = "controle";
                    actionUntil = elapsed + 0.36f;
                    if (statusLabel != null) statusLabel.text = "DOMÍNIO";
                }
            }
        }

        void UpdateActor()
        {
            if (actor == null) return;
            actor.Apply(new MatchPlayer
            {
                info = playerInfo,
                team = 0,
                index = 9,
                x = player.position.x,
                z = player.position.z,
                speed = currentSpeed,
                dir = player.eulerAngles.y * Mathf.Deg2Rad,
                action = action
            });
        }

        void UpdateCamera(float dt)
        {
            Vector3 ballPosition = ballBody.position;
            Vector3 focus = Vector3.Lerp(player.position + Vector3.up * 0.7f, ballPosition, 0.58f);
            focus.x = Mathf.Clamp(focus.x + 2.5f, -42f, 42f);
            Vector3 desired = focus + new Vector3(-8.5f, 7.4f, 12.8f);
            camera.transform.position = Vector3.Lerp(camera.transform.position, desired, 1f - Mathf.Exp(-2.7f * dt));
            camera.transform.LookAt(focus + new Vector3(3f, 0f, -2f));
            marker.position = new Vector3(player.position.x, 0.17f, player.position.z);
            marker.rotation = Quaternion.identity;
        }

        void UpdateHud()
        {
            if (clockLabel != null) clockLabel.text = "0 - 0   " + TimeSpan.FromSeconds(elapsed).ToString(@"mm\:ss");
            if (staminaFill != null) staminaFill.sizeDelta = new Vector2(146f * uiScale * stamina, 8f * uiScale);
            FollowPlayerLabel();
            if (radarPlayer != null) radarPlayer.anchoredPosition = new Vector2(Mathf.Clamp(player.position.x / 52f, -1f, 1f) * 59f, Mathf.Clamp(player.position.z / 35f, -1f, 1f) * 34f);
            if (radarBall != null) radarBall.anchoredPosition = new Vector2(Mathf.Clamp(ballBody.position.x / 52f, -1f, 1f) * 59f, Mathf.Clamp(ballBody.position.z / 35f, -1f, 1f) * 34f);
            if (statusLabel != null && elapsed > actionUntil && action != "drible") statusLabel.text = hasBall ? "COM A BOLA" : "BOLA EM JOGO";
        }

        void FollowPlayerLabel()
        {
            if (namePanel == null || camera == null || player == null) return;
            Vector3 viewport = camera.WorldToViewportPoint(player.position + Vector3.up * 2.2f);
            if (viewport.z < 0f)
            {
                namePanel.gameObject.SetActive(false);
                return;
            }
            namePanel.gameObject.SetActive(true);
            var canvas = uiRoot.rect;
            namePanel.anchoredPosition = new Vector2((viewport.x - 0.5f) * canvas.width, (viewport.y - 0.5f) * canvas.height + 36f * uiScale);
        }

        void TogglePause()
        {
            paused = !paused;
            moveInput = Vector2.zero;
            sprint = false;
            if (pauseLayer != null) UnityEngine.Object.Destroy(pauseLayer);
            pauseLayer = null;
            if (!paused) return;
            pauseLayer = new GameObject("PauseOverlay");
            pauseLayer.transform.SetParent(uiRoot, false);
            var background = pauseLayer.AddComponent<Image>();
            background.color = new Color(0.01f, 0.03f, 0.07f, 0.78f);
            Stretch(background.rectTransform);
            AddLabel("PARTIDA PAUSADA", 34, new Vector2(0f, 80f), new Vector2(600f, 60f), FontStyle.Bold, Color.white, pauseLayer.transform);
            AddUiButton("CONTINUAR", new Vector2(0f, 5f), new Vector2(260f, 60f), () => TogglePause(), pauseLayer.transform);
            AddUiButton("SAIR DO TREINO", new Vector2(0f, -75f), new Vector2(260f, 54f), onExit, pauseLayer.transform);
        }

        GameObject Box(string name, Vector3 position, Vector3 scale, Color color, bool collider)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(world.transform, false);
            box.transform.position = position;
            box.transform.localScale = scale;
            Paint(box, color);
            if (!collider)
            {
                var hitbox = box.GetComponent<Collider>();
                if (hitbox != null)
                {
                    if (Application.isPlaying) UnityEngine.Object.Destroy(hitbox);
                    else UnityEngine.Object.DestroyImmediate(hitbox);
                }
            }
            worldObjects.Add(box);
            return box;
        }

        void Circle(string name, Vector3 center, float radius, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(world.transform, false);
            var line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 72;
            line.startWidth = line.endWidth = 0.12f;
            line.material = Material(color);
            for (int i = 0; i < 72; i++)
            {
                float angle = i * Mathf.PI * 2f / 72f;
                line.SetPosition(i, center + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
            }
            worldObjects.Add(go);
        }

        void Paint(GameObject target, Color color)
        {
            var renderer = target.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = Material(color);
        }

        Material Material(Color color)
        {
            int key = color.GetHashCode();
            if (materialCache.TryGetValue(key, out var cached)) return cached;
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Standard");
            var material = new Material(shader);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            material.color = color;
            materialCache[key] = material;
            return material;
        }

        RectTransform AddPanel(string name, Color color, Vector2 position, Vector2 size, Transform parent = null)
        {
            var image = AddImage(name, position, size * uiScale, null, parent ?? uiRoot);
            image.color = color;
            image.raycastTarget = false;
            return image.rectTransform;
        }

        Image AddImage(string name, Vector2 position, Vector2 size, Sprite sprite, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = sprite != null;
            if (sprite == null) image.color = new Color(0f, 0f, 0f, 0f);
            var rect = image.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return image;
        }

        Text AddLabel(string content, int fontSize, Vector2 position, Vector2 size, FontStyle style, Color color, Transform parent = null)
        {
            var go = new GameObject("Label_" + content);
            go.transform.SetParent(parent ?? uiRoot, false);
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = content;
            text.fontSize = Mathf.RoundToInt(fontSize * uiScale);
            text.fontStyle = style;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            var rect = text.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size * uiScale;
            return text;
        }

        void AddUiButton(string label, Vector2 position, Vector2 size, Action clicked, Transform parent)
        {
            var image = AddImage("Button_" + label, position, size * uiScale, null, parent);
            image.color = new Color(0.03f, 0.18f, 0.28f, 0.96f);
            var button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(() => clicked?.Invoke());
            AddLabel(label, 18, position, size, FontStyle.Bold, Color.white, parent);
        }

        public void Dispose()
        {
            if (world != null) UnityEngine.Object.Destroy(world);
            world = null;
            foreach (var material in materialCache.Values) if (material != null) UnityEngine.Object.Destroy(material);
            materialCache.Clear();
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }

    public sealed class TrainingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, ICancelHandler
    {
        public RectTransform knob;
        public Action<Vector2> onMove;
        int pointerId = int.MinValue;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (pointerId != int.MinValue) return;
            pointerId = eventData.pointerId;
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (pointerId != eventData.pointerId) return;
            var rect = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out var local)) return;
            float radius = rect.rect.width * 0.30f;
            Vector2 value = Vector2.ClampMagnitude(local / Mathf.Max(radius, 1f), 1f);
            if (knob != null) knob.anchoredPosition = value * radius;
            onMove?.Invoke(value);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (pointerId != eventData.pointerId) return;
            ResetStick();
        }

        public void OnCancel(BaseEventData eventData) => ResetStick();

        void OnDisable() => ResetStick();

        void ResetStick()
        {
            pointerId = int.MinValue;
            if (knob != null) knob.anchoredPosition = Vector2.zero;
            onMove?.Invoke(Vector2.zero);
        }
    }
}
