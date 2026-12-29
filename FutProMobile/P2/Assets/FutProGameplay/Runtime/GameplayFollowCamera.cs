using UnityEngine;
namespace FutPro.GameplaySandbox
{
    public sealed class GameplayFollowCamera : MonoBehaviour
    {
        public Transform target; public Vector3 offset = new Vector3(0, 6, -8); public float smooth = 8f;
        void LateUpdate() { if (!target) return; transform.position = Vector3.Lerp(transform.position, target.position + offset, 1f - Mathf.Exp(-smooth * Time.deltaTime)); transform.LookAt(target.position + Vector3.up); }
    }
}
