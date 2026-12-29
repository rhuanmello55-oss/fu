using System;
using UnityEngine;

namespace FutPro.AnimationChapter1
{
    public enum PlayerAnimationState { Idle, Walk, Jog, Run, Sprint, StartRunning, StopRunning, TurnLeft, TurnRight, StrafeLeft, StrafeRight, Backward, DirectionChange, BallControl, Reception, FirstTouch, Dribble, CloseControl, Shielding, Pass, ThroughPass, Cross, Shot, Header, Tackle, KeeperPositioning, KeeperSidestep, KeeperCatch, KeeperSave, KeeperDive, KeeperParry, KeeperRecovery, KeeperThrow }
    public sealed class PlayerAnimationStateMachine
    {
        public PlayerAnimationState Current { get; private set; } = PlayerAnimationState.Idle;
        public event Action<PlayerAnimationState> Changed;
        public void Set(PlayerAnimationState state) { if (Current == state) return; Current = state; Changed?.Invoke(state); }
    }
}
