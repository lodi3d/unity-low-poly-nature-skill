"""Convert two upright, single-material GLBs to a matching Unity pair.

Usage with Blender 4.5+ and uncompressed GLBs:
blender -b --factory-startup --python-exit-code 1 --python prepare_fbx.py -- high.glb low.glb new-folder --size 1.2
"""
import argparse
import json
import sys
from pathlib import Path
import bpy
from mathutils import Matrix, Vector


def image_for(node, socket):
    entry = node.inputs.get(socket)
    if not entry or not entry.is_linked:
        return None
    linked = entry.links[0].from_node
    if linked.type == "NORMAL_MAP":
        return image_for(linked, "Color")
    if linked.type == "TEX_IMAGE":
        return linked.image
    return None


def convert(path, out, label, size):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(path.resolve()), import_pack_images=True)
    parts = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    if len(parts) != 1 or len(parts[0].data.materials) != 1:
        raise ValueError("Expected one static mesh with one material. Join or atlas it first.")
    obj = parts[0]
    if obj.find_armature() or obj.data.shape_keys:
        raise ValueError("This workflow is for rigid meshes only.")
    if not obj.data.uv_layers:
        raise ValueError("A UV set is required.")
    mat = obj.data.materials[0]
    bsdf = next(n for n in mat.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    for key, tag in [("Base Color", "Color"), ("Normal", "Normal")]:
        im = image_for(bsdf, key)
        if not im or not im.packed_file:
            raise ValueError("Missing embedded " + key + " image.")
        ext = {"PNG": "png", "JPEG": "jpg"}.get(im.file_format)
        if not ext:
            raise ValueError("Supply PNG or JPEG maps.")
        (out / (label + tag + "." + ext)).write_bytes(im.packed_file.data)
    obj.data.materials.clear()
    pos = [obj.matrix_world @ v.co for v in obj.data.vertices]
    low, high = [Vector([f(v[i] for v in pos) for i in range(3)]) for f in (min, max)]
    base = (low + high) / 2
    base.z = low.z
    factor = size / max(high - low)
    transform = Matrix.Scale(factor, 4) @ Matrix.Translation(-base) @ obj.matrix_world
    obj.data.transform(transform)
    obj.parent = None
    obj.matrix_world = Matrix.Identity(4)
    obj.name = obj.data.name = label
    obj.data.update()
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.context.view_layer.update()
    bpy.ops.export_scene.fbx(
        filepath=str(out / (label + ".fbx")), use_selection=True,
        object_types={"MESH"}, bake_anim=False, axis_forward="-Z", axis_up="Y",
        path_mode="STRIP", add_leaf_bones=False, apply_scale_options="FBX_SCALE_UNITS",
    )
    return {"triangles": sum(len(p.vertices) - 2 for p in obj.data.polygons),
            "dimensions_xyz_blender": [round(x * factor, 5) for x in high - low]}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("near", type=Path)
    parser.add_argument("far", type=Path)
    parser.add_argument("directory", type=Path)
    parser.add_argument("--size", type=float, default=1.2)
    args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:])
    if not 0.001 < args.size < 1000:
        parser.error("--size is the longest dimension in metres, between 0.001 and 1000")
    args.directory.mkdir(exist_ok=False, parents=True)
    report = {key: convert(src, args.directory, key, args.size)
              for key, src in [("Near", args.near), ("Far", args.far)]}
    print("LOD geometry", json.dumps(report))


if __name__ == "__main__":
    main()
