# Chapter 1 — Sprint Avatar Comparison

## Diagnostic scene

Created by `FUT PRO > Chapter 1 > Build Sprint Avatar Comparison`:

`Assets/Chapter1AnimationSystem/Chapter1_SprintAvatarComparison.unity`

The scene is isolated and contains three independent PlayableGraph lanes at the same playback speed:

- **A — Original FBX:** `Assets/ExternalAnimationTests/Run_sprint.fbx` with the sprint clip.
- **B — Player + Sprint:** `Assets/Resources/Player.prefab` with `Run_sprint_Humanoid_Test.fbx` clip.
- **C — Player + Jog:** `Assets/Resources/Player.prefab` with `Strike Foward Jog.fbx` reference clip.

No production asset, Avatar, controller or prefab is changed.

## Static comparison

| Item | Original sprint FBX | Player Avatar | Jog reference |
|---|---|---|---|
| Source | `Run_sprint.fbx` | `Player.prefab` | `Strike Foward Jog.fbx` |
| Import type | Generic (`animationType: 2`) | Humanoid Avatar from Player/Soccer Idle model | Humanoid clip retargeted to Player |
| Sprint Humanoid copy | Not used as model in lane A; its clip is used in lane B | `Run_sprint_Humanoid_Test` clip | Player clip/controller reference |
| Reported missing bones | None in existing source metrics | Not available as serialized bone map in this static pass | Not available as serialized bone map in this static pass |
| Root runtime | Disabled in comparison | Disabled in comparison | Disabled in comparison |

The sprint source and the Humanoid-test file have identical workspace hashes. The distinction is therefore the original Generic model/rig versus the Humanoid retarget path onto the Player Avatar, not a different motion file.

## What this scene can prove

- Whether the original FBX model can display the sprint without Player retargeting.
- Whether the same clip deforms when applied to the Player Avatar.
- Whether the Jog remains anatomically coherent on the same Player Avatar.
- Whether the deformation appears at source playback or only at Humanoid retargeting.

## Required observation record

| Comparison | Observation | Result |
|---|---|---|
| A vs B — feet/knees | Fill in during Unity Play Mode | Pending visual test |
| A vs B — hips/leg axes | Fill in during Unity Play Mode | Pending visual test |
| B vs C — Player Avatar | Fill in during Unity Play Mode | Pending visual test |
| A — original loop/pose | Fill in during Unity Play Mode | Pending visual test |
| B — retargeted loop/pose | Fill in during Unity Play Mode | Pending visual test |

## Cause determination

The static evidence supports a **retargeting incompatibility as the leading hypothesis**: the original is Generic, the Humanoid copy uses automatic Avatar generation, and the Player uses a different Humanoid Avatar. However, the exact cause is **not declared proven by this file alone**. Unity Play Mode must confirm whether the crossed legs exist in lane A or only in lane B.

Interpretation after the test:

- Deformation in A and B: source rig/animation defect.
- Clean A and deformed B: Player Avatar mapping/T-Pose/retarget defect.
- Clean A, B and C but deformation in the previous review scene: inspect scene/runtime binding separately.

## Required configuration if B is the failing lane

1. Inspect the sprint Humanoid Avatar Configuration without overwriting the source FBX.
2. Verify left/right mapping for Hips, LeftUpperLeg, LeftLowerLeg, LeftFoot, LeftToes and their right counterparts.
3. Verify T-Pose and reference pose, leg axes, Human Scale and root transform.
4. Retarget offline to the same production skeleton as `Player.prefab` if the source Avatar cannot be made stable.
5. Re-run this comparison and the external locomotion review.

No procedural foot rotation, runtime bone swap or artificial leg correction should be used to hide the problem.

## Current decision

`Run_sprint_Humanoid_Test.fbx` remains **REPROVADO** for production. The exact cause is pending the real Unity comparison; this scene provides the controlled test required to prove whether the defect originates in the source rig or the Player Humanoid retarget.
