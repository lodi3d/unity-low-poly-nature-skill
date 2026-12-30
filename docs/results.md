# Import measurements · rock cluster

Tuanjie 1.10.4 (2022.3.62t16) on macOS, Built-in pipeline, 31 December 2026 UTC+8. The editor reloaded the saved prefab. [Settings and UTC timestamps](run.json) · [reproduction](workflow.md).

| Source | Requested triangles | Measured | Decision |
| --- | ---: | ---: | --- |
| HD v3.5 | 18,000 | 17,924 | Near |
| P2 from original | 2,400 | 3,091 | Exceeds 2,400 cap, GLB checked before import |
| P2 from original | 1,500 | 2,084 | Far |

- Imported reduction of 88.37%. Near dimensions X × Y × Z in metres were 2.2567 × 1.8148 × 2.4000.
- Camera at 20° elevation and 30° yaw. The 900 × 780 mask intersection over union was **99.278%**. The code forces each LOD, hides the floor and thresholds alpha at 128. Pass threshold is 95%.
- Color and normal textures stayed assigned on both renderers after reloading. The static MeshCollider uses the reduced mesh. The editor checks ground height within 0.5% of the longest side, at least 95% intersection over union of XZ bounding rectangles and peak drift up to 3% of the near height. This sample measured 99.89% for the footprint. Use a different collider for a moving rigidbody.
- Negative control passed. Lifting the far mesh by one near-mesh height was rejected. Moving the footprint sideways by its width was also rejected.
- The local build runs without a Tripo account. For the reference run, the published cost components at test time estimate 35 HD + 10 standard texture + 5 PBR + 2 × 35 for the two P2 triangle reductions, approximately 120 credits before other charges or quotas. This is an estimate. Actual per-task debits were unavailable in the MCP result.

```text
PAIR PASS RockLOD near=17924 far=2084 maps=ok lifted=rejected size=(2.2567, 1.8148, 2.4000)
RockLOD silhouette=0.99278 pixels=210930/212465
```

The gaps between little stones and the central crease are less distinct at distance. A footprint pass alone cannot detect a missing chip. Walk the camera around the rear face before dressing a whole level. Only the captured view was scored. This is a geometry and pairing test, with no draw-call or FPS claim.
