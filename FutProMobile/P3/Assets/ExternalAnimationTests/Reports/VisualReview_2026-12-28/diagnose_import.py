import bpy
import os
from mathutils import Vector

OUT = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox\Assets\ExternalAnimationTests\Reports\VisualReview_2026-12-28\diagnose"
os.makedirs(OUT, exist_ok=True)

def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.render.resolution_x = 800
    scene.render.resolution_y = 800
    scene.render.filepath = os.path.join(OUT, "tmp.png")
    world = bpy.data.worlds.new("W")
    scene.world = world

def cam_and_light():
    bpy.ops.object.camera_add(location=(3.2, -3.2, 1.6))
    cam = bpy.context.active_object
    cam.rotation_euler = (1.1, 0.0, 0.8)
    bpy.context.scene.camera = cam
    bpy.ops.object.light_add(type="SUN", location=(4, -4, 8))

def report_mesh(tag):
    print("====", tag, "====")
    for obj in bpy.data.objects:
        print(obj.name, obj.type, "loc", tuple(round(v, 4) for v in obj.location), "scale", tuple(round(v, 4) for v in obj.scale), "parent", obj.parent.name if obj.parent else None)
        if obj.type == "MESH":
            print("  verts", len(obj.data.vertices), "mods", [m.type for m in obj.modifiers], "vgroups", len(obj.vertex_groups))
            # world bbox
            bbox = [obj.matrix_world @ Vector(c) for c in obj.bound_box]
            xs = [v.x for v in bbox]; ys = [v.y for v in bbox]; zs = [v.z for v in bbox]
            print("  bbox", round(min(xs),3), round(max(xs),3), round(min(ys),3), round(max(ys),3), round(min(zs),3), round(max(zs),3))
        if obj.type == "ARMATURE":
            print("  bones", len(obj.data.bones), "action", obj.animation_data.action.name if obj.animation_data and obj.animation_data.action else None)

def render(name, frame):
    bpy.context.scene.frame_set(frame)
    bpy.context.view_layer.update()
    bpy.context.scene.render.filepath = os.path.join(OUT, name)
    bpy.ops.render.render(write_still=True)

# Mixamo default
reset(); cam_and_light()
bpy.ops.import_scene.fbx(filepath=r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Forward Diagonal.fbx")
report_mesh("mixamo default f1")
render("mixamo_default_f1.png", 1)
render("mixamo_default_f7.png", 7)

# Mixamo automatic bone orientation
reset(); cam_and_light()
bpy.ops.import_scene.fbx(filepath=r"C:\Users\rhuan\Desktop\futebol pro mobile\download\Jog Forward Diagonal.fbx", automatic_bone_orientation=True)
report_mesh("mixamo auto_orient f7")
render("mixamo_auto_f7.png", 7)

# Sprint anim only
reset(); cam_and_light()
bpy.ops.import_scene.fbx(filepath=r"C:\Users\rhuan\Desktop\futebol pro mobile\download\FBX\Run_sprint.fbx")
report_mesh("sprint anim")
arm = [o for o in bpy.data.objects if o.type=="ARMATURE"][0]
for f in (1,5,10,15,20):
    bpy.context.scene.frame_set(f)
    bpy.context.view_layer.update()
    pb = arm.pose.bones.get("pelvis")
    root = arm.pose.bones.get("root")
    print("sprint frame", f, "pelvis", tuple(round(v,4) for v in (arm.matrix_world @ pb.head)), "root", tuple(round(v,4) for v in (arm.matrix_world @ root.head)))

# Mannequin
reset(); cam_and_light()
bpy.ops.import_scene.fbx(filepath=r"C:\Users\rhuan\Desktop\futebol pro mobile\download\KinemIQ_Mannequin.fbx")
report_mesh("mannequin")
arm = [o for o in bpy.data.objects if o.type=="ARMATURE"][0]
print("mannequin bones", [b.name for b in arm.data.bones][:12])
render("mannequin_rest.png", 1)

print("DIAG_DONE")
