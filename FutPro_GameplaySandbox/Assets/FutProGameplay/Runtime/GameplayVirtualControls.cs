using UnityEngine;
using UnityEngine.EventSystems;
namespace FutPro.GameplaySandbox
{
    public sealed class GameplayVirtualControls : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
    {
        public PlayerInputProvider input; public RectTransform pad; public float radius = 80f;
        public void OnPointerDown(PointerEventData e) => OnDrag(e);
        public void OnDrag(PointerEventData e) { if (!pad || !input) return; Vector2 local; RectTransformUtility.ScreenPointToLocalPointInRectangle(pad, e.position, e.pressEventCamera, out local); input.SetVirtualMove(Vector2.ClampMagnitude(local / radius, 1f)); }
        public void OnPointerUp(PointerEventData e) { if (input) input.SetVirtualMove(Vector2.zero); }
    }
}
