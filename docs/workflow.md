# From an AI model to an imported rock cluster

## Choose a path

- If you already have a dense, textured mesh, keep the near version and derive one lighter version from it. Keep a copy outside the project.
- For a new prop, describe one object. We used Tripo Studio MCP, HD v3.5 with standard texture, PBR and an 18,000-face request. The [actual prompt and run](run.json) are included. Do not generate the two levels independently.
- To test the editor integration first, skip the cloud and use [the FBX pair](../Assets/RockLOD/Example).

## Prepare a second level

1. In a compatible agent, use the installation request in the [README](../README.md) if needed. Sign in through the browser and list the tools. Confirm rights to any source you upload and the estimated credit cost.
2. Use `tripo_text_to_model` or select an owned HD model. For a local model, request `tripo_create_model_upload_grant` with format and exact size, PUT the original bytes with the returned headers, then pass the opaque object key as `resource_key` to `tripo_import_model`. Keep grants out of logs.
3. Use `tripo_smart_low_poly_model` with the original `source_model_id`, `quad=false` and `do_bake=true`. We selected `P-v4.0-20261209` with a paid entitlement requirement. Inspect the export before deciding whether to request a different limit. If unavailable, try a supported version after confirming cost or simplify locally and rebake the maps.
4. Export both GLBs. For an export using EXT_meshopt_compression that your Blender cannot read, use the [glTF Transform CLI](https://gltf-transform.dev/cli) to run `gltf-transform dequantize near.glb near-open.glb` and repeat for the far model. Our conversion used glTF Transform 4.5.1 and Blender 5.2.2.
5. Run the conversion below from the repository root. Use a new output directory. Both inputs must be upright, rigid, single-mesh, one material, UV-mapped with embedded PNG/JPEG base color and normal textures. This centers each mesh independently on its ground bounds and sizes its longest dimension to 2.4 m. For authored pivots, adjust the script before conversion.

```sh
blender -b --factory-startup --python-exit-code 1 --python scripts/prepare_fbx.py -- near-open.glb far-open.glb NewPair --size 2.4
```

## Build the prefab

Copy `Assets/RockLOD` into a fresh Built-in Render Pipeline project. Wait for import. Use `Tools → Grounded Rock LOD → Build sample` for the bundled example. For your own copy, place `NewPair` under `Assets`, select the folder and run `Tools → Grounded Rock LOD → Build selected folder`.

The tool imports normal maps as normals and creates a new folder for each bake. It leaves your original geometry alone. The sample Standard material uses color and normal only. Packed metallic, roughness and occlusion are outside this conversion. Set them up for your target pipeline before shipping.

The default switches at 35% screen height and culls below 1.5%. Adjust for your camera and expected screen resolution. The static MeshCollider uses the reduced mesh. The editor checks ground height within 0.5% of the longest side, at least 95% intersection over union of XZ bounding rectangles and peak drift up to 3% of the near height. This sample measured 99.89% for the footprint. Use a different collider for a moving rigidbody.

## Repeat the test

Point `EDITOR_PATH` at a compatible editor executable and `PROJECT` at the closed, fresh project containing the folder above. Run with a graphics device for the two reference images. The capture command runs only in batch mode and writes under `LODPreviews/RockLOD` in that project.

```sh
"$EDITOR_PATH" -batchmode -quit -projectPath "$PROJECT" \
  -executeMethod RockLOD.Capture.Run -logFile "$PWD/RockLOD.log"
```

For a geometry-only machine, use `-executeMethod RockLOD.Pair.Verify` instead of `RockLOD.Capture.Run`. Check for `PAIR PASS` in the log. The verification builds assets under the sample folder. Use a scratch project.

## If it fails

- Pink material → use a Built-in project, or port the Standard material creation to your pipeline.
- Distant mesh above the cap → inspect actual imported counts, lower the target or adjust the cap in [Pair.cs](../Assets/RockLOD/Editor/Pair.cs) to a justified project budget.
- Floating base or shifting outline → fix export orientation and origin before moving the prefab. Compare both silhouettes from gameplay cameras.
- Missing normal or color → keep a single .jpg, .jpeg or .png for each map using the sample filenames. Remove stale duplicates from your working copy.

The gaps between little stones and the central crease are less distinct at distance. A footprint pass alone cannot detect a missing chip. Walk the camera around the rear face before dressing a whole level.

## Using the task skill

Download this repository, or clone it into a new directory.

```sh
git clone https://github.com/lodi3d/unity-low-poly-nature-skill.git
```

Open the folder in a coding agent that supports local files and ask it to read [SKILL.md](../SKILL.md) and run only the bundled sample first. To register it permanently, follow your client's skill installation instructions and keep the example files alongside the skill. The Studio connector and this local project are separate installations. A chat that cannot access local files can still help you follow the steps manually.
