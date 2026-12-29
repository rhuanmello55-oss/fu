import bpy
import math
import os
from mathutils import Vector

OUT = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox\Assets\ExternalAnimationTests\Reports\VisualReview_2026-12-28\v2"
os.makedirs(OUT, exist_ok=True)

CLIPS = [
    {
        "id": "01_jog_forward_diagonal",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Forward Diagonal.fbx",
        "mesh_fbx": None,
        "hips": "mixamorig:Hips",
        "l_upleg": "mixamorig:LeftUpLeg",
        "r_upleg": "mixamorig:RightUpLeg",
        "spine": "mixamorig:Spine2",
    },
    {
        "id": "02_run_sprint",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\FBX\Run_sprint.fbx",
        "mesh_fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\KinemIQ_Mannequin.fbx",
        "hips": "pelvis",
        "l_upleg": "thigh_l",
        "r_upleg": "thigh_r",
        "spine": "spine_03",
    },
    {
        "id": "03_jog_strafe_right",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Strafe Right.fbx",
        "mesh_fbx": None,
        "hips": "mixamorig:Hips",
        "l_upleg": "mixamorig:LeftUpLeg",
        "r_upleg": "mixamorig:RightUpLeg",
        "spine": "mixamorig:Spine2",
    },
    {
        "id": "04_jog_backward_diagonal",
        "fbx": r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Backward Diagonal.fbx",
        "mesh_fbx": None,
        "hips": "mixamorig:Hips",
        "l_upleg": "mixamorig:LeftUpLeg",
        "r_upleg": "mixamorig:RightUpLeg",
        "spine": "mixamorig:Spine2",
    },
]


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.display.shading.light = "STUDIO"
    scene.display.shading.color_type = "MATERIAL"
    scene.render.resolution_x = 900
    scene.render.resolution_y = 900
    scene.render.fps = 30
    scene.render.image_settings.file_format = "PNG"
    world = bpy.data.worlds.new("World")
    scene.world = world
    world.color = (0.55, 0.62, 0.70)


def add_ground():
    bpy.ops.mesh.primitive_plane_add(size=60.0, location=(0.0, 0.0, 0.0))
    ground = bpy.context.active_object
    mat = bpy.data.materials.new("Grass")
    mat.diffuse_color = (0.22, 0.48, 0.20, 1.0)
    ground.data.materials.append(mat)


def add_light():
    bpy.ops.object.light_add(type="SUN", location=(5, -4, 9))
    sun = bpy.context.active_object
    sun.data.energy = 3.0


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
    pb = arm.pose.bones[name]
    return arm.matrix_world @ pb.head


def basis(arm, clip):
    hips = bone_world(arm, clip["hips"])
    lhip = bone_world(arm, clip["l_upleg"])
    rhip = bone_world(arm, clip["r_upleg"])
    spine = bone_world(arm, clip["spine"])
    right = (rhip - lhip)
    if right.length < 1e-6:
        right = Vector((1, 0, 0))
    else:
        right.normalize()
    up = (spine - hips)
    if up.length < 1e-6:
        up = Vector((0, 0, 1))
    else:
        up.normalize()
    forward = right.cross(up)
    if forward.length < 1e-6:
        forward = Vector((0, -1, 0))
    else:
        forward.normalize()
    return hips, forward, right, up


def setup(clip):
    reset()
    add_ground()
    add_light()
    cam = add_camera()
    imported = import_fbx(clip["fbx"])
    arm = find_armature(imported)
    action = arm.animation_data.action if arm.animation_data else None

    if clip["mesh_fbx"]:
        mesh_objs = import_fbx(clip["mesh_fbx"])
        mesh_arm = find_armature(mesh_objs)
        # Bind mannequin meshes to the animated armature with matching bone names.
        for obj in mesh_objs:
            if obj.type == "MESH":
                obj.parent = arm
                for mod in obj.modifiers:
                    if mod.type == "ARMATURE":
                        mod.object = arm
            elif obj.type == "ARMATURE":
                obj.hide_render = True
                obj.hide_viewport = True
            elif obj.type == "EMPTY":
                obj.hide_render = True

    for obj in bpy.data.objects:
        if obj.type == "MESH" and "Joint" in obj.name:
            obj.hide_render = True
            obj.hide_viewport = True

    start = int(round(action.frame_range[0]))
    end = int(round(action.frame_range[1]))
    bpy.context.scene.frame_start = start
    bpy.context.scene.frame_end = end
    return arm, cam, start, end


def place_camera(cam, hips, forward, right, view):
    target = Vector((hips.x, hips.y, 0.95))
    if view == "front":
        cam.location = target + (-forward * 3.3) + Vector((0, 0, 0.2))
        look = target
    elif view == "side":
        cam.location = target + (right * 3.3) + Vector((0, 0, 0.2))
        look = target
    elif view == "threeq":
        cam.location = target + ((-forward + right).normalized() * 3.4) + Vector((0, 0, 0.35))
        look = target
    elif view == "back":
        cam.location = target + (forward * 3.3) + Vector((0, 0, 0.2))
        look = target
    elif view == "feet":
        cam.location = target + ((-forward * 0.4 + right).normalized() * 1.7) + Vector((0, 0, -0.55))
        look = Vector((hips.x, hips.y, 0.12))
    elif view == "top":
        cam.location = Vector((hips.x, hips.y, 4.6))
        look = Vector((hips.x, hips.y, 0.9))
    else:
        cam.location = target + Vector((2.4, -2.4, 1.3))
        look = target
    direction = look - cam.location
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()


def render_clip(clip):
    arm, cam, start, end = setup(clip)
    scene = bpy.context.scene
    clip_dir = os.path.join(OUT, clip["id"])
    os.makedirs(clip_dir, exist_ok=True)
    key = sorted(set([start, start + (end - start) // 4, start + (end - start) // 2, start + 3 * (end - start) // 4, end]))
    count = 0
    for f in range(start, end + 1):
        scene.frame_set(f)
        bpy.context.view_layer.update()
        hips, forward, right, up = basis(arm, clip)
        views = ["front", "side", "threeq"]
        if f in key:
            views += ["back", "feet", "top"]
        for view in views:
            place_camera(cam, hips, forward, right, view)
            scene.render.filepath = os.path.join(clip_dir, f"{view}_{f:03d}.png")
            bpy.ops.render.render(write_still=True)
            count += 1
    print("RENDERED", clip["id"], start, end, count)


def main():
    for clip in CLIPS:
        render_clip(clip)
    print("ALL_DONE")


if __name__ == "__main__":
    main()
