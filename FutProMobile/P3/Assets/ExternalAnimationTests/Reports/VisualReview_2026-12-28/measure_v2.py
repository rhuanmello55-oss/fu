import bpy
import json
import math
import os
from mathutils import Vector

OUT = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox\Assets\ExternalAnimationTests\Reports\VisualReview_2026-12-28"

CLIPS = [
    {
        "id": "01_jog_forward_diagonal",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Forward Diagonal.fbx",
        "kind": "mixamo",
    },
    {
        "id": "02_run_sprint",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\FBX\Run_sprint.fbx",
        "kind": "kinemiq",
    },
    {
        "id": "03_jog_strafe_right",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Strafe Right.fbx",
        "kind": "mixamo",
    },
    {
        "id": "04_jog_backward_diagonal",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Backward Diagonal.fbx",
        "kind": "mixamo",
    },
]

BONES = {
    "mixamo": {
        "hips": "mixamorig:Hips",
        "spine": "mixamorig:Spine2",
        "head": "mixamorig:Head",
        "l_upleg": "mixamorig:LeftUpLeg",
        "l_leg": "mixamorig:LeftLeg",
        "l_foot": "mixamorig:LeftFoot",
        "l_toe": "mixamorig:LeftToeBase",
        "r_upleg": "mixamorig:RightUpLeg",
        "r_leg": "mixamorig:RightLeg",
        "r_foot": "mixamorig:RightFoot",
        "r_toe": "mixamorig:RightToeBase",
        "l_arm": "mixamorig:LeftArm",
        "l_fore": "mixamorig:LeftForeArm",
        "l_hand": "mixamorig:LeftHand",
        "r_arm": "mixamorig:RightArm",
        "r_fore": "mixamorig:RightForeArm",
        "r_hand": "mixamorig:RightHand",
    },
    "kinemiq": {
        "hips": "pelvis",
        "spine": "spine_03",
        "head": "Head",
        "l_upleg": "thigh_l",
        "l_leg": "calf_l",
        "l_foot": "foot_l",
        "l_toe": "ball_l",
        "r_upleg": "thigh_r",
        "r_leg": "calf_r",
        "r_foot": "foot_r",
        "r_toe": "ball_r",
        "l_arm": "upperarm_l",
        "l_fore": "lowerarm_l",
        "l_hand": "hand_l",
        "r_arm": "upperarm_r",
        "r_fore": "lowerarm_r",
        "r_hand": "hand_r",
    },
}


def bone_world(arm, name):
    pb = arm.pose.bones[name]
    return arm.matrix_world @ pb.head


def ang(a, b, c):
    ba = (a - b).normalized()
    bc = (c - b).normalized()
    return math.degrees(math.acos(max(-1.0, min(1.0, ba.dot(bc)))))


def yaw_of(forward):
    return math.degrees(math.atan2(forward.x, forward.y))


