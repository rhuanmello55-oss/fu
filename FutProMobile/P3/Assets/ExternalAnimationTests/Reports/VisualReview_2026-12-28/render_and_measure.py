import bpy
import json
import math
import os
from mathutils import Vector, Matrix

OUT = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox\Assets\ExternalAnimationTests\Reports\VisualReview_2026-12-28"
os.makedirs(OUT, exist_ok=True)

CLIPS = [
    {
        "id": "01_jog_forward_diagonal",
        "label": "Jog Forward Diagonal",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Forward Diagonal.fbx",
        "mesh_fbx": None,
        "kind": "mixamo",
    },
    {
        "id": "02_run_sprint",
        "label": "Run/Sprint",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\FBX\Run_sprint.fbx",
        "mesh_fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\KinemIQ_Mannequin.fbx",
        "kind": "kinemiq",
    },
    {
        "id": "03_jog_strafe_right",
        "label": "Jog Strafe Right",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Strafe Right.fbx",
        "mesh_fbx": None,
        "kind": "mixamo",
    },
    {
        "id": "04_jog_backward_diagonal",
        "label": "Jog Backward Diagonal",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Backward Diagonal.fbx",
        "mesh_fbx": None,
        "kind": "mixamo",
    },
]

BONE_MAP = {
    "mixamo": {
        "hips": "mixamorig:Hips",
        "spine": "mixamorig:Spine",
        "spine2": "mixamorig:Spine2",
        "neck": "mixamorig:Neck",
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
        "l_shoulder": "mixamorig:LeftShoulder",
        "r_shoulder": "mixamorig:RightShoulder",
    },
    "kinemiq": {
        "hips": "pelvis",
        "spine": "spine_01",
        "spine2": "spine_03",
        "neck": "neck_01",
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
        "l_shoulder": "clavicle_l",
        "r_shoulder": "clavicle_r",
    },
}


def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x = 960
    scene.render.resolution_y = 720
    scene.render.fps = 30
    scene.render.image_settings.file_format = "PNG"
    scene.render.film_transparent = False
    world = bpy.data.worlds.new("World")
    scene.world = world
    world.use_nodes = True
    bg = world.node_tree.nodes["Background"]
    bg.inputs[0].default_value = (0.62, 0.72, 0.82, 1.0)
    bg.inputs[1].default_value = 1.0


def add_ground():
    bpy.ops.mesh.primitive_plane_add(size=40.0, location=(0.0, 0.0, 0.0))
    ground = bpy.context.active_object
    ground.name = "Ground"
    mat = bpy.data.materials.new("Grass")
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (0.18, 0.42, 0.16, 1.0)
    bsdf.inputs["Roughness"].default_value = 0.85
    ground.data.materials.append(mat)
    return ground


def add_lights():
    bpy.ops.object.light_add(type="SUN", location=(4, -6, 10))
    sun = bpy.context.active_object
    sun.data.energy = 4.0
    sun.rotation_euler = (math.radians(45), math.radians(15), math.radians(30))
    bpy.ops.object.light_add(type="AREA", location=(-4, 3, 5))
    fill = bpy.context.active_object
    fill.data.energy = 250.0
    fill.data.size = 6.0


def add_camera(name, location, look_at):
    cam_data = bpy.data.cameras.new(name)
    cam_data.lens = 50
    cam = bpy.data.objects.new(name, cam_data)
    bpy.context.scene.collection.objects.link(cam)
    cam.location = location
    direction = Vector(look_at) - Vector(location)
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
    return cam


def import_fbx(path):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=path, automatic_bone_orientation=False)
    return [o for o in bpy.data.objects if o not in before]


def find_armature(objects=None):
    objs = objects if objects is not None else bpy.data.objects
    for obj in objs:
        if obj.type == "ARMATURE":
            return obj
    return None


def apply_action_to_armature(arm, action):
    if arm.animation_data is None:
        arm.animation_data_create()
    arm.animation_data.action = action
    if hasattr(arm.animation_data, "action_slot") and action.slots:
        try:
            arm.animation_data.action_slot = action.slots[0]
        except Exception:
            pass


