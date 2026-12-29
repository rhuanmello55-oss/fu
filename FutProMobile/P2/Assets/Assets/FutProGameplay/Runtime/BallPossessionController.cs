using UnityEngine;

namespace FutPro.GameplaySandbox
{
    [RequireComponent(typeof(PlayerInputProvider), typeof(PlayerAttributes))]
    public sealed class BallPossessionController : MonoBehaviour
    {
        public BallPhysicsController ball; public float detectionRadius = 1.25f; public float baseControlDistance = 1.05f; public float lossSpeed = 7f;
        public bool HasPossession { get; private set; }
        PlayerInputProvider input; PlayerAttributes attributes; VerticeAssistRuntime assist;
        void Awake() { input = GetComponent<PlayerInputProvider>(); attributes = GetComponent<PlayerAttributes>(); assist = GetComponent<VerticeAssistRuntime>(); }
        void FixedUpdate()
        {
            if (!ball) return;
            var distance = Vector3.Distance(transform.position, ball.transform.position);
            if (!HasPossession && input.PossessionIntent && distance <= detectionRadius && ball.Body.linearVelocity.magnitude < lossSpeed) HasPossession = true;
            if (HasPossession)
            {
                var desired = assist ? assist.ResolveControlDistance(baseControlDistance, attributes) : baseControlDistance;
                var target = transform.position + transform.forward * desired + Vector3.up * .12f;
                var error = target - ball.transform.position;
                if (error.magnitude > 1.2f || ball.Body.linearVelocity.magnitude > lossSpeed) HasPossession = false;
                else ball.Body.AddForce(error * attributes.ControlFactor * 18f, ForceMode.Acceleration);
            }
        }
        public void ForceRelease() { HasPossession = false; }
    }
}
