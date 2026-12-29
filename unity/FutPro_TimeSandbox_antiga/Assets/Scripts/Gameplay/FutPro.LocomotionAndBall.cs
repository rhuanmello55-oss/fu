using UnityEngine;

namespace FutPro.Gameplay
{
    public enum LocomotionGait
    {
        Idle,
        Walk,
        Jog,
        Run,
        Sprint,
        Strafe,
        Backpedal,
        Shielding
    }

    /// <summary>
    /// Módulo independente de locomoção, domínio/condução de bola, drible físico
    /// e separação corporal para o FutPro Mobile (sem dependências de animação do Codex).
    /// </summary>
    public static class LocomotionAndBall
    {
        public static LocomotionGait ClassifyGait(float speed, float maxSpeed, bool shielding, bool movingBackward)
        {
            if (shielding) return LocomotionGait.Shielding;
            if (speed < 0.25f) return LocomotionGait.Idle;
            if (movingBackward && speed < maxSpeed * 0.65f) return LocomotionGait.Backpedal;
            var ratio = maxSpeed > 0.01f ? speed / maxSpeed : 0f;
            if (ratio < 0.32f) return LocomotionGait.Walk;
            if (ratio < 0.62f) return LocomotionGait.Jog;
            if (ratio < 0.88f) return LocomotionGait.Run;
            return LocomotionGait.Sprint;
        }

        public static void StepLocomotion(
            ref float x, ref float z,
            ref float vx, ref float vz,
            ref float dir, ref float speed,
            float desiredVx, float desiredVz,
            float halfLength, float halfWidth,
            float dt)
        {
            var wantSpeed = Mathf.Sqrt(desiredVx * desiredVx + desiredVz * desiredVz);
            var turnPenalty = 1f;
            if (speed > 2.5f && wantSpeed > 0.5f)
            {
                var curDir = new Vector2(vx, vz).normalized;
                var wantDir = new Vector2(desiredVx, desiredVz).normalized;
                var dot = Vector2.Dot(curDir, wantDir);
                turnPenalty = Mathf.Lerp(0.55f, 1f, (dot + 1f) * 0.5f);
            }

            var accel = wantSpeed > speed ? 11.5f * turnPenalty : 18.5f;
            vx = Mathf.MoveTowards(vx, desiredVx * turnPenalty, accel * dt);
            vz = Mathf.MoveTowards(vz, desiredVz * turnPenalty, accel * dt);
            x = Mathf.Clamp(x + vx * dt, -halfLength + 0.4f, halfLength - 0.4f);
            z = Mathf.Clamp(z + vz * dt, -halfWidth + 0.4f, halfWidth - 0.4f);

            speed = Mathf.Sqrt(vx * vx + vz * vz);
            if (speed > 0.35f)
            {
                var wantAngle = Mathf.Atan2(vx, vz) * Mathf.Rad2Deg;
                var turnRate = Mathf.Lerp(12f, 5.5f, Mathf.Clamp01(speed / 9f));
                dir = Mathf.LerpAngle(dir * Mathf.Rad2Deg, wantAngle, 1f - Mathf.Exp(-turnRate * dt)) * Mathf.Deg2Rad;
            }
        }

        public static void ApplyPhysicalDribble(
            float playerVx, float playerVz,
            Vector2 burstDir, float skillFactor,
            ref float ballVx, ref float ballVz)
        {
            ballVx = playerVx + burstDir.x * (3.6f + skillFactor * 0.25f);
            ballVz = playerVz + burstDir.y * (3.6f + skillFactor * 0.25f);
        }
    }
}
