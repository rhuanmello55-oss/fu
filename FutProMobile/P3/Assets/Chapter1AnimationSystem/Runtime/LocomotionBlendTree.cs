using UnityEngine;

namespace FutPro.AnimationChapter1
{
    [CreateAssetMenu(menuName = "FUT PRO/Chapter 1/Locomotion Blend Tree Definition")]
    public sealed class LocomotionBlendTree : ScriptableObject
    {
        public AnimationClip idle, walk, jog, run, sprint, strafeLeft, strafeRight, backward;
        public bool HasDedicatedClip(PlayerAnimationState state) => state switch { PlayerAnimationState.Idle => idle, PlayerAnimationState.Walk => walk, PlayerAnimationState.Jog => jog, PlayerAnimationState.Run => run, PlayerAnimationState.Sprint => sprint, PlayerAnimationState.StrafeLeft => strafeLeft, PlayerAnimationState.StrafeRight => strafeRight, PlayerAnimationState.Backward => backward, _ => null } != null;
    }
}
