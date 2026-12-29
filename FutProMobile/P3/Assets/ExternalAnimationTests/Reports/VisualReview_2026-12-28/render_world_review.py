import bpy
import json
import math
import os
from mathutils import Vector

OUT = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox\Assets\ExternalAnimationTests\Reports\VisualReview_2026-12-28\v4_world"
os.makedirs(OUT, exist_ok=True)

CLIPS = [
    {
        "id": "01_jog_forward_diagonal",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Forward Diagonal.fbx",
        "hips": "mixamorig:Hips",
        "spine": "mixamorig:Spine2",
        "head": "mixamorig:Head",
        "neck": "mixamorig:Neck",
        "l_upleg": "mixamorig:LeftUpLeg",
        "r_upleg": "mixamorig:RightUpLeg",
        "l_shoulder": "mixamorig:LeftArm",
        "r_shoulder": "mixamorig:RightArm",
        "l_foot": "mixamorig:LeftFoot",
        "r_foot": "mixamorig:RightFoot",
        "l_toe": "mixamorig:LeftToeBase",
        "r_toe": "mixamorig:RightToeBase",
        "l_hand": "mixamorig:LeftHand",
        "r_hand": "mixamorig:RightHand",
    },
    {
        "id": "02_run_sprint",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\FBX\Run_sprint.fbx",
        "mesh_fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\KinemIQ_Mannequin.fbx",
        "hips": "pelvis",
        "spine": "spine_03",
        "head": "Head",
        "neck": "neck_01",
        "l_upleg": "thigh_l",
        "r_upleg": "thigh_r",
        "l_shoulder": "upperarm_l",
        "r_shoulder": "upperarm_r",
        "l_foot": "foot_l",
        "r_foot": "foot_r",
        "l_toe": "ball_l",
        "r_toe": "ball_r",
        "l_hand": "hand_l",
        "r_hand": "hand_r",
    },
    {
        "id": "03_jog_strafe_right",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Strafe Right.fbx",
        "hips": "mixamorig:Hips",
        "spine": "mixamorig:Spine2",
        "head": "mixamorig:Head",
        "neck": "mixamorig:Neck",
        "l_upleg": "mixamorig:LeftUpLeg",
        "r_upleg": "mixamorig:RightUpLeg",
        "l_shoulder": "mixamorig:LeftArm",
        "r_shoulder": "mixamorig:RightArm",
        "l_foot": "mixamorig:LeftFoot",
        "r_foot": "mixamorig:RightFoot",
        "l_toe": "mixamorig:LeftToeBase",
        "r_toe": "mixamorig:RightToeBase",
        "l_hand": "mixamorig:LeftHand",
        "r_hand": "mixamorig:RightHand",
    },
    {
        "id": "04_jog_backward_diagonal",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Backward Diagonal.fbx",
        "hips": "mixamorig:Hips",
        "spine": "mixamorig:Spine2",
        "head": "mixamorig:Head",
        "neck": "mixamorig:Neck",
        "l_upleg": "mixamorig:LeftUpLeg",
        "r_upleg": "mixamorig:RightUpLeg",
        "l_shoulder": "mixamorig:LeftArm",
        "r_shoulder": "mixamorig:RightArm",
        "l_foot": "mixamorig:LeftFoot",
        "r_foot": "mixamorig:RightFoot",
        "l_toe": "mixamorig:LeftToeBase",
        "r_toe": "mixamorig:RightToeBase",
        "l_hand": "mixamorig:LeftHand",
        "r_hand": "mixamorig:RightHand",
    },
]


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.display.shading.light = "STUDIO"
    scene.display.shading.color_type = "OBJECT"
    scene.render.resolution_x = 960
    scene.render.resolution_y = 960
    scene.render.fps = 30
    scene.render.image_settings.file_format = "PNG"
    world = bpy.data.worlds.new("World")
    scene.world = world
    world.color = (0.62, 0.68, 0.74)


