using UnityEngine;

namespace FutPro.AnimationChapter1
{
    [RequireComponent(typeof(Animator))]
    public sealed class PlayerAnimationController : MonoBehaviour
    {
        [SerializeField] float walkSpeed = 1.2f, jogSpeed = 2.6f, runSpeed = 4f, sprintSpeed = 5.8f, crossFade = .14f;
        [SerializeField] bool goalkeeper;
        Animator animator; PlayerAnimationStateMachine machine = new PlayerAnimationStateMachine(); PlayerAnimationState action;
        public PlayerAnimationState CurrentState => machine.Current;
        void Awake() { animator = GetComponent<Animator>(); animator.applyRootMotion = false; machine.Changed += Play; }
        void Update() { if (action != PlayerAnimationState.Idle) return; var local = transform.InverseTransformDirection(new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"))); var speed = new Vector2(local.x, local.z).magnitude * 5.8f; var state = speed < .1f ? PlayerAnimationState.Idle : speed < walkSpeed ? PlayerAnimationState.Walk : speed < jogSpeed ? PlayerAnimationState.Jog : speed < runSpeed ? PlayerAnimationState.Run : PlayerAnimationState.Sprint; if (Mathf.Abs(local.x) > Mathf.Abs(local.z) * 1.4f) state = local.x < 0 ? PlayerAnimationState.StrafeLeft : PlayerAnimationState.StrafeRight; else if (local.z < -.25f) state = PlayerAnimationState.Backward; machine.Set(state); }
        public void RequestAction(PlayerAnimationState state) { action = state; machine.Set(state); }
        void Play(PlayerAnimationState state) { var name = state.ToString(); if (animator.HasState(0, Animator.StringToHash(name))) animator.CrossFadeInFixedTime(name, crossFade); }
        public static bool IsGoalkeeper(PlayerAnimationState s) => s >= PlayerAnimationState.KeeperPositioning;
    }
}
