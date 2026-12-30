// Batch-mode only. See the local camera comparison in the README.
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using System.IO;
using System.Linq;

namespace RockLOD
{
public static class Capture
{
    public static void Run()
    {
        if (!Application.isBatchMode || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
            throw new System.InvalidOperationException("Run in a fresh project, in batch mode with graphics.");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Pair.Verify();
        Render("RockLOD", Pair.Build("Assets/RockLOD/Example"), 2.4f, 30f);
    }

    static void Render(string id, GameObject prefab, float size, float angle)
    {
        var output = Path.GetFullPath(Application.dataPath + "/../LODPreviews/" + id);
        Directory.CreateDirectory(output);
        var prop = Object.Instantiate(prefab);
        var group = prop.GetComponent<LODGroup>();
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.transform.localScale = Vector3.one * size * 3;
        floor.transform.position = Vector3.down * .002f;
        floor.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Standard")) {color = new Color(.15f,.21f,.30f)};
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.shadows = LightShadows.Soft;
        sun.intensity = 1.08f;
        sun.transform.rotation = Quaternion.Euler(50, angle-50,0);
        var fill = new GameObject("Rim").AddComponent<Light>();
        fill.type = LightType.Directional;
        fill.intensity = .45f;
        fill.color = new Color(.86f,.90f,1f);
        fill.transform.rotation = Quaternion.Euler(35, angle+85,0);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.49f, .49f, .53f);
        QualitySettings.shadows = ShadowQuality.All;
        QualitySettings.shadowDistance = 35;
        var camera = new GameObject("Camera").AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = .62f * size;
        var look = prop.GetComponentsInChildren<Renderer>().First().bounds.center;
        camera.transform.rotation = Quaternion.Euler(20, angle,0);
        camera.transform.position = look - camera.transform.forward * size * 5;
        var target = new RenderTexture(900,780,24,RenderTextureFormat.ARGB32);
        target.antiAliasing = 4;
        camera.targetTexture=target;
        var cpu = new Texture2D(900,780,TextureFormat.RGBA32,false);
        for (int i=0; i<2;i++)
        {
            group.ForceLOD(i);
            camera.Render();
            RenderTexture.active=target;
            cpu.ReadPixels(new Rect(0,0,900,780),0,0);
            cpu.Apply();
            File.WriteAllBytes(Path.Combine(output,id+"-lod"+i+".jpg"),cpu.EncodeToJPG(95));
            RenderTexture.active=null;
        }
        // Compare opaque silhouettes without shadows or floor pixels.
        floor.SetActive(false);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.clear;
        Color32[] first = null;
        for (int i = 0; i < 2; ++i)
        {
            group.ForceLOD(i);
            camera.Render();
            RenderTexture.active = target;
            cpu.ReadPixels(new Rect(0, 0, 900, 780), 0, 0);
            cpu.Apply();
            RenderTexture.active = null;
            var pixels = cpu.GetPixels32();
            if (i == 0) { first = pixels; continue; }
            int intersection = 0, union = 0;
            for (int j = 0; j < pixels.Length; ++j)
            {
                var x = first[j].a >= 128;
                var y = pixels[j].a >= 128;
                if (x || y) union++;
                if (x && y) intersection++;
            }
            if (union == 0 || union == pixels.Length)
                throw new System.Exception("Invalid mask. Check graphics device and background alpha.");
            var ratio = intersection / (float)union;
            Debug.Log(id + " silhouette=" + ratio.ToString("F5") + " pixels=" + intersection + "/" + union);
            if (ratio < .95f) throw new System.Exception("Silhouette mismatch exceeds 5%.");
        }
        camera.targetTexture=null;
        Object.DestroyImmediate(target);
        Object.DestroyImmediate(cpu);
        foreach(var o in new[]{prop,camera.gameObject,floor,sun.gameObject,fill.gameObject}) Object.DestroyImmediate(o);
    }
}
}