def add_ground():
    bpy.ops.mesh.primitive_plane_add(size=40.0, location=(0.0, 0.0, 0.0))
    ground = bpy.context.active_object
    ground.color = (0.18, 0.42, 0.16, 1.0)
    # 0.5 m grid lines via thin cubes
    for i in range(-8, 9):
        bpy.ops.mesh.primitive_cube_add(size=1.0, location=(i * 0.5, 0.0, 0.002))
        line = bpy.context.active_object
        line.scale = (0.008, 8.0, 0.002)
        line.color = (0.12, 0.28, 0.10, 1.0)
        bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, i * 0.5, 0.002))
        line = bpy.context.active_object
        line.scale = (8.0, 0.008, 0.002)
        line.color = (0.12, 0.28, 0.10, 1.0)


def add_camera():
    cam_data = bpy.data.cameras.new("Cam")
    cam_data.lens = 45
    cam = bpy.data.objects.new("Cam", cam_data)
    bpy.context.scene.collection.objects.link(cam)
    bpy.context.scene.camera = cam
    return cam


def import_fbx(path):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=path)
    return [o for o in bpy.data.objects if o not in before]


def find_armature(objs):
    for obj in objs:
        if obj.type == "ARMATURE":
            return obj
    return None


def bone_world(arm, name):
    pb = arm.pose.bones.get(name)
    if pb is None:
        return None
    return arm.matrix_world @ pb.head


def horiz(v):
    return Vector((v.x, v.y, 0.0))


def yaw_of(v):
    return math.degrees(math.atan2(v.x, v.y))


def assign_action(dst_arm, src_arm, action):
    if dst_arm.animation_data is None:
        dst_arm.animation_data_create()
    dst_arm.animation_data.action = action
    if hasattr(dst_arm.animation_data, "action_slot") and getattr(action, "slots", None):
        try:
            dst_arm.animation_data.action_slot = action.slots[0]
        except Exception as exc:
            print("slot assign failed", exc)
    # Fallback local copy if names match.
    missing = []
    for pb in dst_arm.pose.bones:
        src = src_arm.pose.bones.get(pb.name)
        if src is None:
            missing.append(pb.name)
    return missing


def setup(clip):
    reset()
    add_ground()
    cam = add_camera()
    imported = import_fbx(clip["fbx"])
    src_arm = find_armature(imported)
    action = src_arm.animation_data.action
    meshes = [o for o in imported if o.type == "MESH"]
    info = {
        "src_objects": [(o.name, o.type) for o in imported],
        "src_mesh_count": len(meshes),
        "bone_count": len(src_arm.pose.bones),
        "action": action.name if action else None,
        "frame_range": list(action.frame_range) if action else None,
    }
    arm = src_arm
    if clip.get("mesh_fbx") and not meshes:
        mesh_objs = import_fbx(clip["mesh_fbx"])
        mesh_arm = find_armature(mesh_objs)
        missing = assign_action(mesh_arm, src_arm, action)
        info["retarget_missing"] = missing
        src_arm.hide_render = True
        src_arm.hide_viewport = True
        arm = mesh_arm
        for obj in mesh_objs:
            if obj.type == "MESH":
                obj.color = (0.55, 0.58, 0.62, 1.0)
            if obj.type == "EMPTY":
                obj.hide_render = True
    else:
        for obj in imported:
            if obj.type == "MESH":
                obj.color = (0.78, 0.42, 0.32, 1.0)
    start = int(round(action.frame_range[0]))
    end = int(round(action.frame_range[1]))
    return arm, src_arm, cam, start, end, info


