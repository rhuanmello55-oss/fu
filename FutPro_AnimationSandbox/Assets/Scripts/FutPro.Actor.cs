using UnityEngine;

namespace FutPro
{
    public class FutProActor : MonoBehaviour
    {
        public bool goalkeeper;
        // Fase 7B: partida atual (preenchida pelo App a cada frame).
        [System.NonSerialized] public MatchState Match;
        Animator animator;
        string current;
        MatchPlayer lastApplied;
        Renderer[] skins;
        Vector2 previousVelocity;
        bool hasPreviousVelocity;
        // Fase 7I.2 (sandbox): banda de locomoção com histerese + cooldown.
        MotionState locoBand = MotionState.Idle;
        float directionCooldown;
        float previousSpeed;
        bool hasPreviousSpeed;

        enum MotionState
        {
            Idle,
            Walk,
            Jog,
            Run,
            Sprint,
            Lateral,
            Backward,
            Dribble,
            DirectionChange,
            Pass,
            Shoot,
            Defend,
            Tackle,
            Receive,
            // Fase 7J (sandbox): domínios classificados pela sim; clips dedicados
            // aguardam avaliacao visual (nenhum aprovado ate aqui).
            ChestControl,
            ThighControl,
            SoleControl,
            FirstTouch,
            Cushion,
            CloseControl,
            Header,
            KeeperCatch,
            KeeperDive,
            KeeperBlock,
            KeeperThrow
        }

        void Awake()
        {
            animator = GetComponentInChildren<Animator>();
            if (animator != null) animator.applyRootMotion = false;
            skins = GetComponentsInChildren<Renderer>();
            if (animator != null) animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
        }

        public void Tint(Color color)
        {
            if (skins == null) return;
            foreach (var skin in skins)
            {
                if (skin == null) continue;
                foreach (var material in skin.materials)
                {
                    if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.Lerp(material.GetColor("_BaseColor"), color, 0.45f));
                    else if (material.HasProperty("_Color")) material.color = Color.Lerp(material.color, color, 0.45f);
                }
            }
        }

        public void Apply(MatchPlayer player)
        {
            Apply(player, false);
        }

        public void Apply(MatchPlayer player, bool hasPossession)
        {
            if (animator == null) return;
            lastApplied = player;
            PollBallContact(player);
            var motion = SelectMotion(player, hasPossession);
            var state = ControllerState(motion);
            var rate = PlaybackRate(motion);
            // Fase 7I.2: suaviza a taxa (aceleração/frenagem) p/ reduzir foot sliding
            // em trocas de faixa; sem dt (ex.: edit mode) aplica direto.
            var dt = Time.deltaTime;
            animator.speed = dt > 0f ? Mathf.MoveTowards(animator.speed, rate, 3f * dt) : rate;
            if (directionCooldown > 0f) directionCooldown = Mathf.Max(0f, directionCooldown - dt);

            // These assets are shared; Animator state remains on this character's instance.
            if (state == current) return;
            var hash = Animator.StringToHash(state);
            if (!animator.HasState(0, hash))
            {
                // Fase 7I.2: controller ainda sem os estados novos (setup pendente
                // no sandbox) — locomoção degrada para Run em vez de travar.
                if (IsLocomotion(motion) && animator.HasState(0, Animator.StringToHash("Run")))
                {
                    state = "Run";
                    if (state == current) return;
                    hash = Animator.StringToHash(state);
                }
                else return;
            }
            current = state;
            animator.CrossFadeInFixedTime(hash, 0.12f, 0);
        }

        // Fase 7B: consulta o Animator deste jogador (instancia propria) e
        // dispara o contato pendente quando o marcador temporal e atingido.
        // Clips sem contato confirmado usam o fallback documentado em
        // BallContactDefinitions (SyncFinalized=false ate a auditoria visual).
        void PollBallContact(MatchPlayer player)
        {
            if (Match == null || player == null || !player.pendingActive) return;
            var def = BallContactDefinitions.ForAction(player.pendingAction);
            if (def == null) return;
            var info = animator.GetCurrentAnimatorStateInfo(0);
            if (!info.IsName(def.AnimatorState)) return;
            if (BallContactDefinitions.IsDue(def, info.normalizedTime))
                MatchSim.TryExecutePendingContact(Match, player.team * 11 + player.index, player.pendingToken);
        }

