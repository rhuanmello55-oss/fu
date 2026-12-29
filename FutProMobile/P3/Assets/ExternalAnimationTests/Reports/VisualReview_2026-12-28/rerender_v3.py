import bpy
import os
from mathutils import Vector

OUT = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox\Assets\ExternalAnimationTests\Reports\VisualReview_2026-12-28\v3"
os.makedirs(OUT, exist_ok=True)

CLIPS = [
    {
        "id": "01_jog_forward_diagonal",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Forward Diagonal.fbx",
        "mode": "mixamo",
        "hips": "mixamorig:Hips",
        "l_upleg": "mixamorig:LeftUpLeg",
        "r_upleg": "mixamorig:RightUpLeg",
        "spine": "mixamorig:Spine2",
        "head": "mixamorig:Head",
    },
    {
        "id": "02_run_sprint",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\FBX\Run_sprint.fbx",
        "mesh_fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\KinemIQ_Mannequin.fbx",
        "mode": "kinemiq",
        "hips": "pelvis",
        "l_upleg": "thigh_l",
        "r_upleg": "thigh_r",
        "spine": "spine_03",
        "head": "Head",
    },
    {
        "id": "03_jog_strafe_right",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Strafe Right.fbx",
        "mode": "mixamo",
        "hips": "mixamorig:Hips",
        "l_upleg": "mixamorig:LeftUpLeg",
        "r_upleg": "mixamorig:RightUpLeg",
        "spine": "mixamorig:Spine2",
        "head": "mixamorig:Head",
    },
    {
        "id": "04_jog_backward_diagonal",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Backward Diagonal.fbx",
        "mode": "mixamo",
        "hips": "mixamorig:Hips",
        "l_upleg": "mixamorig:LeftUpLeg",
        "r_upleg": "mixamorig:RightUpLeg",
        "spine": "mixamorig:Spine2",
        "head": "mixamorig:Head",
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
    world.color = (0.58, 0.64, 0.72)


def add_ground():
    bpy.ops.mesh.primitive_plane_add(size=80.0, location=(0.0, 0.0, 0.0))
    ground = bpy.context.active_object
    ground.color = (0.20, 0.46, 0.18, 1.0)


def add_camera():
    cam_data = bpy.data.cameras.new("Cam")
    cam_data.lens = 50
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
    pb = arm.pose.bones[name]
    return arm.matrix_world @ pb.head


def basis(arm, clip):
    hips = bone_world(arm, clip["hips"])
    lhip = bone_world(arm, clip["l_upleg"])
    rhip = bone_world(arm, clip["r_upleg"])
    spine = bone_world(arm, clip["spine"])
    head = bone_world(arm, clip["head"])
    right = (rhip - lhip).normalized()
    up = (spine - hips).normalized()
    forward = right.cross(up).normalized()
    return hips, forward, right, up, head


def setup(clip):
    reset()
    add_ground()
    cam = add_camera()
    if clip["mode"] == "mixamo":
        imported = import_fbx(clip["fbx"])
        arm = find_armature(imported)
        for obj in imported:
            if obj.type == "MESH":
                obj.color = (0.78, 0.42, 0.32, 1.0)
        action = arm.animation_data.action
    else:
        anim_objs = import_fbx(clip["fbx"])
        anim_arm = find_armature(anim_objs)
        action = anim_arm.animation_data.action
        mesh_objs = import_fbx(clip["mesh_fbx"])
        arm = find_armature(mesh_objs)
        if arm.animation_data is None:
            arm.animation_data_create()
        arm.animation_data.action = action
        if hasattr(arm.animation_data, "action_slot") and getattr(action, "slots", None):
            try:
                arm.animation_data.action_slot = action.slots[0]
            except Exception as exc:
                print("slot assign failed", exc)
        anim_arm.hide_render = True
        anim_arm.hide_viewport = True
        for obj in mesh_objs:
            if obj.type == "MESH":
                obj.color = (0.55, 0.58, 0.62, 1.0)
            if obj.type == "EMPTY":
                obj.hide_render = True
    start = int(round(action.frame_range[0]))
    end = int(round(action.frame_range[1]))
    return arm, cam, start, end


def place_camera(cam, hips, forward, right, head, view):
    target = Vector((hips.x, hips.y, max(0.9, hips.z)))
    if view == "front":
        cam.location = target + (-forward * 3.6) + Vector((0, 0, 0.15))
        look = target
    elif view == "side":
        cam.location = target + (right * 3.6) + Vector((0, 0, 0.15))
        look = target
    elif view == "threeq":
        cam.location = target + ((-forward + right).normalized() * 3.7) + Vector((0, 0, 0.3))
        look = target
    elif view == "back":
        cam.location = target + (forward * 3.6) + Vector((0, 0, 0.15))
        look = target
    elif view == "feet":
        cam.location = Vector((hips.x, hips.y, 0.35)) + ((-forward + right).normalized() * 1.55)
        look = Vector((hips.x, hips.y, 0.08))
    elif view == "top":
        cam.location = Vector((hips.x, hips.y, 5.0))
        look = Vector((hips.x, hips.y, 0.8))
    else:
        cam.location = target + Vector((2.5, -2.5, 1.2))
        look = target
    direction = look - cam.location
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()


def render_clip(clip):
    arm, cam, start, end = setup(clip)
    scene = bpy.context.scene
    clip_dir = os.path.join(OUT, clip["id"])
    os.makedirs(clip_dir, exist_ok=True)
    key = sorted(set([
        start,
        start + (end - start) // 4,
        start + (end - start) // 2,
        start + 3 * (end - start) // 4,
        end,
    ]))
    count = 0
    for f in range(start, end + 1):
        scene.frame_set(f)
        bpy.context.view_layer.update()
        hips, forward, right, up, head = basis(arm, clip)
        views = ["front", "side", "threeq"]
        if f in key:
            views += ["back", "feet", "top"]
        for view in views:
            place_camera(cam, hips, forward, right, head, view)
            scene.render.filepath = os.path.join(clip_dir, f"{view}_{f:03d}.png")
            bpy.ops.render.render(write_still=True)
            count += 1
        print(clip["id"], "frame", f, "hips", tuple(round(v, 3) for v in hips), "head", tuple(round(v, 3) for v in head))
    print("RENDERED", clip["id"], start, end, count)


def main():
    for clip in CLIPS:
        render_clip(clip)
    print("ALL_DONE")


if __name__ == "__main__":
    main()