def facing_vectors(arm, clip):
    hips = bone_world(arm, clip["hips"])
    spine = bone_world(arm, clip["spine"])
    head = bone_world(arm, clip["head"])
    lhip = bone_world(arm, clip["l_upleg"])
    rhip = bone_world(arm, clip["r_upleg"])
    lsh = bone_world(arm, clip["l_shoulder"])
    rsh = bone_world(arm, clip["r_shoulder"])
    hip_right = (rhip - lhip).normalized()
    hip_up = (spine - hips).normalized()
    hip_fwd_a = hip_right.cross(hip_up).normalized()
    hip_fwd_b = hip_up.cross(hip_right).normalized()
    sh_right = (rsh - lsh).normalized()
    sh_up = (head - hips).normalized()
    sh_fwd_a = sh_right.cross(sh_up).normalized()
    sh_fwd_b = sh_up.cross(sh_right).normalized()
    return {
        "hips": hips,
        "head": head,
        "hip_fwd_a": hip_fwd_a,
        "hip_fwd_b": hip_fwd_b,
        "sh_fwd_a": sh_fwd_a,
        "sh_fwd_b": sh_fwd_b,
        "hip_right": hip_right,
    }


def look_at(cam, location, target):
    cam.location = location
    direction = target - location
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()


def render_clip(clip):
    arm, src_arm, cam, start, end, info = setup(clip)
    scene = bpy.context.scene
    clip_dir = os.path.join(OUT, clip["id"])
    os.makedirs(clip_dir, exist_ok=True)

    samples = []
    for f in range(start, end + 1):
        scene.frame_set(f)
        bpy.context.view_layer.update()
        fv = facing_vectors(arm, clip)
        ltoe = bone_world(arm, clip["l_toe"])
        rtoe = bone_world(arm, clip["r_toe"])
        lfoot = bone_world(arm, clip["l_foot"])
        rfoot = bone_world(arm, clip["r_foot"])
        samples.append({
            "f": f,
            "hips": fv["hips"],
            "head": fv["head"],
            "hip_fwd_a": fv["hip_fwd_a"],
            "hip_fwd_b": fv["hip_fwd_b"],
            "sh_fwd_a": fv["sh_fwd_a"],
            "sh_fwd_b": fv["sh_fwd_b"],
            "ltoe": ltoe,
            "rtoe": rtoe,
            "lfoot": lfoot,
            "rfoot": rfoot,
        })

    travel = horiz(samples[-1]["hips"] - samples[0]["hips"])
    travel_n = travel.normalized()
    mid = samples[len(samples) // 2]["hips"]
    start_hips = samples[0]["hips"]
    end_hips = samples[-1]["hips"]
    path_center = (start_hips + end_hips) * 0.5

    def mean_dir(key):
        acc = Vector((0, 0, 0))
        for s in samples:
            acc += horiz(s[key])
        if acc.length < 1e-6:
            return Vector((0, 1, 0))
        return acc.normalized()

    dirs = {k: mean_dir(k) for k in ("hip_fwd_a", "hip_fwd_b", "sh_fwd_a", "sh_fwd_b")}
    dots = {k: round(dirs[k].dot(travel_n), 3) for k in dirs}

    # Choose the shoulder-based facing that best matches a plausible chest.
    # We still render both world views; report all dots.
    side = Vector((-travel_n.y, travel_n.x, 0.0))
    target = Vector((path_center.x, path_center.y, 0.95))

    views = {
        "world_side": path_center + side * 5.2 + Vector((0, 0, 1.3)),
        "world_behind": path_center - travel_n * 5.4 + Vector((0, 0, 1.4)),
        "world_front": path_center + travel_n * 5.4 + Vector((0, 0, 1.4)),
        "world_top": Vector((path_center.x, path_center.y, 7.5)),
    }

    key_frames = sorted(set([
        start,
        start + (end - start) // 4,
        start + max(1, (end - start) // 3),
        start + (end - start) // 2,
        start + 2 * (end - start) // 3,
        start + 3 * (end - start) // 4,
        end,
    ]))

    for f in key_frames:
        scene.frame_set(f)
        bpy.context.view_layer.update()
        hips = bone_world(arm, clip["hips"])
        for name, loc in views.items():
            look_target = Vector((path_center.x, path_center.y, 0.9))
            if name == "world_top":
                look_target = Vector((path_center.x, path_center.y, 0.0))
            look_at(cam, loc if name != "world_top" else Vector((path_center.x, path_center.y, 7.5)), look_target)
            scene.render.filepath = os.path.join(clip_dir, f"{name}_{f:03d}.png")
            bpy.ops.render.render(write_still=True)

        # Follow cam for pose, using shoulder facing candidate A.
        fv = facing_vectors(arm, clip)
        follow_fwd = fv["sh_fwd_a"]
        follow_right = fv["hip_right"]
        follow_target = Vector((hips.x, hips.y, max(0.85, hips.z)))
        look_at(cam, follow_target + (-follow_fwd * 3.4) + Vector((0, 0, 0.2)), follow_target)
        scene.render.filepath = os.path.join(clip_dir, f"follow_frontA_{f:03d}.png")
        bpy.ops.render.render(write_still=True)
        look_at(cam, follow_target + (follow_right * 3.4) + Vector((0, 0, 0.2)), follow_target)
        scene.render.filepath = os.path.join(clip_dir, f"follow_side_{f:03d}.png")
        bpy.ops.render.render(write_still=True)
        look_at(
            cam,
            Vector((hips.x, hips.y, 0.42)) + ((-follow_fwd + follow_right).normalized() * 1.7),
            Vector((hips.x, hips.y, 0.06)),
        )
        scene.render.filepath = os.path.join(clip_dir, f"follow_feet_{f:03d}.png")
        bpy.ops.render.render(write_still=True)

    # Extra dense world-side frames for sliding judgment.
    for f in range(start, end + 1):
        scene.frame_set(f)
        bpy.context.view_layer.update()
        look_at(cam, path_center + side * 5.2 + Vector((0, 0, 1.3)), Vector((path_center.x, path_center.y, 0.9)))
        scene.render.filepath = os.path.join(clip_dir, f"slide_side_{f:03d}.png")
        bpy.ops.render.render(write_still=True)

    report = {
        "id": clip["id"],
        "info": info,
        "start": start,
        "end": end,
        "travel": [round(travel.x, 3), round(travel.y, 3), round(travel.length, 3)],
        "travel_yaw": round(yaw_of(travel_n), 2),
        "facing_dots_vs_travel": dots,
        "facing_yaws": {k: round(yaw_of(dirs[k]), 2) for k in dirs},
        "hips_z": [round(min(s["hips"].z for s in samples), 3), round(max(s["hips"].z for s in samples), 3)],
        "per_frame": [
            {
                "f": s["f"],
                "hips": [round(s["hips"].x, 3), round(s["hips"].y, 3), round(s["hips"].z, 3)],
                "ltoe_z": round(s["ltoe"].z, 3),
                "rtoe_z": round(s["rtoe"].z, 3),
                "lfoot": [round(s["lfoot"].x, 3), round(s["lfoot"].y, 3), round(s["lfoot"].z, 3)],
                "rfoot": [round(s["rfoot"].x, 3), round(s["rfoot"].y, 3), round(s["rfoot"].z, 3)],
                "sh_fwd_a_yaw": round(yaw_of(horiz(s["sh_fwd_a"])), 1),
                "sh_fwd_b_yaw": round(yaw_of(horiz(s["sh_fwd_b"])), 1),
            }
            for s in samples
        ],
    }
    with open(os.path.join(OUT, clip["id"] + "_world.json"), "w", encoding="utf-8") as fh:
        json.dump(report, fh, indent=2)
    print("WORLD", clip["id"], json.dumps({k: report[k] for k in report if k != "per_frame"}))


def main():
    for clip in CLIPS:
        render_clip(clip)
    print("ALL_DONE")


if __name__ == "__main__":
    main()