def bone_world(arm, name):
    pb = arm.pose.bones.get(name)
    if pb is None:
        return None
    return arm.matrix_world @ pb.head


def bone_tail_world(arm, name):
    pb = arm.pose.bones.get(name)
    if pb is None:
        return None
    return arm.matrix_world @ pb.tail


def vec3(v):
    return [round(float(v.x), 5), round(float(v.y), 5), round(float(v.z), 5)]


def angle_deg(a, b, c):
    ba = (a - b).normalized()
    bc = (c - b).normalized()
    dot = max(-1.0, min(1.0, ba.dot(bc)))
    return math.degrees(math.acos(dot))


def yaw_from_forward(forward):
    return math.degrees(math.atan2(forward.x, forward.y))


def character_basis(arm, bones):
    hips = bone_world(arm, bones["hips"])
    lhip = bone_world(arm, bones["l_upleg"])
    rhip = bone_world(arm, bones["r_upleg"])
    spine = bone_world(arm, bones["spine2"])
    right = (rhip - lhip).normalized()
    up = (spine - hips).normalized()
    forward = right.cross(up).normalized()
    return hips, forward, right, up


def setup_clip(clip):
    reset_scene()
    add_ground()
    add_lights()
    imported = import_fbx(clip["fbx"])
    arm = find_armature(imported)
    action = None
    if arm and arm.animation_data and arm.animation_data.action:
        action = arm.animation_data.action
    elif bpy.data.actions:
        action = bpy.data.actions[0]
        if arm:
            apply_action_to_armature(arm, action)

    if clip["mesh_fbx"]:
        mesh_objs = import_fbx(clip["mesh_fbx"])
        mesh_arm = find_armature(mesh_objs)
        if mesh_arm and action:
            apply_action_to_armature(mesh_arm, action)
        # Hide animation-only armature if present
        if arm and mesh_arm and arm != mesh_arm:
            arm.hide_render = True
            arm.hide_viewport = True
        arm = mesh_arm or arm

    # Hide Mixamo joint helper mesh if present
    for obj in bpy.data.objects:
        if obj.type == "MESH" and "Joint" in obj.name:
            obj.hide_render = True
            obj.hide_viewport = True
        if obj.type == "MESH" and obj.name != "Ground":
            mat = bpy.data.materials.new(obj.name + "_Mat")
            mat.use_nodes = True
            bsdf = mat.node_tree.nodes["Principled BSDF"]
            bsdf.inputs["Base Color"].default_value = (0.72, 0.38, 0.28, 1.0)
            bsdf.inputs["Roughness"].default_value = 0.45
            if obj.data.materials:
                obj.data.materials[0] = mat
            else:
                obj.data.materials.append(mat)

    frame_start = int(round(action.frame_range[0])) if action else 1
    frame_end = int(round(action.frame_range[1])) if action else 1
    return arm, action, frame_start, frame_end


