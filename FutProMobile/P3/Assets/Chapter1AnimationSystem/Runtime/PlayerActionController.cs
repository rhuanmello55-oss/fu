using UnityEngine;

namespace FutPro.AnimationChapter1
{
    public sealed class PlayerActionController : MonoBehaviour
    {
        [SerializeField] PlayerAnimationController animationController;
        public void Request(PlayerAnimationState state) { if (animationController != null) animationController.RequestAction(state); }
    }
}
