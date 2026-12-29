using UnityEngine;

namespace FutPro.GameplaySandbox
{
    public enum VerticeAssistProfile { Assistido, Semiautomatico, Manual, Personalizado }
    public sealed class VerticeAssistRuntime : MonoBehaviour
    {
        public VerticeAssistProfile profile = VerticeAssistProfile.Semiautomatico;
        [Range(0, 1)] public float firstTouchDirection = .45f;
        [Range(0, 1)] public float dribbleControl = .45f;
        [Range(0, 1)] public float possessionCorrection = .35f;
        public Vector3 ResolveDesiredDirection(Vector3 raw, PlayerAttributes attributes)
        {
            if (profile == VerticeAssistProfile.Manual) return raw;
            var correction = profile == VerticeAssistProfile.Assistido ? 1f : profile == VerticeAssistProfile.Semiautomatico ? .5f : firstTouchDirection;
            return Vector3.Lerp(raw, raw.normalized, correction * attributes.BalanceFactor).normalized;
        }
        public float ResolveControlDistance(float baseDistance, PlayerAttributes attributes) => baseDistance * Mathf.Lerp(.8f, 1.15f, attributes.ControlFactor - .72f);
    }
}