def measure_clip(clip, arm, bones, frame_start, frame_end):
    scene = bpy.context.scene
    frames = []
    for f in range(frame_start, frame_end + 1):
        scene.frame_set(f)
        bpy.context.view_layer.update()
        hips, forward, right, up = character_basis(arm, bones)
        sample = {
            "frame": f,
            "hips": vec3(hips),
            "forward": vec3(forward),
            "right": vec3(right),
            "up": vec3(up),
            "yaw_deg": round(yaw_from_forward(forward), 2),
            "lean_forward_deg": round(math.degrees(math.asin(max(-1.0, min(1.0, forward.z)))), 2),
        }
        for key in [
            "head", "neck", "spine", "spine2",
            "l_foot", "l_toe", "r_foot", "r_toe",
            "l_leg", "r_leg", "l_upleg", "r_upleg",
            "l_hand", "r_hand", "l_arm", "r_arm", "l_fore", "r_fore",
        ]:
            pos = bone_world(arm, bones[key])
            sample[key] = vec3(pos) if pos is not None else None

        l_up = bone_world(arm, bones["l_upleg"])
        l_kn = bone_world(arm, bones["l_leg"])
        l_ft = bone_world(arm, bones["l_foot"])
        r_up = bone_world(arm, bones["r_upleg"])
        r_kn = bone_world(arm, bones["r_leg"])
        r_ft = bone_world(arm, bones["r_foot"])
        sample["l_knee_deg"] = round(angle_deg(l_up, l_kn, l_ft), 2)
        sample["r_knee_deg"] = round(angle_deg(r_up, r_kn, r_ft), 2)

        l_sh = bone_world(arm, bones["l_arm"])
        l_el = bone_world(arm, bones["l_fore"])
        l_ha = bone_world(arm, bones["l_hand"])
        r_sh = bone_world(arm, bones["r_arm"])
        r_el = bone_world(arm, bones["r_fore"])
        r_ha = bone_world(arm, bones["r_hand"])
        sample["l_elbow_deg"] = round(angle_deg(l_sh, l_el, l_ha), 2)
        sample["r_elbow_deg"] = round(angle_deg(r_sh, r_el, r_ha), 2)
        frames.append(sample)
    return frames