def analyze(clip):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=clip["fbx"])
    arm = [o for o in bpy.data.objects if o.type == "ARMATURE"][0]
    action = arm.animation_data.action
    bones = BONES[clip["kind"]]
    start = int(round(action.frame_range[0]))
    end = int(round(action.frame_range[1]))
    fps = 30.0
    frames = []
    scene = bpy.context.scene
    for f in range(start, end + 1):
        scene.frame_set(f)
        bpy.context.view_layer.update()
        hips = bone_world(arm, bones["hips"])
        lhip = bone_world(arm, bones["l_upleg"])
        rhip = bone_world(arm, bones["r_upleg"])
        spine = bone_world(arm, bones["spine"])
        head = bone_world(arm, bones["head"])
        right = (rhip - lhip).normalized()
        up = (spine - hips).normalized()
        forward = right.cross(up).normalized()
        sample = {"frame": f, "hips": hips.copy(), "forward": forward.copy(), "head": head.copy()}
        for k, name in bones.items():
            sample[k] = bone_world(arm, name).copy()
        sample["l_knee"] = ang(sample["l_upleg"], sample["l_leg"], sample["l_foot"])
        sample["r_knee"] = ang(sample["r_upleg"], sample["r_leg"], sample["r_foot"])
        sample["l_elbow"] = ang(sample["l_arm"], sample["l_fore"], sample["l_hand"])
        sample["r_elbow"] = ang(sample["r_arm"], sample["r_fore"], sample["r_hand"])
        sample["yaw"] = yaw_of(forward)
        sample["lean"] = math.degrees(math.asin(max(-1.0, min(1.0, forward.z))))
        # torso twist: shoulder vs hip yaw
        frames.append(sample)

    hips0 = frames[0]["hips"]
    hipsN = frames[-1]["hips"]
    travel = hipsN - hips0
    travel_xy = Vector((travel.x, travel.y, 0.0))
    duration = (end - start) / fps
    speed = travel_xy.length / duration if duration else 0.0
    travel_yaw = math.degrees(math.atan2(travel_xy.x, travel_xy.y)) if travel_xy.length > 1e-4 else None

    # Pose loop error ignoring root translation: compare local offsets from hips.
    def local(sample, key):
        p = sample[key] - sample["hips"]
        return Vector((p.x, p.y, p.z))

    loop_keys = ["l_foot", "r_foot", "l_hand", "r_hand", "head", "l_toe", "r_toe"]
    loop_err = {k: (local(frames[-1], k) - local(frames[0], k)).length for k in loop_keys}

    min_z = min(min(s["l_toe"].z, s["r_toe"].z, s["l_foot"].z, s["r_foot"].z) for s in frames)
    thresh = min_z + 0.03

    def contact_stats(foot, toe):
        world_speeds = []
        planted = []
        heights = []
        for i in range(1, len(frames)):
            cur = frames[i]
            prev = frames[i - 1]
            z = min(cur[toe].z, cur[foot].z)
            heights.append(z)
            if z <= thresh:
                d = Vector((cur[foot].x - prev[foot].x, cur[foot].y - prev[foot].y)).length
                world_speeds.append(d * fps)
                planted.append(cur["frame"])
        return {
            "planted_frames": planted,
            "avg_world_speed_mps": round(sum(world_speeds) / len(world_speeds), 3) if world_speeds else None,
            "max_world_speed_mps": round(max(world_speeds), 3) if world_speeds else None,
            "min_speed_mps": round(min(world_speeds), 3) if world_speeds else None,
        }

    # Facing vs travel: football diagonal jogs often keep torso toward a focus, not travel dir.
    mean_yaw = sum(s["yaw"] for s in frames) / len(frames)
    facing_vs_travel = None
    if travel_yaw is not None:
        facing_vs_travel = (mean_yaw - travel_yaw + 180) % 360 - 180

    # Foot clearance: max toe height
    summary = {
        "frame_start": start,
        "frame_end": end,
        "duration_s": round(duration, 3),
        "horizontal_travel_m": round(travel_xy.length, 3),
        "avg_speed_mps": round(speed, 3),
        "avg_speed_kmh": round(speed * 3.6, 2),
        "travel_yaw_deg": round(travel_yaw, 2) if travel_yaw is not None else None,
        "mean_body_yaw_deg": round(mean_yaw, 2),
        "facing_minus_travel_deg": round(facing_vs_travel, 2) if facing_vs_travel is not None else None,
        "mean_lean_deg": round(sum(s["lean"] for s in frames) / len(frames), 2),
        "hips_z_minmax": [round(min(s["hips"].z for s in frames), 3), round(max(s["hips"].z for s in frames), 3)],
        "hips_z_bob_m": round(max(s["hips"].z for s in frames) - min(s["hips"].z for s in frames), 3),
        "l_toe_z": [round(min(s["l_toe"].z for s in frames), 3), round(max(s["l_toe"].z for s in frames), 3)],
        "r_toe_z": [round(min(s["r_toe"].z for s in frames), 3), round(max(s["r_toe"].z for s in frames), 3)],
        "lowest_z": round(min_z, 4),
        "left_contact": contact_stats("l_foot", "l_toe"),
        "right_contact": contact_stats("r_foot", "r_toe"),
        "loop_pose_error_m": {k: round(v, 4) for k, v in loop_err.items()},
        "knee_l": [round(min(s["l_knee"] for s in frames), 1), round(max(s["l_knee"] for s in frames), 1)],
        "knee_r": [round(min(s["r_knee"] for s in frames), 1), round(max(s["r_knee"] for s in frames), 1)],
        "elbow_l": [round(min(s["l_elbow"] for s in frames), 1), round(max(s["l_elbow"] for s in frames), 1)],
        "elbow_r": [round(min(s["r_elbow"] for s in frames), 1), round(max(s["r_elbow"] for s in frames), 1)],
        "per_frame": [
            {
                "f": s["frame"],
                "hips": [round(s["hips"].x, 3), round(s["hips"].y, 3), round(s["hips"].z, 3)],
                "l_toe_z": round(s["l_toe"].z, 3),
                "r_toe_z": round(s["r_toe"].z, 3),
                "l_foot": [round(s["l_foot"].x, 3), round(s["l_foot"].y, 3), round(s["l_foot"].z, 3)],
                "r_foot": [round(s["r_foot"].x, 3), round(s["r_foot"].y, 3), round(s["r_foot"].z, 3)],
                "yaw": round(s["yaw"], 1),
                "lean": round(s["lean"], 1),
                "l_knee": round(s["l_knee"], 1),
                "r_knee": round(s["r_knee"], 1),
            }
            for s in frames
        ],
    }
    path = os.path.join(OUT, clip["id"] + "_metrics_v2.json")
    with open(path, "w", encoding="utf-8") as fh:
        json.dump(summary, fh, indent=2)
    print("MEASURED", clip["id"], json.dumps({k: summary[k] for k in summary if k != "per_frame"}))


def main():
    for clip in CLIPS:
        analyze(clip)
    print("ALL_DONE")


if __name__ == "__main__":
    main()
