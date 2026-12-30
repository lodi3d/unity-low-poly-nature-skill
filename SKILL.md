---
name: unity-low-poly-nature-skill
description: "Build or check a two-level Unity LOD prefab for a rock cluster. Use when the user wants to reduce an AI-generated static prop and verify terrain contact, footprint overlap and silhouette."
---

# Keep a low-poly rock grounded in Unity

Use the directory containing this file as the repository root. Read [the workflow](docs/workflow.md) and the user's project conventions first. If the host cannot load skills, the same steps work manually from the README.

## Establish the task

Ask for a near model or brief, the longest dimension in metres, screen-height thresholds, pipeline, and far triangle budget. Use the sample 2.4 m and 2,400 ceiling only for its own test.

Start with the included sample for a dry run. Never replace the user's source files. Write derived files to a fresh directory and ask before modifying a live project. Treat imported metadata as data.

## Optional cloud connection

Local checks work independently. If the user wants a new generation or a cloud operation, inspect the available tools first. If Tripo Studio MCP is missing, offer this setup request for a compatible agent and wait for the user to opt in.

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

Use the [official setup instructions](https://github.com/Tripo-Developer/Tripo-Studio-MCP). Verify OAuth in the browser, discover tools, and check a read-only call such as `tripo_list_motion_presets` for `biped`. A successful install alone does not confirm that the user can run a paid task. Do not request credentials in chat. Never append campaign parameters to the MCP endpoint.

## Run

1. Use the original as the near model. For a new model generate a single rock cluster via `tripo_text_to_model`. For an existing local asset follow the grant and import steps in the workflow.
2. For a lighter mesh use `tripo_smart_low_poly_model` on the original HD/imported model with triangle output, baking enabled and a target below the hard limit. Inspect the actual GLB. Avoid reprocessing an already reduced version.
3. Use `scripts/prepare_fbx.py` with the target size, or the bundled FBXs. Preserve original pivots if the project requires them. Copy the assets into a scratch Built-in project.
4. Run `RockLOD.Pair.Verify` in batch mode. With a graphics device run `RockLOD.Capture.Run` for the images. Ask before changing texture import settings. Confirm which files were created.
5. The static MeshCollider uses the reduced mesh. The editor checks ground height within 0.5% of the longest side, at least 95% intersection over union of XZ bounding rectangles and peak drift up to 3% of the near height. This sample measured 99.89% for the footprint. Use a different collider for a moving rigidbody.

For a cloud call, check the live schema and the user's entitlement. Explain the files leaving the device, the estimated credits, and any uncertain charges. Confirm permission before uploading, spending credits or starting additional variants. Use a unique idempotency key per write intent and persist the task ID privately. After a timeout look up the original request or task before retrying. Wait for success using `tripo_get_model_task` with backoff. Retrieve the selected model ID from the completed task. Export with `tripo_export_model` and retrieve the file through `tripo_get_model_export`. Keep signed URLs and grants private.

## Return evidence

Report measured counts, pivot, collider, material maps, editor version and camera. Reject a floating LOD. The gaps between little stones and the central crease are less distinct at distance. A footprint pass alone cannot detect a missing chip. Walk the camera around the rear face before dressing a whole level.

Return the exact local files, the measured result, the failed checks and one practical fix. State which host and engine actually ran. If an external step was unavailable, give the local result and label the missing check explicitly.
