import bpy
import os
from mathutils import Vector

OUT = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox\Assets\ExternalAnimationTests\Reports\VisualReview_2026-12-28\v3\02_run_sprint"
os.makedirs(OUT, exist_ok=True)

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

bpy.ops.mesh.primitive_plane_add(size=80.0, location=(0.0, 0.0, 0.0))
ground = bpy.context.active_object
ground.color = (0.20, 0.46, 0.18, 1.0)

cam_data = bpy.data.cameras.new("Cam")
cam_data.lens = 50
cam = bpy.data.objects.new("Cam", cam_data)
scene.collection.objects.link(cam)
scene.camera = cam

bpy.ops.import_scene.fbx(filepath=r"C:\Users\rhuan\Desktop\futebol pro mobile\download\FBX\Run_sprint.fbx")
anim_arm = [o for o in bpy.data.objects if o.type == "ARMATURE"][0]
action = anim_arm.animation_data.action
start = int(round(action.frame_range[0]))
end = int(round(action.frame_range[1]))

before = set(bpy.data.objects)
bpy.ops.import_scene.fbx(filepath=r"C:\Users\rhuan\Desktop\futebol pro mobile\download\KinemIQ_Mannequin.fbx")
mesh_objs = [o for o in bpy.data.objects if o not in before]
mesh_arm = [o for o in mesh_objs if o.type == "ARMATURE"][0]
if mesh_arm.animation_data:
    mesh_arm.animation_data.action = None
    mesh_arm.animation_data_clear()

# Drive mannequin bones from the animated source armature.
for pb in mesh_arm.pose.bones:
    src = anim_arm.pose.bones.get(pb.name)
    if not src:
        print("missing", pb.name)
        continue
    c = pb.constraints.new("COPY_TRANSFORMS")
    c.target = anim_arm
    c.subtarget = pb.name
    c.owner_space = "WORLD"
    c.target_space = "WORLD"

for obj in mesh_objs:
    if obj.type == "MESH":
        obj.color = (0.55, 0.58, 0.62, 1.0)
    if obj.type == "EMPTY":
        obj.hide_render = True
anim_arm.hide_render = True

def bone_world(arm, name):
    pb = arm.pose.bones[name]
    return arm.matrix_world @ pb.head

def place(hips, forward, right, view):
    target = Vector((hips.x, hips.y, max(0.9, hips.z)))
    if view == "front":
        cam.location = target + (-forward * 3.6) + Vector((0, 0, 0.15)); look = target
    elif view == "side":
        cam.location = target + (right * 3.6) + Vector((0, 0, 0.15)); look = target
    elif view == "threeq":
        cam.location = target + ((-forward + right).normalized() * 3.7) + Vector((0, 0, 0.3)); look = target
    elif view == "back":
        cam.location = target + (forward * 3.6) + Vector((0, 0, 0.15)); look = target
    elif view == "feet":
        cam.location = Vector((hips.x, hips.y, 0.35)) + ((-forward + right).normalized() * 1.55)
        look = Vector((hips.x, hips.y, 0.08))
    else:
        cam.location = Vector((hips.x, hips.y, 5.0)); look = Vector((hips.x, hips.y, 0.8))
    cam.rotation_euler = (look - cam.location).to_track_quat("-Z", "Y").to_euler()

key = {start, start + (end-start)//4, start + (end-start)//2, start + 3*(end-start)//4, end}
for f in range(start, end+1):
    scene.frame_set(f)
    bpy.context.view_layer.update()
    hips = bone_world(anim_arm, "pelvis")
    lhip = bone_world(anim_arm, "thigh_l")
    rhip = bone_world(anim_arm, "thigh_r")
    spine = bone_world(anim_arm, "spine_03")
    right = (rhip - lhip).normalized()
    up = (spine - hips).normalized()
    forward = right.cross(up).normalized()
    views = ["front", "side", "threeq"]
    if f in key:
        views += ["back", "feet", "top"]
    for view in views:
        place(hips, forward, right, view)
        scene.render.filepath = os.path.join(OUT, f"{view}_{f:03d}.png")
        bpy.ops.render.render(write_still=True)
    print("sprint", f, tuple(round(v,3) for v in hips))
print("SPRINT_DONE")
