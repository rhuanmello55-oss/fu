using UnityEngine;

namespace FutPro.Gameplay
{
    public enum PassKind
    {
        Short,
        DrivenGround,
        Long,
        Lofted,
        Through,
        Cross
    }

    public enum ShotKind
    {
        Normal,
        Finesse,
        Power,
        Chip,
        Header
    }

    public struct KickTrajectory
    {
        public Vector3 velocity;
        public float curl;
        public float spin;
    }

    /// <summary>
    /// Cálculo físico de passes e finalizações inspirado em FC Mobile / eFootball / PES 2018.
    /// </summary>
    public static class PassingAndShooting
    {
        public static KickTrajectory ComputePass(Vector3 from, Vector3 to, PassKind kind, int passStat)
        {
            var delta = new Vector3(to.x - from.x, 0f, to.z - from.z);
            var dist = Mathf.Max(0.5f, delta.magnitude);
            var dir = delta / dist;
            var statFactor = Mathf.Clamp01((passStat - 40f) / 60f);

            float speed;
            float lift;
            switch (kind)
            {
                case PassKind.DrivenGround:
                    speed = Mathf.Lerp(15f, 22f, statFactor);
                    lift = 0.2f;
                    break;
                case PassKind.Long:
                    speed = Mathf.Clamp(dist * 0.68f, 16f, 26f) + statFactor * 2.5f;
                    lift = Mathf.Clamp(dist * 0.18f, 3.5f, 8.5f);
                    break;
                case PassKind.Lofted:
                case PassKind.Cross:
                    speed = Mathf.Clamp(dist * 0.62f, 14f, 23f);
                    lift = Mathf.Clamp(dist * 0.24f, 4.5f, 9.5f);
                    break;
                case PassKind.Through:
                    speed = Mathf.Lerp(16f, 23f, statFactor);
                    lift = 0.4f;
                    break;
                default: // Short
                    speed = Mathf.Clamp(dist * 0.85f, 11f, 18f) + statFactor * 1.5f;
                    lift = 0.1f;
                    break;
            }

            return new KickTrajectory
            {
                velocity = new Vector3(dir.x * speed, lift, dir.z * speed),
                curl = kind == PassKind.Cross ? 1.8f : 0f,
                spin = 0f
            };
        }

        public static KickTrajectory ComputeShot(Vector3 from, Vector3 goalTarget, ShotKind kind, int shotStat)
        {
            var delta = new Vector3(goalTarget.x - from.x, 0f, goalTarget.z - from.z);
            var dist = Mathf.Max(1f, delta.magnitude);
            var dir = delta / dist;
            var statFactor = Mathf.Clamp01((shotStat - 40f) / 60f);

            float speed;
            float lift;
            float curl = 0f;

            switch (kind)
            {
                case ShotKind.Finesse:
                    speed = Mathf.Lerp(21f, 28f, statFactor);
                    lift = Mathf.Lerp(3.2f, 4.6f, statFactor);
                    curl = 3.2f;
                    break;
                case ShotKind.Power:
                    speed = Mathf.Lerp(27f, 35f, statFactor);
                    lift = Mathf.Lerp(2.4f, 3.8f, statFactor);
                    break;
                case ShotKind.Chip:
                    speed = Mathf.Lerp(15f, 19f, statFactor);
                    lift = Mathf.Lerp(7.5f, 9.8f, statFactor);
                    break;
                case ShotKind.Header:
                    speed = Mathf.Lerp(16f, 22f, statFactor);
                    lift = 1.6f;
                    break;
                default: // Normal
                    speed = Mathf.Lerp(22f, 29f, statFactor);
                    lift = Mathf.Lerp(2.6f, 4.0f, statFactor);
                    break;
            }

            return new KickTrajectory
            {
                velocity = new Vector3(dir.x * speed, lift, dir.z * speed),
                curl = curl,
                spin = kind == ShotKind.Power ? -1.5f : 0f
            };
        }
    }
}
