import bpy, os, math
from mathutils import Vector

OUT = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox\BlenderProduction"
SRC = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox\Assets\Game\Animations\Players\Soccer Idle.fbx"
os.makedirs(OUT, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=SRC, automatic_bone_orientation=False)

arm = next((o for o in bpy.context.scene.objects if o.type == 'ARMATURE'), None)
if arm is None:
    raise RuntimeError('Nenhum armature encontrado em Soccer Idle.fbx')
bpy.context.view_layer.objects.active = arm
arm.select_set(True)
if arm.animation_data:
    arm.animation_data_clear()
action = bpy.data.actions.new('FutPro_SoleControl_v01')
arm.animation_data_create(); arm.animation_data.action = action

def bone(*names):
    for n in names:
        if n in arm.pose.bones: return arm.pose.bones[n]
    return None

root = bone('mixamorig:Hips','Hips')
spine = bone('mixamorig:Spine','Spine')
left_thigh = bone('mixamorig:LeftUpLeg','LeftUpLeg')
left_foot = bone('mixamorig:LeftFoot','LeftFoot')
right_thigh = bone('mixamorig:RightUpLeg','RightUpLeg')
right_foot = bone('mixamorig:RightFoot','RightFoot')
left_arm = bone('mixamorig:LeftArm','LeftArm')
right_arm = bone('mixamorig:RightArm','RightArm')

for pb in arm.pose.bones:
    pb.rotation_mode='XYZ'
    pb.keyframe_insert('rotation_euler', frame=1, group=pb.name)
    pb.keyframe_insert('location', frame=1, group=pb.name)

def key(pb, frame, rot=(0,0,0), loc=(0,0,0)):
    if not pb: return
    pb.rotation_euler = rot
    pb.location = loc
    pb.keyframe_insert('rotation_euler', frame=frame, group=pb.name)
    pb.keyframe_insert('location', frame=frame, group=pb.name)

# 30 FPS, 45 frames, single execution. Right foot controls the ball.
key(root, 10, loc=(0,0,0.015))
key(spine, 10, rot=(math.radians(-4),0,math.radians(3)))
key(left_thigh, 10, rot=(math.radians(-8),0,0))
key(right_thigh, 10, rot=(math.radians(18),0,0))
key(right_foot, 10, rot=(math.radians(-12),0,0))
key(left_arm, 10, rot=(0,math.radians(3),math.radians(-8)))
key(right_arm, 10, rot=(0,math.radians(-3),math.radians(8)))
key(right_thigh, 18, rot=(math.radians(30),0,0))
key(right_foot, 18, rot=(math.radians(-35),0,0))
key(spine, 18, rot=(math.radians(-6),0,math.radians(4)))
key(right_foot, 24, rot=(math.radians(-8),0,0), loc=(0,0,-0.025))
key(right_thigh, 24, rot=(math.radians(12),0,0))
key(spine, 24, rot=(math.radians(-3),0,math.radians(2)))
key(right_foot, 34, rot=(0,0,0))
key(right_thigh, 34, rot=(0,0,0))
key(spine, 34, rot=(0,0,0))
key(root, 45, loc=(0,0,0))

action.frame_start=1; action.frame_end=45

# Calibration-only ball prop, not exported with the character.
bpy.ops.mesh.primitive_uv_sphere_add(segments=24, ring_count=12, radius=0.11, location=(0.28,0,0.12))
ball=bpy.context.object; ball.name='SOLECONTROL_CALIBRATION_BALL'
ball.hide_render=True

bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT,'FutPro_SoleControl_v01.blend'))
with open(os.path.join(OUT,'FutPro_SoleControl_v01_technical.txt'),'w',encoding='utf-8') as f:
    f.write('FutPro_SoleControl_v01\nFPS: 30\nFrames: 1-45\nRoot Motion: disabled for Unity integration\nBall: calibration-only prop, excluded from export\nContact candidate: frame 18 (requires human visual confirmation)\nSource: Soccer Idle.fbx armature\n')
