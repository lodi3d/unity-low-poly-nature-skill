# Unity 低模场景实战，让岩石切换精度时不漂移

[English](README.md) · **简体中文** · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Türkçe](README.tr.md) · [Українська](README.uk.md) · [Tiếng Việt](README.vi.md) · [Polski](README.pl.md) · [Bahasa Indonesia](README.id.md) · [ไทย](README.th.md)

用 Tripo Studio MCP 给岩石减面，导入 Unity 后先检查占地与峰顶高度。样例从 17,924 面降到 2,084 面，两档水平包围盒的交并比为 99.89%。

| LOD 0 · 17,924 △ | LOD 1 · 2,084 △ |
|:--:|:--:|
| ![Near rock cluster](docs/lod0.jpg) | ![Far rock cluster](docs/lod1.jpg) |

## 先跑本地样例

把仓库中的 Assets/RockLOD 复制到空白的内置渲染管线项目。导入完后选择下方菜单，把自动选中的预制体拖进场景。

`Tools → Grounded Rock LOD → Build sample`

## 验收要点

拉远相机，观察最高点和碎石。切换模型时，静态碰撞网格应保持不动。

**88.4% ↓**　·　IoU **99.278%**　·　2.2567 × 1.8148 × 2.4000 m　·　Tuanjie 1.10.4

目标填 2,400 时，实际导出 3,091 面，超过预算。二次减面填 1,500，实测 2,084 面。两档都载入了底色和法线贴图。静态碰撞体使用远景网格。水平包围盒的重合率不代表每颗碎石都保留下来了，摆放前请绕到背面检查。

两张图均由团结引擎 1.10.4（2022.3.62t16）在同一机位渲染。IoU 是该角度的轮廓交并比。尚未在原版 Unity、URP、HDRP 或手机上验证性能。

自备模型时，先拿到同一个模型的两档 GLB，使用 [转换脚本](scripts/prepare_fbx.py) 生成含底色、法线图的 FBX 文件夹。将整个文件夹放到 Assets 下，右键选中该文件夹后使用 `Tools → Grounded Rock LOD → Build selected folder`。推荐在项目副本中运行，脚本会设置法线图的导入类型。

[实测结果](docs/results.md) · [操作步骤与排错](docs/workflow.md) · [智能体操作指引](SKILL.md)

## 换成自己的模型

装好依赖后可以离线运行样例。想自己生成时，在兼容的智能体中使用 Tripo Studio MCP。尚未连接时，复制下面的安装指令。

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

在浏览器里登录，先检查工具是否可用。提交云端任务前，确认输入和预计消耗的积分。不要在聊天中发送任何凭据。

[Tripo Studio MCP · 接入说明](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_b_readme_v1) · [AI 生成样例](NOTICE.md) · [JSON](docs/run.json)
