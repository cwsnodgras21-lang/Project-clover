"""Build editable rabbit source, a deform rig, expression keys, and FBX animation takes.

Run after ProjectClover.Editor.VillageBuilder.Build:
blender --background --factory-startup --python scripts/build_rabbit_blender.py
Geometry originates in the versioned Unity authoring recipe, exported as rabbit-mesh.json.
"""
import bpy
import json
import math
from pathlib import Path
from mathutils import Vector

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "ArtSource" / "Rabbit"
EXPORT = ROOT / "Assets" / "ProjectClover" / "Art" / "Models"
EXPORT.mkdir(parents=True, exist_ok=True)
data = json.loads((SOURCE / "rabbit-mesh.json").read_text())
bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
bpy.context.scene.unit_settings.system = "METRIC"
bpy.context.scene.render.fps = 30

def coord(p):
    return (p["x"], -p["z"], p["y"])

material = bpy.data.materials.new("Clover_VertexPalette")
material.use_nodes = True
nodes = material.node_tree.nodes
attribute = nodes.new("ShaderNodeVertexColor")
attribute.layer_name = "Color"
bsdf = nodes.get("Principled BSDF")
material.node_tree.links.new(attribute.outputs["Color"], bsdf.inputs["Base Color"])
bsdf.inputs["Roughness"].default_value = 0.68
objects = []
arm_index = ear_index = 0
for part in data["parts"]:
    mesh = bpy.data.meshes.new(part["name"])
    mesh.from_pydata([coord(p) for p in part["vertices"]], [],
                    [part["triangles"][i:i+3] for i in range(0, len(part["triangles"]), 3)])
    mesh.update()
    color = mesh.color_attributes.new(name="Color", type="FLOAT_COLOR", domain="POINT")
    for dst, src in zip(color.data, part["colors"]):
        dst.color = (src["r"], src["g"], src["b"], 1)
    for polygon in mesh.polygons:
        polygon.use_smooth = True
    mesh.normals_split_custom_set_from_vertices([coord(n) for n in part["normals"]])
    obj = bpy.data.objects.new(part["name"], mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(material)
    name = part["name"]
    bone = "Body"
    if "Head" in name or "Hat" in name:
        bone = "Head"
    elif "Ear" in name:
        bone = "Ear.L" if ear_index == 0 else "Ear.R"
        ear_index += 1
    elif "Arm" in name:
        bone = "Arm.L" if arm_index == 0 else "Arm.R"
        arm_index += 1
    group = obj.vertex_groups.new(name=bone)
    group.add(list(range(len(mesh.vertices))), 1, "REPLACE")
    if "Body" in name:
        for side, sign in (("Foot.L", -1), ("Foot.R", 1)):
            ids = [i for i, v in enumerate(part["vertices"]) if v["y"] < .44 and v["x"] * sign > 0]
            if ids:
                group.remove(ids)
                obj.vertex_groups.new(name=side).add(ids, 1, "REPLACE")
    if "Head" in name:
        for eye, sign in (("Eye.L", -1), ("Eye.R", 1)):
            ids = [i for i, v in enumerate(part["vertices"])
                   if .13 < v["x"] * sign < .36 and 1.65 < v["y"] < 2.05
                   and v["z"] < -.43 and part["colors"][i]["g"] < .25]
            # Include the small white glints so closed eyes don't leave floating highlights.
            ids += [i for i, v in enumerate(part["vertices"])
                    if .24 < v["x"] * sign < .30 and 1.83 < v["y"] < 1.9 and v["z"] < -.47]
            obj.vertex_groups.new(name=eye).add(ids, 1, "REPLACE")
        ids = [i for i, v in enumerate(part["vertices"])
               if abs(v["x"]) < .15 and 1.57 < v["y"] < 1.68 and v["z"] < -.45
               and part["colors"][i]["g"] < .25]
        obj.vertex_groups.new(name="Mouth").add(ids, 1, "REPLACE")
    objects.append(obj)

# Keep the wearable meshes separate for later swapping; combine the body for one skin draw.
wearables = [o for o in objects if "Hat" in o.name or "Backpack" in o.name]
body_objects = [o for o in objects if o not in wearables]
bpy.ops.object.select_all(action="DESELECT")
for obj in body_objects:
    obj.select_set(True)
bpy.context.view_layer.objects.active = body_objects[0]
bpy.ops.object.join()
body = bpy.context.object
body.name = "Rabbit_Body"
body.shape_key_add(name="Basis")
groups = {name: body.vertex_groups.get(name) for name in ("Eye.L", "Eye.R", "Mouth")}
def belongs(vertex, group):
    return group is not None and any(g.group == group.index for g in vertex.groups)
for expression in ("Happy", "Surprised", "Wink", "Delighted", "Curious", "Sleepy"):
    key = body.shape_key_add(name=expression)
    for vertex in body.data.vertices:
        point = key.data[vertex.index].co
        left, right = belongs(vertex, groups["Eye.L"]), belongs(vertex, groups["Eye.R"])
        if left or right:
            scale = .13 if expression in ("Happy", "Delighted", "Sleepy") else 1.0
            if expression == "Wink" and right:
                scale = .13
            if expression == "Surprised":
                scale = 1.15
            if expression == "Curious" and right:
                scale = .60
            point.z = 1.82 + (point.z - 1.82) * scale
            if expression in ("Happy", "Delighted"):
                center_x = -.25 if left else .25
                point.z += .04 * max(0, 1 - abs(point.x - center_x) / .085)
        if belongs(vertex, groups["Mouth"]):
            if expression in ("Surprised", "Delighted"):
                point.x *= .65 if expression == "Surprised" else 1.15
                point.z = 1.63 + (point.z - 1.63) * 1.8
            elif expression == "Sleepy":
                point.x *= .7
                point.z = 1.63 + (point.z - 1.63) * .25

bpy.ops.object.select_all(action="DESELECT")
armature = bpy.data.armatures.new("CloverSkeleton")
rig = bpy.data.objects.new("CloverRig", armature)
bpy.context.collection.objects.link(rig)
bpy.context.view_layer.objects.active = rig
rig.select_set(True)
bpy.ops.object.mode_set(mode="EDIT")
bones = {
    "Root": ((0, 0, 0), (0, 0, .3), None),
    "Body": ((0, 0, .65), (0, 0, 1.35), "Root"),
    "Head": ((0, 0, 1.4), (0, 0, 2.2), "Body"),
    "Ear.L": ((-.57, 0, 1.95), (-.7, 0, 1.3), "Head"),
    "Ear.R": ((.57, 0, 1.95), (.7, 0, 1.3), "Head"),
    "Arm.L": ((-.38, 0, 1.2), (-.52, 0, .8), "Body"),
    "Arm.R": ((.38, 0, 1.2), (.52, 0, .8), "Body"),
    "Foot.L": ((-.19, 0, .44), (-.19, .06, .08), "Root"),
    "Foot.R": ((.19, 0, .44), (.19, .06, .08), "Root"),
    "HandSocket.L": ((-.52, .03, .8), (-.52, .2, .8), "Arm.L"),
    "HandSocket.R": ((.52, .03, .8), (.52, .2, .8), "Arm.R"),
}
for name, (head, tail, parent) in bones.items():
    bone = armature.edit_bones.new(name)
    bone.head, bone.tail = head, tail
    if parent:
        bone.parent = armature.edit_bones[parent]
bpy.ops.object.mode_set(mode="OBJECT")
for obj in [body] + wearables:
    obj.parent = rig
    mod = obj.modifiers.new("Clover skin", "ARMATURE")
    mod.object = rig

rig.animation_data_create()
for action_name, length in (("Idle", 90), ("Walk", 30), ("Run", 22), ("Wave", 60), ("Collect", 45), ("Interact", 45)):
    rig.animation_data.action = None
    for frame in range(1, length + 1):
        phase = (frame - 1) / (length - 1) * math.tau
        for pose in rig.pose.bones:
            pose.rotation_mode = "XYZ"
            pose.rotation_euler = (0, 0, 0)
            pose.location = (0, 0, 0)
        rig.pose.bones["Body"].location.y = .015 * math.sin(phase)
        rig.pose.bones["Ear.L"].rotation_euler.x = .045 * math.sin(phase)
        rig.pose.bones["Ear.R"].rotation_euler.x = -.045 * math.sin(phase)
        if action_name in ("Walk", "Run"):
            amplitude = .32 if action_name == "Walk" else .52
            rig.pose.bones["Foot.L"].rotation_euler.x = amplitude * math.sin(phase)
            rig.pose.bones["Foot.R"].rotation_euler.x = -amplitude * math.sin(phase)
            rig.pose.bones["Arm.L"].rotation_euler.x = -.5 * amplitude * math.sin(phase)
            rig.pose.bones["Arm.R"].rotation_euler.x = .5 * amplitude * math.sin(phase)
            rig.pose.bones["Body"].location.y = abs(math.sin(phase)) * .035
        elif action_name == "Wave":
            rig.pose.bones["Arm.R"].rotation_euler.z = .9 * math.sin(phase / 2)
            rig.pose.bones["Arm.R"].rotation_euler.x = .25 * math.sin(phase * 3)
        elif action_name in ("Collect", "Interact"):
            bend = math.sin(phase / 2)
            rig.pose.bones["Body"].rotation_euler.x = -.20 * bend
            rig.pose.bones["Arm.L"].rotation_euler.x = -.55 * bend
            rig.pose.bones["Arm.R"].rotation_euler.x = -.55 * bend
        for pose in rig.pose.bones:
            pose.keyframe_insert("rotation_euler", frame=frame, group=pose.name)
            pose.keyframe_insert("location", frame=frame, group=pose.name)
    action = rig.animation_data.action
    action.name = action_name
    action.use_fake_user = True

rig.animation_data.action = bpy.data.actions["Idle"]
rig.animation_data.action_slot = rig.animation_data.action.slots[0]
bpy.context.scene.frame_set(1)
bpy.context.scene.frame_start = 1
bpy.context.scene.frame_end = 90
rig.show_in_front = True
for pose in rig.pose.bones:
    pose.rotation_euler = (0, 0, 0)
    pose.location = (0, 0, 0)
bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE / "CloverRabbit.blend"))
bpy.ops.object.select_all(action="DESELECT")
for obj in [rig, body] + wearables:
    obj.select_set(True)
bpy.context.view_layer.objects.active = rig
bpy.ops.export_scene.fbx(filepath=str(EXPORT / "CloverRabbit.fbx"), use_selection=True,
    object_types={"ARMATURE", "MESH"}, add_leaf_bones=False,
    apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS",
    axis_forward="-Z", axis_up="Y", colors_type="LINEAR",
    use_mesh_modifiers=False, mesh_smooth_type="OFF", bake_anim=True,
    bake_anim_use_nla_strips=False, bake_anim_use_all_actions=True,
    bake_anim_simplify_factor=0.1)
report = {"blender": bpy.app.version_string, "bones": len(armature.bones),
          "expressions": [k.name for k in body.data.shape_keys.key_blocks][1:],
          "actions": [a.name for a in bpy.data.actions],
          "meshes": len(wearables) + 1,
          "triangles": sum(len(o.data.polygons) for o in [body] + wearables)}
(ROOT / "Artifacts" / "rabbit-source-report.json").write_text(json.dumps(report, indent=2))
print("CLOVER_BLENDER_EXPORT_OK", report)