        // Receptor de Animation Event: adicionar no frame de contato real do
        // clip (Kick/Pass/Throw) quando ele for visualmente confirmado.
        public void OnBallContactMoment()
        {
            if (Match == null || lastApplied == null || !lastApplied.pendingActive) return;
            MatchSim.TryExecutePendingContact(Match, lastApplied.team * 11 + lastApplied.index, lastApplied.pendingToken);
        }

        MotionState SelectMotion(MatchPlayer player, bool hasPossession)
        {
            if (goalkeeper)
            {
                if (player.action == "defesa") return MotionState.KeeperCatch;
                if (player.action == "mergulho") return MotionState.KeeperDive;
                if (player.action == "bloqueio") return MotionState.KeeperBlock;
                if (player.action == "reposicao") return MotionState.KeeperThrow;
                return player.speed > 1.2f ? MotionState.Lateral : MotionState.Idle;
            }

            if (player.action == "chute") return MotionState.Shoot;
            if (player.action == "passe") return MotionState.Pass;
            if (player.action == "carrinho") return MotionState.Tackle;
            if (player.action == "cabeceio") return MotionState.Header;
            if (player.action == "dominio_peito") return MotionState.ChestControl;
            if (player.action == "dominio_coxa") return MotionState.ThighControl;
            if (player.action == "dominio_sola") return MotionState.SoleControl;
            if (player.action == "primeiro_toque") return MotionState.FirstTouch;
            if (player.action == "amortecimento") return MotionState.Cushion;
            if (player.action == "controle_proximo") return MotionState.CloseControl;
            if (player.action == "dominio_chapa" || player.action == "controle") return MotionState.Receive;
            if (player.action == "drible" && hasPossession) return MotionState.Dribble;

            if (player.speed < 0.18f) { locoBand = MotionState.Idle; previousSpeed = player.speed; hasPreviousSpeed = true; return MotionState.Idle; }

            var forward = new Vector2(Mathf.Sin(player.dir), Mathf.Cos(player.dir));
            var lateral = new Vector2(forward.y, -forward.x);
            var velocity = new Vector2(player.vx, player.vz);
            var forwardSpeed = Vector2.Dot(velocity, forward);
            var lateralSpeed = Vector2.Dot(velocity, lateral);
            var directionChanged = hasPreviousVelocity && velocity.sqrMagnitude > 0.64f && previousVelocity.sqrMagnitude > 0.64f &&
                                   Vector2.Dot(previousVelocity.normalized, velocity.normalized) < 0.55f;
            previousVelocity = velocity;
            hasPreviousVelocity = true;

            // Fase 7I.2: parada rápida = queda brusca de velocidade (sem clip próprio;
            // mapeada para DirectionChange como interino documentado).
            var quickStop = hasPreviousSpeed && previousSpeed > 2.5f && player.speed < 0.7f;
            previousSpeed = player.speed;
            hasPreviousSpeed = true;
            var changed = directionChanged || quickStop;
            if (changed && directionCooldown <= 0f) directionCooldown = 0.35f;
            else changed = false;

            locoBand = SelectLocomotionBand(player.speed, forwardSpeed, lateralSpeed, hasPossession, changed, quickStop, locoBand);
            return locoBand;
        }

