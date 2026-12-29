namespace FutPro
{
    public enum PlayerAnimationState
    {
        None,
        Idle,
        Walk,
        Jog,
        Run,
        Sprint,
        Acceleration,
        Deceleration,
        Stop,
        Turn,
        StrafeLeft,
        StrafeRight,
        Backward,
        DirectionChange,
        Dribble,
        Pass,
        Shoot,
        Tackle,
        Receive,
        Header,
        KeeperIdle,
        KeeperSidestep,
        KeeperCatch,
        KeeperDive,
        KeeperBlock,
        KeeperRecovery,
        KeeperThrow
    }

    public enum PlayerAnimationActionOrigin
    {
        None,
        ControlledPlayer,
        MatchAI,
        GoalkeeperLogic,
        Unattributed
    }

    public struct PlayerLocomotionFrame
    {
        public readonly PlayerAnimationState State;
        public readonly float Speed;
        public readonly float ForwardSpeed;
        public readonly float LateralSpeed;

        public PlayerLocomotionFrame(PlayerAnimationState state, float speed, float forwardSpeed, float lateralSpeed)
        {
            State = state;
            Speed = speed;
            ForwardSpeed = forwardSpeed;
            LateralSpeed = lateralSpeed;
        }
    }

    public struct PlayerAnimationActionRequest
    {
        public readonly PlayerAnimationState State;
        public readonly PlayerAnimationActionOrigin Origin;
        public readonly string Action;

        public PlayerAnimationActionRequest(PlayerAnimationState state, PlayerAnimationActionOrigin origin, string action)
        {
            State = state;
            Origin = origin;
            Action = action;
        }

        public bool IsValid { get { return State != PlayerAnimationState.None; } }
    }
}
