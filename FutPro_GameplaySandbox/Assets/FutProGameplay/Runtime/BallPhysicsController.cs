using UnityEngine;

namespace FutPro.GameplaySandbox
{
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public sealed class BallPhysicsController : MonoBehaviour
    {
        public float mass = .43f; public float drag = .08f; public float rollingFriction = .35f;
        Rigidbody body;
        public Rigidbody Body => body;
        void Awake() { body = GetComponent<Rigidbody>(); body.mass = mass; body.linearDamping = drag; body.angularDamping = rollingFriction; body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; }
        public void ApplyKick(Vector3 impulse) { body.AddForce(impulse, ForceMode.Impulse); }
    }
}
