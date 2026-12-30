// Editor-only utility for a rigid, single-material FBX pair.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RockLOD
{
    public static class Pair
    {
        const string Sample = "Assets/RockLOD/Example";
        const string Menu = "Tools/Grounded Rock LOD/";
        const int FarLimit = 2400;

        static void Check(bool pass, string message)
        {
            if (!pass) throw new InvalidOperationException(message);
        }

        [MenuItem(Menu + "Build sample")]
        public static void SamplePair() => Selection.activeObject = Build(Sample);

        [MenuItem(Menu + "Build selected folder")]
        public static void SelectedPair()
        {
            var dir = AssetDatabase.GetAssetPath(Selection.activeObject);
            Check(dir.StartsWith("Assets/") && AssetDatabase.IsValidFolder(dir),
                  "Select a folder under Assets with Near and Far FBXs and maps.");
            Selection.activeObject = Build(dir);
        }

        static Texture2D Map(string path, bool normal)
        {
            var matches = new[] { ".png", ".jpg", ".jpeg" }.Select(ext => path + ext)
                .Where(File.Exists).ToArray();
            Check(matches.Length == 1, "Need exactly one PNG or JPEG at " + path);
            var importer = AssetImporter.GetAtPath(matches[0]) as TextureImporter;
            Check(importer, "Texture import failed " + path);
            if (normal && importer.textureType != TextureImporterType.NormalMap)
            {
                importer.textureType = TextureImporterType.NormalMap;
                importer.convertToNormalmap = false;
                importer.SaveAndReimport();
            }
            var image = AssetDatabase.LoadAssetAtPath<Texture2D>(matches[0]);
            Check(image, "Map failed to load " + path);
            return image;
        }

        static Renderer Load(Transform root, string folder, string name, Shader shader)
        {
            var path = folder + "/" + name;
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(path + ".fbx");
            Check(source, "Missing " + path + ".fbx");
            var copy = Object.Instantiate(source, root, false);
            copy.name = name;
            var renderers = copy.GetComponentsInChildren<MeshRenderer>();
            Check(renderers.Length == 1, "Supply one mesh in " + path);
            var renderer = renderers[0];
            var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
            Check(mesh && mesh.subMeshCount == 1 && mesh.HasVertexAttribute(
                UnityEngine.Rendering.VertexAttribute.TexCoord0), "Need one UV-mapped submesh.");
            var color = Map(path + "Color", false);
            var normal = Map(path + "Normal", true);
            var mat = new Material(shader) { name = name, mainTexture = color };
            mat.SetTexture("_BumpMap", normal);
            mat.EnableKeyword("_NORMALMAP");
            mat.SetFloat("_Glossiness", 0.09f);
            renderer.sharedMaterial = mat;
            return renderer;
        }

        public static long Triangles(Renderer r) =>
            r.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0) / 3;

        static void Validate(Renderer near, Renderer far)
        {
            var a = near.bounds;
            var b = far.bounds;
            var size = Mathf.Max(a.size.x, a.size.y, a.size.z);
            Check(size > 0 && Triangles(near) > Triangles(far) && Triangles(far) > 0 &&
                  Triangles(far) <= FarLimit, "Far mesh must be lighter and under the triangle cap.");
            Check(Mathf.Abs(a.min.y) < size * .005f && Mathf.Abs(b.min.y) < size * .005f,
                  "Recenter the ground pivot before import.");
            CheckFootprint(a, b);
        }

        // A stable XZ footprint prevents a visible shift against nearby rocks.
        static void CheckFootprint(Bounds a, Bounds b)
        {
            var left = Mathf.Max(a.min.x, b.min.x);
            var right = Mathf.Min(a.max.x, b.max.x);
            var back = Mathf.Max(a.min.z, b.min.z);
            var front = Mathf.Min(a.max.z, b.max.z);
            var intersection = Mathf.Max(0, right - left) * Mathf.Max(0, front - back);
            var union = a.size.x * a.size.z + b.size.x * b.size.z - intersection;
            var overlap = union > 0 ? intersection / union : 0;
            Check(overlap >= .95f, "Far footprint overlaps less than 95% of the combined bounds.");
            Check(Mathf.Abs(a.max.y - b.max.y) <= .03f * a.size.y, "Peak height shifted over 3%.");
            Debug.Log("Rock footprint intersection / union = " + overlap.ToString("F4"));
        }

        public static GameObject Build(string folder)
        {
            Check(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null,
                  "This sample material expects the Built-in Render Pipeline.");
            var shader = Shader.Find("Standard");
            Check(shader, "Standard shader unavailable.");
            var root = new GameObject("RockLOD");
            try
            {
                var a = Load(root.transform, folder, "Near", shader);
                var b = Load(root.transform, folder, "Far", shader);
                Validate(a, b);
                var lod = root.AddComponent<LODGroup>();
                lod.SetLODs(new[] { new LOD(.35f, new[] { a }), new LOD(.015f, new[] { b }) });
                lod.RecalculateBounds();
                // Optional coarse obstacle for static level dressing. Never use the high LOD for physics.
                var obstacle = b.gameObject.AddComponent<MeshCollider>();
                obstacle.sharedMesh = b.GetComponent<MeshFilter>().sharedMesh;
                var target = AssetDatabase.GenerateUniqueAssetPath(folder + "/RockLOD");
                Check(AssetDatabase.CreateFolder(folder, Path.GetFileName(target)) != "",
                      "Could not create the prefab output directory.");
                AssetDatabase.CreateAsset(a.sharedMaterial, target + "/Near.mat");
                AssetDatabase.CreateAsset(b.sharedMaterial, target + "/Far.mat");
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, target + "/RockLOD.prefab");
                Check(prefab, "Prefab save failed.");
                AssetDatabase.SaveAssets();
                Debug.Log("RockLOD saved " + target + " (" + Triangles(a) + " / " + Triangles(b) + " triangles)");
                return prefab;
            }
            finally
            {
                foreach (var r in root.GetComponentsInChildren<MeshRenderer>())
                    if (r.sharedMaterial && !EditorUtility.IsPersistent(r.sharedMaterial))
                        Object.DestroyImmediate(r.sharedMaterial);
                Object.DestroyImmediate(root);
            }
        }

        // Integration check. This never edits the user's scene or an existing prefab.
        public static void Verify()
        {
            var asset = Build(Sample);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GetAssetPath(asset));
            var instance = Object.Instantiate(prefab);
            try
            {
                var lod = instance.GetComponent<LODGroup>();
                Check(lod && lod.lodCount == 2, "Expected two LODs after saving.");
                var pair = lod.GetLODs().Select(x => x.renderers.Single()).ToArray();
                Validate(pair[0], pair[1]);
                foreach (var r in pair)
                    Check(r.sharedMaterial.mainTexture && r.sharedMaterial.GetTexture("_BumpMap"),
                          "Color or normal lost on reload.");
                var obstacle = instance.GetComponentInChildren<MeshCollider>();
                Check(obstacle && obstacle.sharedMesh == pair[1].GetComponent<MeshFilter>().sharedMesh,
                      "Static collider must use the reduced mesh.");
                var shifted = pair[1].bounds;
                shifted.center += Vector3.right * shifted.size.x;
                bool badFootprint = false;
                try { CheckFootprint(pair[0].bounds, shifted); }
                catch (InvalidOperationException) { badFootprint = true; }
                Check(badFootprint, "Shifted footprint passed.");
                pair[1].transform.position += Vector3.up * pair[0].bounds.size.y;
                bool rejected = false;
                try { Validate(pair[0], pair[1]); }
                catch (InvalidOperationException) { rejected = true; }
                Check(rejected, "A lifted far mesh should fail.");
                Debug.Log("PAIR PASS RockLOD near=" + Triangles(pair[0]) +
                          " far=" + Triangles(pair[1]) + " maps=ok lifted=rejected" +
                          " size=" + pair[0].bounds.size.ToString("F4"));
            }
            finally { Object.DestroyImmediate(instance); }
        }
    }
}
