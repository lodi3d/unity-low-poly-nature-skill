# Keep a low-poly rock grounded in Unity

**English** · [简体中文](README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Türkçe](README.tr.md) · [Українська](README.uk.md) · [Tiếng Việt](README.vi.md) · [Polski](README.pl.md) · [Bahasa Indonesia](README.id.md) · [ไทย](README.th.md)

Use Tripo Studio MCP to reduce the rock, then compare its base and peak before switching LODs in Unity. The sample goes from 17,924 to 2,084 triangles with 99.89% overlap between the two horizontal bounding boxes.

| LOD 0 · 17,924 △ | LOD 1 · 2,084 △ |
|:--:|:--:|
| ![Near rock cluster](docs/lod0.jpg) | ![Far rock cluster](docs/lod1.jpg) |

## Run the sample locally

Copy the included Assets/RockLOD folder into a fresh Built-in Render Pipeline project. After import, choose the menu below and drag the selected prefab into your scene.

`Tools → Grounded Rock LOD → Build sample`

## What to check

Watch the peak and small stones as the camera moves away. The coarse static mesh collider should stay in place.

**88.4% ↓**　·　IoU **99.278%**　·　2.2567 × 1.8148 × 2.4000 m　·　Tuanjie 1.10.4

Targeting 2,400 triangles gave us **3,091**. We requested 1,500 in a second pass and counted **2,084** after import. Both levels load with base color and tangent-space normals. The gaps between little stones and the central crease are less distinct at distance. A footprint pass alone cannot detect a missing chip. Walk the camera around the rear face before dressing a whole level.

The images above are same-camera captures from Tuanjie 1.10.4 (2022.3.62t16), a Unity-compatible editor. Upstream Unity, URP, HDRP, mobile frame time and memory use remain untested. The IoU is for one visible silhouette.

[Measured results](docs/results.md) · [Workflow and troubleshooting](docs/workflow.md) · [Agent instructions](SKILL.md)

## Make a new asset

The example is ready to run offline after setup. To create your own version, use Tripo Studio MCP in a compatible agent. Paste the setup request below only if the service is missing.

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

Sign in through the browser and verify the tools first. Confirm inputs and the credit estimate before a cloud task. Never put credentials in chat.

[Tripo Studio MCP · Setup guide](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_b_readme_v1) · [AI-generated sample](NOTICE.md) · [JSON](docs/run.json)