        // Fase 7I.2: seleção pura de locomoção (testável sem Animator).
        // Bandas Walk/Jog/Run/Sprint com histerese de 0,25 m/s nos limiares
        // 1,8 / 3,2 / 5,0. Aceleração/frenagem são tratadas pela suavização
        // da taxa no Apply (sem clips dedicados aprovados até aqui).
        static MotionState SelectLocomotionBand(float speed, float forwardSpeed, float lateralSpeed,
            bool hasPossession, bool directionChanged, bool quickStop, MotionState previousBand)
        {
            if (hasPossession && speed > 0.55f) return MotionState.Dribble;
            if (quickStop) return MotionState.DirectionChange;
            if (directionChanged && speed > 0.8f) return MotionState.DirectionChange;
            if (forwardSpeed < -0.45f) return MotionState.Backward;
            if (Mathf.Abs(lateralSpeed) > Mathf.Abs(forwardSpeed) * 1.15f) return MotionState.Lateral;
            return BandForSpeed(speed, previousBand);
        }

        static int BandIndex(MotionState band)
        {
            switch (band)
            {
                case MotionState.Walk: return 0;
                case MotionState.Jog: return 1;
                case MotionState.Run: return 2;
                case MotionState.Sprint: return 3;
                default: return -1;
            }
        }

        static MotionState BandForSpeed(float speed, MotionState previousBand)
        {
            var thresholds = new[] { 1.8f, 3.2f, 5.0f };
            var desiredIdx = speed < thresholds[0] ? 0 : speed < thresholds[1] ? 1 : speed < thresholds[2] ? 2 : 3;
            var prevIdx = BandIndex(previousBand);
            if (prevIdx >= 0 && desiredIdx != prevIdx)
            {
                const float hyst = 0.25f;
                if (desiredIdx > prevIdx && speed < thresholds[prevIdx] + hyst) return previousBand;
                if (desiredIdx < prevIdx && speed > thresholds[desiredIdx] - hyst) return previousBand;
            }
            switch (desiredIdx)
            {
                case 0: return MotionState.Walk;
                case 1: return MotionState.Jog;
                case 2: return MotionState.Run;
                default: return MotionState.Sprint;
            }
        }

        static bool IsLocomotion(MotionState motion)
        {
            return motion == MotionState.Walk || motion == MotionState.Jog || motion == MotionState.Run ||
                   motion == MotionState.Sprint || motion == MotionState.Lateral || motion == MotionState.Backward ||
                   motion == MotionState.DirectionChange;
        }

        string ControllerState(MotionState motion)
        {
            switch (motion)
            {
                case MotionState.Pass: return "Pass";
                case MotionState.Shoot: return "Kick";
                case MotionState.Tackle: return "Tackle";
                case MotionState.Receive: return "Receive";
                // Fase 7J: interino — nenhum clip dedicado aprovado visualmente.
                case MotionState.ChestControl:
                case MotionState.ThighControl:
                case MotionState.SoleControl:
                case MotionState.FirstTouch:
                case MotionState.Cushion:
                case MotionState.CloseControl:
                    return "Receive";
                case MotionState.Header: return "Header";
                case MotionState.Dribble: return "Dribble";
                case MotionState.KeeperCatch: return "Catch";
                case MotionState.KeeperDive: return "Dive";
                case MotionState.KeeperBlock: return "Block";
                case MotionState.KeeperThrow: return "Throw";
                case MotionState.Lateral when goalkeeper: return "Sidestep";
                case MotionState.Idle: return "Idle";
                // Fase 7I.2 (sandbox): estados dedicados no Player.controller do sandbox.
                // Walk = Jog Forward Diagonal em taxa baixa (interino: sem clip Walk
                // aprovado na 7I/7I.1); DirectionChange idem via estado Jog.
                case MotionState.Walk: return "Walk";
                case MotionState.Jog: return "Jog";
                case MotionState.Run: return "Run";
                case MotionState.Sprint: return "Sprint";
                case MotionState.Lateral: return "Lateral";
                case MotionState.Backward: return "Backward";
                case MotionState.DirectionChange: return "Jog";
                default: return "Idle";
            }
        }

        static float PlaybackRate(MotionState motion)
        {
            switch (motion)
            {
                case MotionState.Walk: return 0.62f;
                case MotionState.Jog: return 0.85f;
                case MotionState.Sprint: return 1.12f;
                case MotionState.Lateral:
                case MotionState.Backward:
                case MotionState.DirectionChange: return 0.9f;
                default: return 1f;
            }
        }
    }
}
