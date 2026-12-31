"""
Script automático para Blender (3.6 / 4.x) - Tropical Monkey Adventure
Genera los 3 modelos 3D iniciales optimizados para móvil y los exporta en formato FBX
listos para Unity (-Z Forward, Y Up, escala 1:1 en metros):
  1. PROP_BarrelCannon.fbx (Barril Cañón con aros metálicos y estrella en relieve)
  2. PROP_Banana.fbx       (Banana tropical estilizada)
  3. ENV_WoodPlatform_2m.fbx (Plataforma modular de madera de 2m x 2m)

Cómo usarlo en Blender:
  1. Abre Blender -> pestaña superior "Scripting".
  2. Haz clic en "Open" y selecciona este archivo (generate_tropical_assets.py).
  3. Presiona el botón "Play" (Run Script).
  4. Los archivos .fbx aparecerán automáticamente en Assets/_Project/Art/Models/.
"""

import bpy
import bmesh
import math
import os


def clear_scene():
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete(use_global=False)


def get_or_create_material(name, rgba, roughness=0.45):
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name=name)
        mat.use_nodes = True
        bsdf = mat.node_tree.nodes.get("Principled BSDF")
        if bsdf:
            bsdf.inputs["Base Color"].default_value = rgba
            bsdf.inputs["Roughness"].default_value = roughness
    return mat


def export_selected_fbx(filepath):
    os.makedirs(os.path.dirname(filepath), exist_ok=True)
    bpy.ops.export_scene.fbx(
        filepath=filepath,
        use_selection=True,
        global_scale=1.0,
        apply_unit_scale=True,
        apply_scale_options='FBX_SCALE_UNITS',
        axis_forward='-Z',
        axis_up='Y',
        use_mesh_modifiers=True,
        mesh_smooth_type='FACE',
        add_leaf_bones=False,
    )
    print(f"[TropicalMonkey] Exportado: {filepath}")


def build_barrel_cannon(export_dir):
    clear_scene()
    mat_wood = get_or_create_material("M_BarrelWood", (0.48, 0.25, 0.11, 1.0), 0.6)
    mat_iron = get_or_create_material("M_BarrelIron", (0.18, 0.19, 0.22, 1.0), 0.35)
    mat_star = get_or_create_material("M_BarrelStar", (1.0, 0.82, 0.08, 1.0), 0.3)

    # Cuerpo del barril panzón (1.35m altura)
    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.52, depth=1.35, location=(0, 0, 0.675))
    barrel = bpy.context.active_object
    barrel.name = "Barrel_Body"
    barrel.data.materials.append(mat_wood)

    # Aros metálicos superior e inferior
    objs = [barrel]
    for z_pos, label in [(0.22, "Ring_Bot"), (1.13, "Ring_Top")]:
        bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.545, depth=0.12, location=(0, 0, z_pos))
        ring = bpy.context.active_object
        ring.name = label
        ring.data.materials.append(mat_iron)
        objs.append(ring)

    # Estrella de 5 puntas en relieve en el frente (-Y en Blender = -Z en Unity)
    bm = bmesh.new()
    outer_r = 0.26
    inner_r = 0.11
    verts = []
    for i in range(10):
        angle = math.radians(i * 36.0 + 90.0)
        r = outer_r if i % 2 == 0 else inner_r
        verts.append(bm.verts.new((math.cos(angle) * r, -0.55, 0.675 + math.sin(angle) * r)))
    bm.faces.new(verts)
    bmesh.ops.extrude_face_region(bm, geom=bm.faces[:])
    for v in bm.verts:
        if v.co.y < -0.551:
            v.co.y = -0.59
    mesh = bpy.data.meshes.new("Barrel_Star_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    star = bpy.data.objects.new("Barrel_Star", mesh)
    bpy.context.collection.objects.link(star)
    star.data.materials.append(mat_star)
    objs.append(star)

    bpy.ops.object.select_all(action='DESELECT')
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = barrel
    bpy.ops.object.join()
    bpy.ops.object.shade_smooth()
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)

    export_selected_fbx(os.path.join(export_dir, "Props", "PROP_BarrelCannon.fbx"))


def build_banana(export_dir):
    clear_scene()
    mat_banana = get_or_create_material("M_BananaGold", (1.0, 0.85, 0.08, 1.0), 0.3)

    # Banana estilizada curvada
    bpy.ops.mesh.primitive_cylinder_add(vertices=10, radius=0.14, depth=0.85, location=(0, 0, 0.45))
    banana = bpy.context.active_object
    banana.name = "PROP_Banana"
    banana.data.materials.append(mat_banana)

    bpy.ops.object.modifier_add(type='SIMPLE_DEFORM')
    banana.modifiers["SimpleDeform"].deform_method = 'BEND'
    banana.modifiers["SimpleDeform"].angle = math.radians(52)
    banana.modifiers["SimpleDeform"].deform_axis = 'Y'

    bpy.ops.object.shade_smooth()
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)

    export_selected_fbx(os.path.join(export_dir, "Props", "PROP_Banana.fbx"))


def build_wood_platform(export_dir):
    clear_scene()
    mat_wood = get_or_create_material("M_DockWood", (0.55, 0.34, 0.18, 1.0), 0.65)
    mat_dark = get_or_create_material("M_DockPillar", (0.34, 0.20, 0.10, 1.0), 0.7)

    parts = []
    # 5 tablones de madera de 2m de profundidad
    for i in range(5):
        x = -0.8 + i * 0.4
        bpy.ops.mesh.primitive_cube_add(size=1.0, location=(x, 0, 0))
        plank = bpy.context.active_object
        plank.scale = (0.36, 2.0, 0.18)
        plank.data.materials.append(mat_wood)
        parts.append(plank)

    # 2 pilares de soporte
    for x in (-0.75, 0.75):
        bpy.ops.mesh.primitive_cube_add(size=1.0, location=(x, 0, -1.2))
        pillar = bpy.context.active_object
        pillar.scale = (0.24, 0.24, 2.4)
        pillar.data.materials.append(mat_dark)
        parts.append(pillar)

    bpy.ops.object.select_all(action='DESELECT')
    for p in parts:
        p.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)

    export_selected_fbx(os.path.join(export_dir, "Environment", "ENV_WoodPlatform_2m.fbx"))


def main():
    script_dir = os.path.dirname(os.path.abspath(__file__))
    project_root = os.path.abspath(os.path.join(script_dir, "..", ".."))
    models_dir = os.path.join(project_root, "Assets", "_Project", "Art", "Models")

    build_barrel_cannon(models_dir)
    build_banana(models_dir)
    build_wood_platform(models_dir)
    print("[TropicalMonkey] ¡Todos los modelos 3D FBX se generaron correctamente!")


if __name__ == "__main__":
    main()
