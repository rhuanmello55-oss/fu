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
        "hips": "mixamorig:Hips",
        "head": "mixamorig:Head",
        "neck": "mixamorig:Neck",
        "spine": "mixamorig:Spine2",
        "l_upleg": "mixamorig:LeftUpLeg",
        "r_upleg": "mixamorig:RightUpLeg",
        "l_foot": "mixamorig:LeftFoot",
        "r_foot": "mixamorig:RightFoot",
        "l_toe": "mixamorig:LeftToeBase",
        "r_toe": "mixamorig:RightToeBase",
        "l_arm": "mixamorig:LeftArm",
        "r_arm": "mixamorig:RightArm",
        "l_hand": "mixamorig:LeftHand",
        "r_hand": "mixamorig:RightHand",
    },
    {
        "id": "02_run_sprint",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\FBX\Run_sprint.fbx",
        "hips": "pelvis",
        "head": "Head",
        "neck": "neck_01",
        "spine": "spine_03",
        "l_upleg": "thigh_l",
        "r_upleg": "thigh_r",
        "l_foot": "foot_l",
        "r_foot": "foot_r",
        "l_toe": "ball_l",
        "r_toe": "ball_r",
        "l_arm": "upperarm_l",
        "r_arm": "upperarm_r",
        "l_hand": "hand_l",
        "r_hand": "hand_r",
    },
    {
        "id": "03_jog_strafe_right",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Strafe Right.fbx",
        "hips": "mixamorig:Hips",
        "head": "mixamorig:Head",
        "neck": "mixamorig:Neck",
        "spine": "mixamorig:Spine2",
        "l_upleg": "mixamorig:LeftUpLeg",
        "r_upleg": "mixamorig:RightUpLeg",
        "l_foot": "mixamorig:LeftFoot",
        "r_foot": "mixamorig:RightFoot",
        "l_toe": "mixamorig:LeftToeBase",
        "r_toe": "mixamorig:RightToeBase",
        "l_arm": "mixamorig:LeftArm",
        "r_arm": "mixamorig:RightArm",
        "l_hand": "mixamorig:LeftHand",
        "r_hand": "mixamorig:RightHand",
    },
    {
        "id": "04_jog_backward_diagonal",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Backward Diagonal.fbx",
        "hips": "mixamorig:Hips",
        "head": "mixamorig:Head",
        "neck": "mixamorig:Neck",
        "spine": "mixamorig:Spine2",
        "l_upleg": "mixamorig:LeftUpLeg",
        "r_upleg": "mixamorig:RightUpLeg",
        "l_foot": "mixamorig:LeftFoot",
        "r_foot": "mixamorig:RightFoot",
        "l_toe": "mixamorig:LeftToeBase",
        "r_toe": "mixamorig:RightToeBase",
        "l_arm": "mixamorig:LeftArm",
        "r_arm": "mixamorig:RightArm",
        "l_hand": "mixamorig:LeftHand",
        "r_hand": "mixamorig:RightHand",
    },
]


def bone_world(arm, name):
    pb = arm.pose.bones.get(name)
    if pb is None:
        return None
    return arm.matrix_world @ pb.head


def bone_tail(arm, name):
    pb = arm.pose.bones.get(name)
    if pb is None:
        return None
    return arm.matrix_world @ pb.tail


def yaw_of(v):
    return math.degrees(math.atan2(v.x, v.y))


def horiz(v):
    return Vector((v.x, v.y, 0.0))


