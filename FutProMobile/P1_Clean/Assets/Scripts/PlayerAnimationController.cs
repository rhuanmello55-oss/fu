using UnityEngine;

namespace FutPro
{
    /// <summary>Small Animator adapter. This object never moves the character or the ball.</summary>
    public sealed class PlayerAnimationController
    {
        readonly Animator animator;
        string activeControllerState;

        public PlayerAnimationController(Animator target)
        {
            animator = target;
            if (animator != null) animator.applyRootMotion = false;
        }

        public bool Apply(PlayerAnimationState state, PlayerLocomotionFrame motion, bool goalkeeper,
                          out bool dedicatedClip, out PlayerAnimationState missingDedicatedClip)
        {
            dedicatedClip = false;
            missingDedicatedClip = PlayerAnimationState.None;
            if (animator == null) return false;

            string controllerState;
            float rate;
            var resolved = ResolveControllerState(state, motion, goalkeeper, out controllerState, out rate, out dedicatedClip);
            if (!resolved)
            {
                missingDedicatedClip = state;
                controllerState = "Idle";
                rate = 1f;
            }
            else if (!dedicatedClip)
            {
                missingDedicatedClip = state;
            }

            var hash = Animator.StringToHash(controllerState);
            if (!animator.HasState(0, hash)) return false;
            animator.speed = rate;
            if (controllerState == activeControllerState) return true;

            animator.CrossFadeInFixedTime(hash, 0.14f, 0);
            activeControllerState = controllerState;
            return true;
        }

        public bool IsOneShotPlaying(PlayerAnimationState state, bool goalkeeper)
        {
            if (animator == null || !PlayerAnimationStateMachine.IsOneShot(state)) return false;
            string controllerState;
            float rate;
            bool dedicated;
            var frame = new PlayerLocomotionFrame(state, 0f, 0f, 0f);
            if (!ResolveControllerState(state, frame, goalkeeper, out controllerState, out rate, out dedicated)) return false;

            var info = animator.GetCurrentAnimatorStateInfo(0);
            if (info.IsName(controllerState)) return info.normalizedTime < 1f;
            if (animator.IsInTransition(0))
            {
                var next = animator.GetNextAnimatorStateInfo(0);
                return next.IsName(controllerState) && next.normalizedTime < 1f;
            }
            return false;
        }

        public static bool ResolveControllerState(PlayerAnimationState state, PlayerLocomotionFrame motion,
                                                  bool goalkeeper, out string controllerState,
                                                  out float playbackRate, out bool dedicatedClip)
        {
            controllerState = "Idle";
            playbackRate = 1f;
            dedicatedClip = false;

            if (goalkeeper)
            {
                switch (state)
                {
                    case PlayerAnimationState.Idle:
                    case PlayerAnimationState.KeeperIdle: controllerState = "Idle"; dedicatedClip = true; return true;
                    case PlayerAnimationState.KeeperSidestep: controllerState = "Sidestep"; dedicatedClip = true; playbackRate = Mathf.Clamp(motion.Speed / 2f, 0.75f, 1.2f); return true;
                    case PlayerAnimationState.KeeperCatch: controllerState = "Catch"; dedicatedClip = true; return true;
                    case PlayerAnimationState.KeeperDive: controllerState = "Dive"; dedicatedClip = true; return true;
                    case PlayerAnimationState.KeeperBlock: controllerState = "Block"; dedicatedClip = true; return true;
                    case PlayerAnimationState.KeeperThrow: controllerState = "Throw"; dedicatedClip = true; return true;
                    default: return false;
                }
            }

            switch (state)
            {
                case PlayerAnimationState.Idle: controllerState = "Idle"; dedicatedClip = true; return true;
                case PlayerAnimationState.Jog:
                    controllerState = "Run";
                    dedicatedClip = true;
                    playbackRate = Mathf.Clamp(motion.Speed / 3.1f, 0.65f, 1.1f);
                    return true;
                case PlayerAnimationState.Run:
                    controllerState = "Run";
                    playbackRate = Mathf.Clamp(motion.Speed / 3.7f, 0.95f, 1.32f);
                    return true; // Forward jog clip is a disclosed fallback; no separate run clip is installed.
                case PlayerAnimationState.Sprint:
                    controllerState = "Run";
                    playbackRate = 1.32f;
                    return true; // Forward jog fallback only. This is not a dedicated sprint animation.
                case PlayerAnimationState.Acceleration:
                    if (motion.ForwardSpeed > 0.2f)
                    {
                        controllerState = "Run";
                        playbackRate = Mathf.Clamp(motion.Speed / 3.1f, 0.65f, 1.25f);
                        return true;
                    }
                    return false;
                case PlayerAnimationState.Deceleration:
                    if (motion.ForwardSpeed > 0.2f)
                    {
                        controllerState = "Run";
                        playbackRate = Mathf.Clamp(motion.Speed / 3.7f, 0.65f, 1.1f);
                        return true;
                    }
                    return false;
                case PlayerAnimationState.Stop:
                case PlayerAnimationState.Turn:
                    controllerState = "Idle";
                    return true;
                case PlayerAnimationState.Dribble: controllerState = "Dribble"; dedicatedClip = true; return true;
                case PlayerAnimationState.Pass: controllerState = "Pass"; dedicatedClip = true; return true;
                case PlayerAnimationState.Shoot: controllerState = "Kick"; dedicatedClip = true; return true;
                case PlayerAnimationState.Tackle: controllerState = "Tackle"; dedicatedClip = true; return true;
                case PlayerAnimationState.Receive: controllerState = "Receive"; dedicatedClip = true; return true;
                case PlayerAnimationState.Header: controllerState = "Header"; dedicatedClip = true; return true;
                default: return false; // Walk, directional gait and turns have no matching production clip.
            }
        }
    }
}
