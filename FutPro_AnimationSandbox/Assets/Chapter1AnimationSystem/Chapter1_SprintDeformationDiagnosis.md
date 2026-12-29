# Sprint Deformation Diagnosis — `Run_sprint_Humanoid_Test.fbx`

## Status

The sprint is **rejected in the Player laboratory state**. It must not be promoted to production or used as the P0 sprint until the retargeting problem is resolved and revalidated.

No FBX, Avatar, prefab, controller or script was modified during this diagnosis.

## Evidence collected

### Correct clip and source identity

- The external review builder loads exactly `Assets/ExternalAnimationTests/Run_sprint_Humanoid_Test.fbx`.
- It selects the first non-`__preview__` `AnimationClip` from that asset and sends it to `AnimationClipPlayable`.
- The review runtime clears the Player Animator controller, sets `applyRootMotion=false`, and uses one independent PlayableGraph.
- `Run_sprint.fbx` and `Run_sprint_Humanoid_Test.fbx` have the same file hash in the workspace, so the visible deformation is not caused by the wrong animation file being selected between those two files.

### Import and rig facts

`Run_sprint_Humanoid_Test.fbx.meta` reports:

- `animationType: 3` — Humanoid.
- `avatarSetup: 1` — automatic Avatar setup.
- `autoGenerateAvatarMappingIfUnspecified: 1`.
- `resampleCurves: 1`.
- `animationImportErrors` and `animationImportWarnings` empty.
- No explicit `sourceAvatar` mapping.
- `humanDescription.human` is not serialized as a manually reviewed bone map; the Avatar is generated automatically.

The original `Run_sprint.fbx.meta` is `animationType: 2` and `avatarSetup: 0`, i.e. a Generic/original import. The Humanoid copy is therefore not the original rig binding; it is a retargeted import path.

### Original-motion evidence

The existing `VisualReview_2026-12-28/02_run_sprint_metrics.json` was generated from the original `download/FBX/Run_sprint.fbx`. It reports:

- 20 frames at 0.633 s.
- No missing bones.
- Mean body yaw approximately 0.47° with a narrow yaw range.
- Mean lean approximately 7.23°.
- Left and right feet are present as separate tracked bones.
- The source motion has large root travel and incomplete loop closure, but the report does not describe crossed feet or a missing bone.

This does not prove final visual quality, but it is evidence that the source animation contains a coherent two-foot skeleton signal before Player-avatar retargeting.

## Comparative conclusion

| Stage | Result | Conclusion |
|---|---|---|
| Original Generic FBX/source metrics | Separate feet, no missing bones; visual quality not fully approved | No evidence that the source file itself is missing the leg bones |
| Humanoid import | Avatar valid according to existing report; mapping was auto-generated | Technical validity is not proof of correct leg-axis mapping |
| Player.prefab Avatar | Uses the Player/Soccer Idle Humanoid Avatar and a different character skeleton/proportion set | Retarget target differs from the source skeleton |
| PlayableGraph | Correct clip is selected; controller is cleared; root motion is disabled | No evidence of cross-character Animator control or wrong clip |
| Player laboratory playback | Both feet cross and legs deform into an X | Failure appears at or after Humanoid retargeting onto the Player Avatar |

## Most likely root cause

The deformation is a **Humanoid retargeting/mapping incompatibility between the auto-generated Avatar for `Run_sprint_Humanoid_Test.fbx` and the Avatar used by `Player.prefab`**, not a missing PlayableGraph listener or a wrong clip selection.

The source is from a different skeleton family/proportion set than the Player/Soccer Idle character. Automatic mapping can mark an Avatar valid while still assigning incorrect leg orientation, mirrored upper/lower-leg axes, or an unsuitable T-pose/reference pose. Those errors commonly manifest as crossed feet and an X-shaped leg posture only after retargeting.

The current evidence does **not** prove whether the exact bad mapping is left/right leg inversion, reference-pose axis error, or source/target rest-pose mismatch. That distinction requires opening the Avatar Configuration and comparing the mapped bones and T-pose visually in Unity.

## What is not the cause

- It is not a missing `AnimationClip`: the builder loads the named Humanoid-test asset and its embedded clip.
- It is not Root Motion: `applyRootMotion=false` affects world displacement, not leg retarget orientation.
- It is not an Animator-sharing issue: the external review creates one Player instance and one independent PlayableGraph.
- It is not safe to fix by rotating feet, swapping bones at runtime, or adding procedural offsets; those would hide the retargeting defect and corrupt other clips.

## Required Unity comparison test

The following test remains required for final proof:

1. Open `Run_sprint_Humanoid_Test.fbx` Avatar Configuration and inspect both leg chains, left/right labels, T-pose and warning state.
2. Play the embedded clip on the FBX's own original model/Avatar, without the Player prefab.
3. Play the same clip on `Player.prefab` with its own Avatar.
4. Play `Strike Foward Jog.fbx` on the same Player prefab as the control.
5. Pause at identical contact frames and compare hips, knees, ankles and foot orientation.
6. Confirm whether the X appears on the source model, only on Player retargeting, or in both.

Expected interpretation:

- X on source and Player: source animation/rig itself is defective.
- Clean source, X only on Player: Avatar mapping/reference-pose incompatibility is confirmed.
- Clean source and Player but X only in the review scene: inspect the runtime Animator/avatar assignment and PlayableGraph binding.

## Recommended correction

1. Do not alter the FBX or approve the sprint.
2. In a disposable diagnostic copy only, manually inspect/correct the Humanoid Avatar mapping and T-pose for the sprint source; do not overwrite the original asset.
3. If the source rig cannot produce a stable mapping to the Player Avatar, retarget the animation offline onto the same production skeleton used by `Soccer Idle`/`Player.prefab`, exporting a new, clearly named FBX with documented provenance.
4. Re-run the external review and compare against `Strike Foward Jog`.
5. Approve only if knees/feet remain anatomically coherent, the cycle is acceptable, and no excessive foot sliding or transition pop is present.

## Final diagnosis

**Confirmed:** the correct sprint clip is loaded; the source and Humanoid-test files are the same bytes; the Humanoid-test import uses automatic Avatar generation; the Player target uses a different Avatar; the visual failure is present when the motion is retargeted to the Player character.

**Not yet proven without Unity Avatar Configuration:** the exact incorrect bone mapping or T-pose axis responsible for the crossed feet.

**Decision:** `Run_sprint_Humanoid_Test.fbx` remains **REPROVADO** for the current Player laboratory state and is not promoted to production.
