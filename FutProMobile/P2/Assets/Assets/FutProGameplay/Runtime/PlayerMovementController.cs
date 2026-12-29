using UnityEngine;

namespace FutPro.GameplaySandbox
{
    [RequireComponent(typeof(PlayerInputProvider), typeof(PlayerAttributes))]
    public sealed class PlayerMovementController : MonoBehaviour
    {
        public float maxSpeed = 6f;
        public float acceleration = 18f;
        public float deceleration = 22f;
        public bool temporaryVisualRepresentation = true;
        public Vector3 Velocity { get; private set; }
        PlayerInputProvider input; PlayerAttributes attributes; VerticeAssistRuntime assist;
        void Awake() { input = GetComponent<PlayerInputProvider>(); attributes = GetComponent<PlayerAttributes>(); assist = GetComponent<VerticeAssistRuntime>(); }
        void FixedUpdate()
        {
            var raw = new Vector3(input.MoveIntent.x, 0, input.MoveIntent.y);
            var desired = assist ? assist.ResolveDesiredDirection(raw, attributes) : raw;
            var target = desired * maxSpeed * (attributes.speed / 99f);
            var rate = target.sqrMagnitude > .01f ? acceleration * attributes.AccelerationFactor : deceleration;
            Velocity = Vector3.MoveTowards(Velocity, target, rate * Time.fixedDeltaTime);
            transform.position += Velocity * Time.fixedDeltaTime;
            if (Velocity.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(Velocity), 1f - Mathf.Exp(-12f * Time.fixedDeltaTime));
        }
    }
}
