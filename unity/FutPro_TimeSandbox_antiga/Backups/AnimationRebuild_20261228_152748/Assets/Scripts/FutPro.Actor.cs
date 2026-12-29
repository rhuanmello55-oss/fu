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

        enum MotionState
        {
            Idle,
            Walk,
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
            // Gameplay action timers are shorter than several one-shot clips.
            // Keep the visual action on this Animator until its own clip ends;
            // this does not extend gameplay state or affect ball simulation.
            if (IsLocomotionRequest(motion) && IsCurrentOneShotStillPlaying()) return;
            var state = ControllerState(motion);
            var rate = PlaybackRate(motion);
            animator.speed = rate;

            // These assets are shared; Animator state remains on this character's instance.
            if (state == current) return;
            var hash = Animator.StringToHash(state);
            if (!animator.HasState(0, hash)) return;
            current = state;
            animator.CrossFadeInFixedTime(hash, 0.12f, 0);
        }

        bool IsCurrentOneShotStillPlaying()
        {
            if (string.IsNullOrEmpty(current) || !IsOneShotActionState(current)) return false;

            var state = animator.GetCurrentAnimatorStateInfo(0);
            if (animator.IsInTransition(0))
            {
                var next = animator.GetNextAnimatorStateInfo(0);
                if (next.IsName(current)) state = next;
            }

            return state.IsName(current) && state.normalizedTime < 1f;
        }

        static bool IsOneShotActionState(string state)
        {
            return state == "Pass" || state == "Kick" || state == "Tackle" ||
                   state == "Receive" || state == "Header" || state == "Catch" ||
                   state == "Dive" || state == "Block" || state == "Throw";
        }

        static bool IsLocomotionRequest(MotionState motion)
        {
            return motion == MotionState.Idle || motion == MotionState.Walk ||
                   motion == MotionState.Run || motion == MotionState.Sprint ||
                   motion == MotionState.Lateral || motion == MotionState.Backward ||
                   motion == MotionState.DirectionChange;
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
            if (player.action == "controle") return MotionState.Receive;
            // Dribble is an explicit player action. Possession alone must not
            // turn every controlled movement into a skill animation.
            if (player.action == "drible" && hasPossession) return MotionState.Dribble;

            if (player.speed < 0.18f) return MotionState.Idle;
            var forward = new Vector2(Mathf.Sin(player.dir), Mathf.Cos(player.dir));
            var lateral = new Vector2(forward.y, -forward.x);
            var velocity = new Vector2(player.vx, player.vz);
            var forwardSpeed = Vector2.Dot(velocity, forward);
            var lateralSpeed = Vector2.Dot(velocity, lateral);
            var directionChanged = hasPreviousVelocity && velocity.sqrMagnitude > 0.64f && previousVelocity.sqrMagnitude > 0.64f &&
                                   Vector2.Dot(previousVelocity.normalized, velocity.normalized) < 0.55f;
            previousVelocity = velocity;
            hasPreviousVelocity = true;

            if (directionChanged) return MotionState.DirectionChange;
            if (forwardSpeed < -0.45f) return MotionState.Backward;
            if (Mathf.Abs(lateralSpeed) > Mathf.Abs(forwardSpeed) * 1.15f) return MotionState.Lateral;
            if (player.speed < 1.65f) return MotionState.Walk;
            if (player.speed > 5.0f) return MotionState.Sprint;
            return MotionState.Run;
        }

        string ControllerState(MotionState motion)
        {
            switch (motion)
            {
                case MotionState.Pass: return "Pass";
                case MotionState.Shoot: return "Kick";
                case MotionState.Tackle: return "Tackle";
                case MotionState.Receive: return "Receive";
                case MotionState.Header: return "Header";
                case MotionState.Dribble: return "Dribble";
                case MotionState.KeeperCatch: return "Catch";
                case MotionState.KeeperDive: return "Dive";
                case MotionState.KeeperBlock: return "Block";
                case MotionState.KeeperThrow: return "Throw";
                case MotionState.Lateral when goalkeeper: return "Sidestep";
                case MotionState.Idle: return "Idle";
                // The installed set has one outfield locomotion clip: forward jog.
                // Keep these categories distinct in selection while reusing that clip.
                case MotionState.Walk:
                case MotionState.Run:
                case MotionState.Sprint:
                case MotionState.Lateral:
                case MotionState.Backward:
                case MotionState.DirectionChange:
                    return "Run";
                default: return "Idle";
            }
        }

        static float PlaybackRate(MotionState motion)
        {
            switch (motion)
            {
                case MotionState.Walk: return 0.62f;
                case MotionState.Sprint: return 1.22f;
                case MotionState.Lateral:
                case MotionState.Backward: return 0.9f;
                default: return 1f;
            }
        }
    }
}
