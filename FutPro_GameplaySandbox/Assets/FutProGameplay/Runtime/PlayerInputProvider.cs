using UnityEngine;

namespace FutPro.GameplaySandbox
{
    public sealed class PlayerInputProvider : MonoBehaviour
    {
        public Vector2 MoveIntent { get; private set; }
        public bool PossessionIntent { get; private set; }
        public bool ManualProfileRequested { get; private set; }
        public void SetVirtualMove(Vector2 value) => MoveIntent = Vector2.ClampMagnitude(value, 1f);
        public void SetVirtualPossession(bool value) => PossessionIntent = value;
        void Update()
        {
            var keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            MoveIntent = keyboard.sqrMagnitude > .001f ? Vector2.ClampMagnitude(keyboard, 1f) : MoveIntent;
            if (keyboard.sqrMagnitude < .001f) MoveIntent = Vector2.ClampMagnitude(MoveIntent * .88f, 1f);
            PossessionIntent = Input.GetKey(KeyCode.Space) || PossessionIntent;
            if (Input.GetKeyDown(KeyCode.Alpha1)) ManualProfileRequested = false;
            if (Input.GetKeyDown(KeyCode.Alpha2)) ManualProfileRequested = true;
        }
        public void ClearTransientInput() { PossessionIntent = false; }
    }
}
