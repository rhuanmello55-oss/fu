using UnityEngine;

namespace FutPro.GameplaySandbox
{
    public sealed class PlayerAttributes : MonoBehaviour
    {
        [Range(1, 99)] public float control = 52f;
        [Range(1, 99)] public float acceleration = 70f;
        [Range(1, 99)] public float balance = 70f;
        [Range(1, 99)] public float speed = 75f;
        public float ControlFactor => Mathf.Lerp(.72f, 1.08f, control / 99f);
        public float AccelerationFactor => Mathf.Lerp(.65f, 1.15f, acceleration / 99f);
        public float BalanceFactor => Mathf.Lerp(.7f, 1.05f, balance / 99f);
    }
}