def summarize(clip, frames, fps=30.0):
    if len(frames) < 2:
        return {}
    hips0 = Vector(frames[0]["hips"])
    hipsN = Vector(frames[-1]["hips"])
    travel = hipsN - hips0
    travel_xy = Vector((travel.x, travel.y, 0.0))
    duration = (frames[-1]["frame"] - frames[0]["frame"]) / fps
    speed = travel_xy.length / duration if duration > 0 else 0.0

    def series(key, axis):
        return [fr[key][axis] for fr in frames if fr.get(key)]

    l_foot_z = series("l_foot", 2)
    r_foot_z = series("r_foot", 2)
    l_toe_z = series("l_toe", 2)
    r_toe_z = series("r_toe", 2)
    hips_z = series("hips", 2)

    min_contact = min(min(l_foot_z), min(r_foot_z), min(l_toe_z), min(r_toe_z))
    # Contact threshold: within 3.5 cm of the lowest observed sole/toe height.
    thresh = min_contact + 0.035

    def contact_slides(foot_key, toe_key):
        slides = []
        planted = []
        for i in range(1, len(frames)):
            prev = frames[i - 1]
            cur = frames[i]
            z = min(cur[foot_key][2], cur[toe_key][2])
            if z <= thresh:
                dx = cur[foot_key][0] - prev[foot_key][0]
                dy = cur[foot_key][1] - prev[foot_key][1]
                dist = math.sqrt(dx * dx + dy * dy)
                slides.append(dist * fps)
                planted.append(cur["frame"])
        return {
            "planted_frames": planted,
            "avg_slide_mps": round(sum(slides) / len(slides), 4) if slides else None,
            "max_slide_mps": round(max(slides), 4) if slides else None,
            "contact_ratio": round(len(planted) / max(1, len(frames) - 1), 3),
        }

    # In-place residual: subtract hips XY so we measure local foot motion vs body.
    def inplace_slides(foot_key, toe_key):
        slides = []
        for i in range(1, len(frames)):
            prev = frames[i - 1]
            cur = frames[i]
            z = min(cur[foot_key][2], cur[toe_key][2])
            if z <= thresh:
                # foot relative to hips
                prev_rel = Vector((prev[foot_key][0] - prev["hips"][0], prev[foot_key][1] - prev["hips"][1]))
                cur_rel = Vector((cur[foot_key][0] - cur["hips"][0], cur[foot_key][1] - cur["hips"][1]))
                slides.append((cur_rel - prev_rel).length * fps)
        return {
            "avg_rel_slide_mps": round(sum(slides) / len(slides), 4) if slides else None,
            "max_rel_slide_mps": round(max(slides), 4) if slides else None,
        }

    yaws = [fr["yaw_deg"] for fr in frames]
    leans = [fr["lean_forward_deg"] for fr in frames]
    travel_dir = None
    if travel_xy.length > 0.01:
        travel_dir = round(math.degrees(math.atan2(travel_xy.x, travel_xy.y)), 2)

    loop_hips = (Vector(frames[-1]["hips"]) - Vector(frames[0]["hips"])).length
    loop_lfoot = (Vector(frames[-1]["l_foot"]) - Vector(frames[0]["l_foot"])).length
    loop_rfoot = (Vector(frames[-1]["r_foot"]) - Vector(frames[0]["r_foot"])).length

    return {
        "duration_s": round(duration, 3),
        "frames": len(frames),
        "root_travel_m": [round(travel.x, 4), round(travel.y, 4), round(travel.z, 4)],
        "horizontal_travel_m": round(travel_xy.length, 4),
        "avg_speed_mps": round(speed, 3),
        "travel_yaw_deg": travel_dir,
        "mean_body_yaw_deg": round(sum(yaws) / len(yaws), 2),
        "yaw_range_deg": [round(min(yaws), 2), round(max(yaws), 2)],
        "mean_lean_deg": round(sum(leans) / len(leans), 2),
        "lean_range_deg": [round(min(leans), 2), round(max(leans), 2)],
        "hips_height_m": [round(min(hips_z), 4), round(max(hips_z), 4), round(sum(hips_z) / len(hips_z), 4)],
        "l_foot_z": [round(min(l_foot_z), 4), round(max(l_foot_z), 4)],
        "r_foot_z": [round(min(r_foot_z), 4), round(max(r_foot_z), 4)],
        "l_toe_z": [round(min(l_toe_z), 4), round(max(l_toe_z), 4)],
        "r_toe_z": [round(min(r_toe_z), 4), round(max(r_toe_z), 4)],
        "lowest_contact_z": round(min_contact, 4),
        "contact_threshold_z": round(thresh, 4),
        "left_contact_world": contact_slides("l_foot", "l_toe"),
        "right_contact_world": contact_slides("r_foot", "r_toe"),
        "left_contact_inplace": inplace_slides("l_foot", "l_toe"),
        "right_contact_inplace": inplace_slides("r_foot", "r_toe"),
        "loop_delta_hips_m": round(loop_hips, 4),
        "loop_delta_lfoot_m": round(loop_lfoot, 4),
        "loop_delta_rfoot_m": round(loop_rfoot, 4),
        "knee_range_l": [round(min(fr["l_knee_deg"] for fr in frames), 1), round(max(fr["l_knee_deg"] for fr in frames), 1)],
        "knee_range_r": [round(min(fr["r_knee_deg"] for fr in frames), 1), round(max(fr["r_knee_deg"] for fr in frames), 1)],
        "elbow_range_l": [round(min(fr["l_elbow_deg"] for fr in frames), 1), round(max(fr["l_elbow_deg"] for fr in frames), 1)],
        "elbow_range_r": [round(min(fr["r_elbow_deg"] for fr in frames), 1), round(max(fr["r_elbow_deg"] for fr in frames), 1)],
    }


def look_at_character(arm, bones):
    scene = bpy.context.scene
    scene.frame_set(scene.frame_start)
    bpy.context.view_layer.update()
    hips = bone_world(arm, bones["hips"])
    return hips


