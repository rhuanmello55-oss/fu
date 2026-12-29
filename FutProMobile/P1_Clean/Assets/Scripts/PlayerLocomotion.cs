using UnityEngine;

namespace FutPro
{
    /// <summary>Classifies simulation motion only. It never writes to a Transform.</summary>
    public sealed class PlayerLocomotion
    {
        const float IdleSpeed = 0.18f;
        const float WalkTopSpeed = 1.25f;
        const float JogTopSpeed = 3.45f;
        const float RunTopSpeed = 5.25f;

        float previousSpeed;
        float previousDirection;
        Vector2 previousVelocity;
        bool hasPreviousSample;
        PlayerAnimationState previousSpeedBand;
        bool hasPreviousSpeedBand;

        public PlayerLocomotionFrame Evaluate(MatchPlayer player)
        {
            if (player == null)
                return new PlayerLocomotionFrame(PlayerAnimationState.Idle, 0f, 0f, 0f);

            var velocity = new Vector2(player.vx, player.vz);
            var speed = Mathf.Max(Mathf.Max(0f, player.speed), velocity.magnitude);
            var forward = new Vector2(Mathf.Sin(player.dir), Mathf.Cos(player.dir));
            var right = new Vector2(forward.y, -forward.x);
            var forwardSpeed = Vector2.Dot(velocity, forward);
            var lateralSpeed = Vector2.Dot(velocity, right);
            var state = PlayerAnimationState.Idle;

            if (speed <= IdleSpeed)
            {
                var turned = hasPreviousSample && Mathf.Abs(Mathf.DeltaAngle(previousDirection * Mathf.Rad2Deg, player.dir * Mathf.Rad2Deg)) > 12f;
                state = previousSpeed > 0.55f ? PlayerAnimationState.Stop : turned ? PlayerAnimationState.Turn : PlayerAnimationState.Idle;
            }
            else
            {
                var frameTime = Mathf.Max(Time.deltaTime, 1f / 120f);
                var acceleration = hasPreviousSample ? (speed - previousSpeed) / frameTime : 0f;
                var headingChanged = hasPreviousSample && speed > 0.9f && previousVelocity.sqrMagnitude > 0.81f &&
                                     Vector2.Dot(previousVelocity.normalized, velocity.normalized) < 0.58f;
                var speedBand = ClassifyForwardSpeed(speed);

                if (hasPreviousSpeedBand) speedBand = ApplySpeedHysteresis(speed, speedBand);
                if (speedBand == PlayerAnimationState.Walk || speedBand == PlayerAnimationState.Jog ||
                    speedBand == PlayerAnimationState.Run || speedBand == PlayerAnimationState.Sprint)
                {
                    previousSpeedBand = speedBand;
                    hasPreviousSpeedBand = true;
                }

                if (acceleration > 1.5f && forwardSpeed > 0.25f)
                    state = PlayerAnimationState.Acceleration;
                else if (acceleration < -2f && speed > 0.35f && forwardSpeed > 0.1f)
                    state = PlayerAnimationState.Deceleration;
                else if (headingChanged)
                    state = PlayerAnimationState.DirectionChange;
                else if (forwardSpeed < -0.45f && Mathf.Abs(forwardSpeed) > Mathf.Abs(lateralSpeed) * 1.15f)
                    state = PlayerAnimationState.Backward;
                else if (Mathf.Abs(lateralSpeed) > 0.55f && Mathf.Abs(lateralSpeed) > Mathf.Abs(forwardSpeed) * 1.15f)
                    state = lateralSpeed < 0f ? PlayerAnimationState.StrafeLeft : PlayerAnimationState.StrafeRight;
                else if (Mathf.Abs(lateralSpeed) > 0.55f)
                    state = PlayerAnimationState.DirectionChange;
                else
                    state = speedBand;
            }

            previousSpeed = speed;
            previousDirection = player.dir;
            previousVelocity = velocity;
            hasPreviousSample = true;
            return new PlayerLocomotionFrame(state, speed, forwardSpeed, lateralSpeed);
        }

        static PlayerAnimationState ClassifyForwardSpeed(float speed)
        {
            if (speed < WalkTopSpeed) return PlayerAnimationState.Walk;
            if (speed < JogTopSpeed) return PlayerAnimationState.Jog;
            if (speed < RunTopSpeed) return PlayerAnimationState.Run;
            return PlayerAnimationState.Sprint;
        }

        PlayerAnimationState ApplySpeedHysteresis(float speed, PlayerAnimationState classified)
        {
            switch (previousSpeedBand)
            {
                case PlayerAnimationState.Walk:
                    if (speed < WalkTopSpeed + 0.15f) return PlayerAnimationState.Walk;
                    break;
                case PlayerAnimationState.Jog:
                    if (speed > WalkTopSpeed - 0.15f && speed < JogTopSpeed + 0.15f) return PlayerAnimationState.Jog;
                    break;
                case PlayerAnimationState.Run:
                    if (speed > JogTopSpeed - 0.15f && speed < RunTopSpeed + 0.15f) return PlayerAnimationState.Run;
                    break;
                case PlayerAnimationState.Sprint:
                    if (speed > RunTopSpeed - 0.15f) return PlayerAnimationState.Sprint;
                    break;
            }
            return classified;
        }

        public void Reset()
        {
            previousSpeed = 0f;
            previousDirection = 0f;
            previousVelocity = Vector2.zero;
            hasPreviousSample = false;
            previousSpeedBand = PlayerAnimationState.None;
            hasPreviousSpeedBand = false;
        }
    }
}
