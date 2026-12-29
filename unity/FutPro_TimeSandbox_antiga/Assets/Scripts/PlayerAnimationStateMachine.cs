namespace FutPro
{
    /// <summary>Owns per-character animation priority and one-shot lifecycle.</summary>
    public sealed class PlayerAnimationStateMachine
    {
        public PlayerAnimationState Current { get; private set; }

        public PlayerAnimationState Resolve(PlayerAnimationState locomotion, PlayerAnimationActionRequest action, bool currentOneShotPlaying)
        {
            if (action.IsValid)
            {
                if (currentOneShotPlaying && IsOneShot(Current) && Current != action.State && Priority(action.State) <= Priority(Current))
                    return Current;
                return action.State;
            }

            if (currentOneShotPlaying && IsOneShot(Current))
                return Current;
            return locomotion;
        }

        public void Commit(PlayerAnimationState state) { Current = state; }
        public void Reset() { Current = PlayerAnimationState.None; }

        public static bool IsOneShot(PlayerAnimationState state)
        {
            return state == PlayerAnimationState.Pass || state == PlayerAnimationState.Shoot ||
                   state == PlayerAnimationState.Tackle || state == PlayerAnimationState.Receive ||
                   state == PlayerAnimationState.Header || state == PlayerAnimationState.KeeperCatch ||
                   state == PlayerAnimationState.KeeperDive || state == PlayerAnimationState.KeeperBlock ||
                   state == PlayerAnimationState.KeeperThrow;
        }

        static int Priority(PlayerAnimationState state)
        {
            switch (state)
            {
                case PlayerAnimationState.KeeperDive:
                case PlayerAnimationState.KeeperBlock: return 4;
                case PlayerAnimationState.Tackle: return 3;
                case PlayerAnimationState.Shoot:
                case PlayerAnimationState.Header:
                case PlayerAnimationState.KeeperCatch: return 2;
                case PlayerAnimationState.Pass:
                case PlayerAnimationState.Receive:
                case PlayerAnimationState.KeeperThrow: return 1;
                default: return 0;
            }
        }
    }
}