def analyze(clip):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=clip["fbx"])
    arm = [o for o in bpy.data.objects if o.type == "ARMATURE"][0]
    action = arm.animation_data.action
    start = int(round(action.frame_range[0]))
    end = int(round(action.frame_range[1]))
    scene = bpy.context.scene
    frames = []
    missing = [k for k, n in clip.items() if k not in ("id", "fbx") and arm.pose.bones.get(n) is None]
    for f in range(start, end + 1):
        scene.frame_set(f)
        bpy.context.view_layer.update()
        hips = bone_world(arm, clip["hips"])
        head = bone_world(arm, clip["head"])
        neck = bone_world(arm, clip["neck"]) or head
        spine = bone_world(arm, clip["spine"])
        lhip = bone_world(arm, clip["l_upleg"])
        rhip = bone_world(arm, clip["r_upleg"])
        lfoot = bone_world(arm, clip["l_foot"])
        rfoot = bone_world(arm, clip["r_foot"])
        ltoe = bone_world(arm, clip["l_toe"])
        rtoe = bone_world(arm, clip["r_toe"])
        lhand = bone_world(arm, clip["l_hand"])
        rhand = bone_world(arm, clip["r_hand"])
        right = (rhip - lhip).normalized()
        up = (spine - hips).normalized()
        hip_forward = right.cross(up).normalized()
        toe_l = horiz(ltoe - lfoot)
        toe_r = horiz(rtoe - rfoot)
        toe_dir = (toe_l.normalized() + toe_r.normalized())
        if toe_dir.length > 1e-5:
            toe_dir.normalize()
        head_fwd = horiz(head - neck) if neck else Vector((0, 0, 0))
        frames.append({
            "f": f,
            "hips": hips,
            "head": head,
            "hip_forward": hip_forward,
            "toe_dir": toe_dir,
            "head_fwd": head_fwd,
            "lfoot": lfoot,
            "rfoot": rfoot,
            "ltoe": ltoe,
            "rtoe": rtoe,
            "lhand": lhand,
            "rhand": rhand,
            "head_z": head.z,
            "hips_z": hips.z,
        })

    travel = horiz(frames[-1]["hips"] - frames[0]["hips"])
    travel_n = travel.normalized() if travel.length > 1e-5 else Vector((0, 1, 0))
    mean_hip_fwd = Vector((0, 0, 0))
    mean_toe = Vector((0, 0, 0))
    for s in frames:
        mean_hip_fwd += horiz(s["hip_forward"])
        mean_toe += s["toe_dir"]
    mean_hip_fwd.normalize()
    if mean_toe.length > 1e-5:
        mean_toe.normalize()

    def ang(a, b):
        a = horiz(a).normalized()
        b = horiz(b).normalized()
        return math.degrees(math.acos(max(-1.0, min(1.0, a.dot(b)))))

    # Plant slip: foot XY displacement while toe near ground.
    min_z = min(min(s["ltoe"].z, s["rtoe"].z) for s in frames)
    thresh = min_z + 0.035

    def plant_path(side):
        pts = []
        for s in frames:
            toe = s["ltoe"] if side == "l" else s["rtoe"]
            foot = s["lfoot"] if side == "l" else s["rfoot"]
            if toe.z <= thresh:
                pts.append((s["f"], round(foot.x, 3), round(foot.y, 3), round(toe.z, 3)))
        slip = 0.0
        if len(pts) >= 2:
            # consecutive planted segments only
            for i in range(1, len(pts)):
                if pts[i][0] == pts[i - 1][0] + 1:
                    dx = pts[i][1] - pts[i - 1][1]
                    dy = pts[i][2] - pts[i - 1][2]
                    slip += math.hypot(dx, dy)
        return {"planted": pts, "consecutive_slip_m": round(slip, 3)}

    # Hand travel relative to hips, to judge arm swing amplitude.
    def hand_amp(side):
        vals = []
        for s in frames:
            h = s["lhand"] if side == "l" else s["rhand"]
            rel = h - s["hips"]
            vals.append(rel)
        xs = [v.x for v in vals]
        ys = [v.y for v in vals]
        zs = [v.z for v in vals]
        return {
            "x_range": round(max(xs) - min(xs), 3),
            "y_range": round(max(ys) - min(ys), 3),
            "z_range": round(max(zs) - min(zs), 3),
        }

    summary = {
        "id": clip["id"],
        "missing_bones": missing,
        "travel_m": round(travel.length, 3),
        "travel_yaw_deg": round(yaw_of(travel_n), 2),
        "hip_forward_yaw_deg": round(yaw_of(mean_hip_fwd), 2),
        "toe_yaw_deg": round(yaw_of(mean_toe), 2),
        "hip_forward_vs_travel_deg": round(ang(mean_hip_fwd, travel_n), 2),
        "toe_vs_travel_deg": round(ang(mean_toe, travel_n), 2),
        "toe_vs_hip_forward_deg": round(ang(mean_toe, mean_hip_fwd), 2),
        "dot_hip_forward_travel": round(mean_hip_fwd.dot(travel_n), 3),
        "dot_toe_travel": round(mean_toe.dot(travel_n), 3),
        "head_z_range": [round(min(s["head_z"] for s in frames), 3), round(max(s["head_z"] for s in frames), 3)],
        "hips_z_range": [round(min(s["hips_z"] for s in frames), 3), round(max(s["hips_z"] for s in frames), 3)],
        "left_plant": plant_path("l"),
        "right_plant": plant_path("r"),
        "left_hand_amp": hand_amp("l"),
        "right_hand_amp": hand_amp("r"),
        "per_frame_dirs": [
            {
                "f": s["f"],
                "hip_fwd_yaw": round(yaw_of(horiz(s["hip_forward"])), 1),
                "toe_yaw": round(yaw_of(s["toe_dir"]), 1) if s["toe_dir"].length > 1e-5 else None,
                "ltoe_z": round(s["ltoe"].z, 3),
                "rtoe_z": round(s["rtoe"].z, 3),
            }
            for s in frames
        ],
    }
    path = os.path.join(OUT, clip["id"] + "_direction.json")
    with open(path, "w", encoding="utf-8") as fh:
        json.dump(summary, fh, indent=2)
    print("DIR", clip["id"], json.dumps({k: summary[k] for k in summary if k not in ("per_frame_dirs", "left_plant", "right_plant")}))
    print("PLANT_L", clip["id"], summary["left_plant"]["consecutive_slip_m"], "frames", [p[0] for p in summary["left_plant"]["planted"]])
    print("PLANT_R", clip["id"], summary["right_plant"]["consecutive_slip_m"], "frames", [p[0] for p in summary["right_plant"]["planted"]])


def main():
    for clip in CLIPS:
        analyze(clip)
    print("ALL_DONE")


if __name__ == "__main__":
    main()