def render_views(clip, arm, bones, frame_start, frame_end):
    scene = bpy.context.scene
    clip_dir = os.path.join(OUT, clip["id"])
    os.makedirs(clip_dir, exist_ok=True)

    # Sample every frame for GIFs/contact, plus dedicated views.
    frames = list(range(frame_start, frame_end + 1))
    # Determine a stable camera target from mid-clip hips, ignoring large root travel by using per-frame follow.
    views = {
        "front": Vector((0.0, -3.4, 1.15)),
        "side": Vector((3.4, 0.0, 1.15)),
        "threeq": Vector((2.5, -2.5, 1.35)),
        "back": Vector((0.0, 3.4, 1.15)),
        "feet": Vector((1.6, -1.6, 0.45)),
    }

    cams = {}
    for name, offset in views.items():
        cams[name] = add_camera("Cam_" + name, offset, (0, 0, 1))

    # Also a top camera
    top_data = bpy.data.cameras.new("Cam_top")
    top_data.lens = 50
    top = bpy.data.objects.new("Cam_top", top_data)
    scene.collection.objects.link(top)
    cams["top"] = top

    rendered = []
    # Render all frames for side/front/threeq; extra views on key frames.
    key_frames = sorted(set([
        frame_start,
        frame_start + (frame_end - frame_start) // 4,
        frame_start + (frame_end - frame_start) // 2,
        frame_start + 3 * (frame_end - frame_start) // 4,
        frame_end,
    ]))

    for f in frames:
        scene.frame_set(f)
        bpy.context.view_layer.update()
        hips, forward, right, up = character_basis(arm, bones)
        target = Vector((hips.x, hips.y, 0.95))
        # Cameras follow the character so root motion does not leave frame.
        cams["front"].location = target + (-forward * 3.5) + Vector((0, 0, 0.25))
        cams["side"].location = target + (right * 3.5) + Vector((0, 0, 0.25))
        cams["threeq"].location = target + ((-forward + right).normalized() * 3.6) + Vector((0, 0, 0.4))
        cams["back"].location = target + (forward * 3.5) + Vector((0, 0, 0.25))
        cams["feet"].location = target + ((-forward + right).normalized() * 1.8) + Vector((0, 0, -0.45))
        cams["top"].location = Vector((hips.x, hips.y, 5.2))
        for name, cam in cams.items():
            if name == "top":
                cam.rotation_euler = (0.0, 0.0, math.atan2(forward.x, forward.y))
                # Point down
                cam.rotation_euler = (0.0, 0.0, 0.0)
                direction = Vector((hips.x, hips.y, 0.9)) - cam.location
                cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
            else:
                look = target if name != "feet" else Vector((hips.x, hips.y, 0.18))
                direction = look - cam.location
                cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()

        to_render = ["front", "side", "threeq"]
        if f in key_frames:
            to_render += ["back", "feet", "top"]
        for name in to_render:
            scene.camera = cams[name]
            path = os.path.join(clip_dir, f"{name}_{f:03d}.png")
            scene.render.filepath = path
            bpy.ops.render.render(write_still=True)
            rendered.append(path)
    return rendered, key_frames


def make_contact_sheets():
    # Use Blender to composite simple contact sheets per clip/view.
    pass


def main():
    all_reports = []
    for clip in CLIPS:
        arm, action, frame_start, frame_end = setup_clip(clip)
        bones = BONE_MAP[clip["kind"]]
        missing = [k for k, v in bones.items() if arm.pose.bones.get(v) is None]
        frames = measure_clip(clip, arm, bones, frame_start, frame_end)
        summary = summarize(clip, frames)
        rendered, key_frames = render_views(clip, arm, bones, frame_start, frame_end)
        report = {
            "id": clip["id"],
            "label": clip["label"],
            "fbx": clip["fbx"],
            "kind": clip["kind"],
            "action": action.name if action else None,
            "frame_start": frame_start,
            "frame_end": frame_end,
            "missing_bones": missing,
            "summary": summary,
            "frames": frames,
            "rendered_count": len(rendered),
            "key_frames": key_frames,
        }
        with open(os.path.join(OUT, clip["id"] + "_metrics.json"), "w", encoding="utf-8") as fh:
            json.dump(report, fh, indent=2)
        all_reports.append({k: report[k] for k in report if k != "frames"})
        print("DONE", clip["id"], "frames", frame_start, frame_end, "rendered", len(rendered))

    with open(os.path.join(OUT, "summary.json"), "w", encoding="utf-8") as fh:
        json.dump(all_reports, fh, indent=2)
    print("ALL_DONE")


if __name__ == "__main__":
    main()
