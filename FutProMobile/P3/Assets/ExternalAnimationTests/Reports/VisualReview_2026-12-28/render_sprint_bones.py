import bpy
import json
import math
import os
from mathutils import Vector

OUT = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox\Assets\ExternalAnimationTests\Reports\VisualReview_2026-12-28\v5_sprint_bones"
os.makedirs(OUT, exist_ok=True)
FBX = r"C:\Users\rhuan\Desktop\futebol pro mobile\download\FBX\Run_sprint.fbx"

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

bpy.ops.mesh.primitive_plane_add(size=40.0, location=(0.0, 0.0, 0.0))
ground = bpy.context.active_object
ground.color = (0.18, 0.42, 0.16, 1.0)
for i in range(-10, 11):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(i * 0.5, 0.0, 0.002))
    line = bpy.context.active_object
    line.scale = (0.008, 10.0, 0.002)
    line.color = (0.12, 0.28, 0.10, 1.0)
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, i * 0.5, 0.002))
    line = bpy.context.active_object
    line.scale = (10.0, 0.008, 0.002)
    line.color = (0.12, 0.28, 0.10, 1.0)

bpy.ops.import_scene.fbx(filepath=FBX)
arm = [o for o in bpy.data.objects if o.type == "ARMATURE"][0]
arm.data.display_type = "STICK"
arm.show_in_front = True
action = arm.animation_data.action
start = int(round(action.frame_range[0]))
end = int(round(action.frame_range[1]))

# Build a visible stick mesh driven by bones so Workbench can render the pose.
stick_objs = []
for bone in arm.pose.bones:
    bpy.ops.mesh.primitive_cylinder_add(radius=0.018, depth=1.0, location=(0, 0, 0))
    cyl = bpy.context.active_object
    cyl.name = "stick_" + bone.name
    cyl.color = (0.85, 0.35, 0.22, 1.0)
    stick_objs.append((bone.name, cyl))
    bpy.ops.mesh.primitive_uv_sphere_add(radius=0.028, location=(0, 0, 0))
    sph = bpy.context.active_object
    sph.name = "joint_" + bone.name
    sph.color = (0.95, 0.82, 0.35, 1.0)
    stick_objs.append(("joint:" + bone.name, sph))

cam_data = bpy.data.cameras.new("Cam")
cam_data.lens = 45
cam = bpy.data.objects.new("Cam", cam_data)
scene.collection.objects.link(cam)
scene.camera = cam


def bone_world(name):
    pb = arm.pose.bones.get(name)
    if pb is None:
        return None
    return arm.matrix_world @ pb.head


def bone_tail(name):
    pb = arm.pose.bones.get(name)
    if pb is None:
        return None
    return arm.matrix_world @ pb.tail


def update_sticks():
    for name, obj in stick_objs:
        if name.startswith("joint:"):
            bname = name.split(":", 1)[1]
            head = bone_world(bname)
            if head is None:
                obj.hide_render = True
                continue
            obj.location = head
            obj.hide_render = False
            continue
        head = bone_world(name)
        tail = bone_tail(name)
        if head is None or tail is None:
            obj.hide_render = True
            continue
        direction = tail - head
        length = direction.length
        if length < 1e-5:
            obj.hide_render = True
            continue
        obj.hide_render = False
        obj.location = (head + tail) * 0.5
        obj.scale = (1.0, 1.0, length)
        obj.rotation_mode = "QUATERNION"
        obj.rotation_quaternion = direction.to_track_quat("Z", "Y")


def look_at(location, target):
    cam.location = location
    direction = target - location
    cam.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()


samples = []
for f in range(start, end + 1):
    scene.frame_set(f)
    bpy.context.view_layer.update()
    pelvis = bone_world("pelvis")
    head = bone_world("Head")
    lfoot = bone_world("foot_l")
    rfoot = bone_world("foot_r")
    ltoe = bone_world("ball_l")
    rtoe = bone_world("ball_r")
    samples.append({
        "f": f,
        "pelvis": [round(pelvis.x, 4), round(pelvis.y, 4), round(pelvis.z, 4)],
        "head": [round(head.x, 4), round(head.y, 4), round(head.z, 4)],
        "lfoot": [round(lfoot.x, 4), round(lfoot.y, 4), round(lfoot.z, 4)],
        "rfoot": [round(rfoot.x, 4), round(rfoot.y, 4), round(rfoot.z, 4)],
        "ltoe": [round(ltoe.x, 4), round(ltoe.y, 4), round(ltoe.z, 4)],
        "rtoe": [round(rtoe.x, 4), round(rtoe.y, 4), round(rtoe.z, 4)],
    })

# Follow cameras using pelvis travel.
for f in range(start, end + 1):
    scene.frame_set(f)
    bpy.context.view_layer.update()
    update_sticks()
    pelvis = bone_world("pelvis")
    head = bone_world("Head")
    target = Vector((pelvis.x, pelvis.y, max(0.85, pelvis.z)))
    # Side view from +X
    look_at(target + Vector((3.6, 0.0, 0.25)), target)
    scene.render.filepath = os.path.join(OUT, f"side_{f:03d}.png")
    bpy.ops.render.render(write_still=True)
    # Front-ish from -Y if character runs toward -Y; also render opposite.
    look_at(target + Vector((0.0, -3.6, 0.25)), target)
    scene.render.filepath = os.path.join(OUT, f"negy_{f:03d}.png")
    bpy.ops.render.render(write_still=True)
    look_at(target + Vector((0.0, 3.6, 0.25)), target)
    scene.render.filepath = os.path.join(OUT, f"posy_{f:03d}.png")
    bpy.ops.render.render(write_still=True)
    look_at(Vector((pelvis.x, pelvis.y, 0.38)) + Vector((1.4, -1.4, 0.0)), Vector((pelvis.x, pelvis.y, 0.08)))
    scene.render.filepath = os.path.join(OUT, f"feet_{f:03d}.png")
    bpy.ops.render.render(write_still=True)

# World-locked side for sliding.
mid = samples[len(samples) // 2]["pelvis"]
path_center = Vector((
    (samples[0]["pelvis"][0] + samples[-1]["pelvis"][0]) * 0.5,
    (samples[0]["pelvis"][1] + samples[-1]["pelvis"][1]) * 0.5,
    0.9,
))
for f in range(start, end + 1):
    scene.frame_set(f)
    bpy.context.view_layer.update()
    update_sticks()
    look_at(path_center + Vector((6.0, 0.0, 0.4)), path_center)
    scene.render.filepath = os.path.join(OUT, f"world_side_{f:03d}.png")
    bpy.ops.render.render(write_still=True)

report = {
    "frame_start": start,
    "frame_end": end,
    "action": action.name,
    "bones": [b.name for b in arm.pose.bones],
    "samples": samples,
}
with open(os.path.join(OUT, "sprint_bones.json"), "w", encoding="utf-8") as fh:
    json.dump(report, fh, indent=2)
print("SPRINT_BONES_DONE", start, end, "pelvis0", samples[0]["pelvis"], "pelvisN", samples[-1]["pelvis"])
