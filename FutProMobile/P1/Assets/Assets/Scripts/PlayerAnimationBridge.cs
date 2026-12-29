using UnityEngine;

namespace FutPro
{
    /// <summary>Per-player bridge from authoritative MatchPlayer state to an independent Animator.</summary>
    [DisallowMultipleComponent]
    public sealed class PlayerAnimationBridge : MonoBehaviour
    {
        Animator animator;
        PlayerLocomotion locomotion;
        PlayerActionController actions;
        PlayerAnimationStateMachine stateMachine;
        PlayerAnimationController animationController;

        public PlayerAnimationState RequestedState { get; private set; }
        public PlayerAnimationActionOrigin ActionOrigin { get; private set; }
        public PlayerAnimationState MissingDedicatedClipFor { get; private set; }
        public bool UsesFallbackClip { get; private set; }

        void Awake()
        {
            animator = GetComponentInChildren<Animator>(true);
            if (animator == null) return;
            animator.applyRootMotion = false;
            locomotion = new PlayerLocomotion();
            actions = new PlayerActionController();
            stateMachine = new PlayerAnimationStateMachine();
            animationController = new PlayerAnimationController(animator);
        }

        public bool Apply(MatchPlayer player, bool hasPossession, bool goalkeeper, MatchState match)
        {
            if (animator == null || player == null) return false;

            var motion = locomotion.Evaluate(player);
            var action = actions.Evaluate(player, hasPossession, goalkeeper, match);
            if (action.IsValid) ActionOrigin = action.Origin;

            var oneShotPlaying = animationController.IsOneShotPlaying(stateMachine.Current, goalkeeper);
            var locomotionState = goalkeeper && !action.IsValid &&
                                  (motion.State == PlayerAnimationState.StrafeLeft || motion.State == PlayerAnimationState.StrafeRight)
                                  ? PlayerAnimationState.KeeperSidestep : motion.State;
            var requested = stateMachine.Resolve(locomotionState, action, oneShotPlaying);
            bool dedicated;
            PlayerAnimationState missing;
            if (!animationController.Apply(requested, motion, goalkeeper, out dedicated, out missing))
                return false;

            stateMachine.Commit(requested);
            RequestedState = requested;
            MissingDedicatedClipFor = missing;
            UsesFallbackClip = !dedicated || missing != PlayerAnimationState.None;
            return true;
        }

        public void ResetAnimationState()
        {
            if (locomotion != null) locomotion.Reset();
            if (stateMachine != null) stateMachine.Reset();
            RequestedState = PlayerAnimationState.None;
            MissingDedicatedClipFor = PlayerAnimationState.None;
            UsesFallbackClip = false;
        }
    }
}
