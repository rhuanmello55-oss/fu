using UnityEngine;

namespace FutPro
{
    public class FutProActor : MonoBehaviour
    {
        public bool goalkeeper;
        // Supplied by FutProApp for action attribution and the existing contact system.
        [System.NonSerialized] public MatchState Match;

        Animator animator;
        PlayerAnimationBridge animationBridge;
        MatchPlayer lastApplied;
        Renderer[] skins;

        void Awake()
        {
            animator = GetComponentInChildren<Animator>(true);
            if (animator != null)
            {
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            }
            skins = GetComponentsInChildren<Renderer>();
            animationBridge = GetComponent<PlayerAnimationBridge>();
            if (animationBridge == null) animationBridge = gameObject.AddComponent<PlayerAnimationBridge>();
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
            if (animator == null || player == null) return;
            lastApplied = player;
            PollBallContact(player);
            if (animationBridge != null && animationBridge.Apply(player, hasPossession, goalkeeper, Match)) return;
            // Keep a safe legacy fallback if a prefab is missing an Animator state/controller.
            ApplyLegacyFallback(player, hasPossession);
        }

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

        // Receiver for manually calibrated Animation Events. Current FBXs do not
        // have confirmed contact events, so MatchSim's existing token/failsafe remains.
        public void OnBallContactMoment()
        {
            if (Match == null || lastApplied == null || !lastApplied.pendingActive) return;
            MatchSim.TryExecutePendingContact(Match, lastApplied.team * 11 + lastApplied.index, lastApplied.pendingToken);
        }

        void ApplyLegacyFallback(MatchPlayer player, bool hasPossession)
        {
            var state = "Idle";
            if (goalkeeper)
            {
                if (player.action == "defesa") state = "Catch";
                else if (player.action == "mergulho") state = "Dive";
                else if (player.action == "bloqueio") state = "Block";
                else if (player.action == "reposicao") state = "Throw";
                else if (player.speed > 1.2f) state = "Sidestep";
            }
            else if (player.action == "chute") state = "Kick";
            else if (player.action == "passe") state = "Pass";
            else if (player.action == "carrinho") state = "Tackle";
            else if (player.action == "cabeceio") state = "Header";
            else if (player.action == "controle") state = "Receive";
            else if (player.action == "drible" && hasPossession) state = "Dribble";
            else if (player.speed >= 1.25f) state = "Run";

            var hash = Animator.StringToHash(state);
            animator.speed = 1f;
            if (animator.HasState(0, hash) && !animator.GetCurrentAnimatorStateInfo(0).IsName(state))
                animator.CrossFadeInFixedTime(hash, 0.14f, 0);
        }
    }
}
