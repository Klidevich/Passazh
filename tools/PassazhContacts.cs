using System;
using System.Collections.Generic;
using System.Linq;
using EFT.Ballistics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using V = UnityEngine.Vector3;

internal static class PassazhContacts
{
    const string MeshFile = "Assets/Maps/passazh/ContactGeometry.asset";
    static string PathOf(Transform t) => t.parent ? PathOf(t.parent) + "/" + t.name : t.name;

    static Mesh Save(Mesh mesh)
    {
        if (AssetDatabase.LoadMainAssetAtPath(MeshFile))
            AssetDatabase.AddObjectToAsset(mesh, MeshFile);
        else AssetDatabase.CreateAsset(mesh, MeshFile);
        return mesh;
    }

    // Only the top and the vertical skirts of each slab were collidable.
    // Copy the actual triangulated footprint to the underside. This retains
    // shafts, courtyards, angled walls and the existing ballistic material.
    static void CloseSlab(MeshCollider hit)
    {
        var src = hit.sharedMesh;
        var points = src.vertices;
        var tris = src.triangles;
        var solid = new List<V>(points);
        var closed = new List<int>(tris);
        var tr = hit.transform;
        var offset = tr.InverseTransformVector(V.down * .16f);
        for (int i = 0; i < tris.Length; i += 3)
        {
            int a = tris[i], b = tris[i + 1], c = tris[i + 2];
            V normal = V.Cross(points[b] - points[a], points[c] - points[a]).normalized;
            if (tr.TransformDirection(normal).y < .999f) continue;
            // The cross hall's ramps and upper landing already have an underside.
            if (src.name == "1:02|1:02|floor" && tr.TransformPoint(points[a]).y > .01f) continue;
            closed.Add(solid.Count);
            closed.Add(solid.Count + 1);
            closed.Add(solid.Count + 2);
            solid.Add(points[c] + offset);
            solid.Add(points[b] + offset);
            solid.Add(points[a] + offset);
        }
        if (closed.Count == tris.Length) throw new InvalidOperationException("No slab top " + src.name);
        hit.sharedMesh = Save(new Mesh {
            name = src.name + " solid", indexFormat = src.indexFormat,
            vertices = solid.ToArray(), triangles = closed.ToArray()
        });
    }

    static void Steel(GameObject obj)
    {
        obj.layer = LayerMask.NameToLayer("Terrain");
        var material = obj.AddComponent<BallisticCollider>();
        material._typeOfMaterial = MaterialType.MetalThin;
        material.SurfaceSound = BaseBallistic.ESurfaceSound.MetalThin;
    }

    static void SteelBox(Transform parent, string name, V center, V size, Quaternion rotation)
    {
        var obj = new GameObject(name);
        obj.transform.SetPositionAndRotation(center, rotation);
        obj.transform.SetParent(parent, true);
        obj.AddComponent<BoxCollider>().size = size;
        Steel(obj);
    }

    // The local +X end of the open Gazelle includes the swung door. The
    // bumper ends at 0.389 of the 6.2 m envelope behind the placement pivot.
    static void OpenVan(Transform root)
    {
        var body = root.GetComponentsInChildren<BoxCollider>().OrderByDescending(c => c.size.x).ToArray();
        if (body.Length != 2 || body[0].bounds.size.x < 5.9f)
            throw new InvalidOperationException("Unexpected van " + root.name);
        V pivot = body[0].bounds.center;
        pivot.y = 0;
        var rot = Quaternion.Euler(0, 180, 0);
        // Keep the front bumper fixed. Do not box in the space behind the left door.
        var lower = body[0];
        V size = lower.size;
        float cut = lower.bounds.size.x * .5f - 2.405f;
        size.x -= cut / Mathf.Abs(lower.transform.lossyScale.x);
        lower.size = size;
        lower.center += lower.transform.InverseTransformVector(rot * (V.left * (.5f * cut)));
        V hinge = new V(2.34f, 1.35f, .819f), edge = new V(3.075f, 1.35f, .408f);
        SteelBox(root, "Open rear door", pivot + rot * ((hinge + edge) * .5f),
            new V((edge - hinge).magnitude, 1.57f, .061f), rot * Quaternion.FromToRotation(V.right, edge - hinge));
    }

    // The former press placeholder had a low, wide collider. The actual
    // scale consists of a foot plate, a column, and a raised round dial.
    static void ScaleBody(MeshFilter placeholder, BoxCollider anchor)
    {
        placeholder.GetComponent<MeshCollider>().enabled = false;
        anchor.enabled = false;
        var bounds = placeholder.GetComponent<Renderer>().bounds;
        V origin = new V(bounds.center.x, bounds.min.y, bounds.center.z);
        bool rotated = placeholder.sharedMesh.name.StartsWith("a:16-");
        V dims = rotated ? new V(1.2371f, 1.6376f, .6942f) : new V(1.39f, 1.84f, .78f);
        var rot = Quaternion.Euler(0, rotated ? 270 : 0, 0);
        void Part(string name, V center, V size) => SteelBox(placeholder.transform.parent, name,
            origin + rot * V.Scale(center, dims), V.Scale(size, dims), rot);
        Part("Platform", new V(-.01f, .04f, 0), new V(.96f, .08f, .96f));
        Part("Column", new V(.374f, .336f, 0), new V(.162f, .57f, .80f));
        Part("Dial", new V(.369f, .809f, 0), new V(.166f, .374f, .80f));
    }

    // Each missing carton left two crossed strips and a vertical label.
    // Match all three boxes as a group. Keep the adjacent loose papers
    // and the original vertex layout used by the printed sheets at the bar.
    static int Paper(MeshFilter f)
    {
        var m = f.sharedMesh;
        if (m.subMeshCount != 1 || m.vertexCount % 36 != 0) return 0;
        V[] v = m.vertices;
        var boxes = new Bounds[v.Length / 36];
        for (int i = 0; i < v.Length; i++) {
            V p = f.transform.TransformPoint(v[i]);
            if (i % 36 == 0) boxes[i / 36] = new Bounds(p, V.zero);
            else boxes[i / 36].Encapsulate(p);
        }
        var omit = new HashSet<int>();
        for (int i = 0; i + 2 < boxes.Length; i++) {
            Bounds a = boxes[i], b = boxes[i + 1], label = boxes[i + 2];
            if (Mathf.Abs(a.size.y - .003f) > .0001f || Mathf.Abs(b.size.y - .003f) > .0001f ||
                Mathf.Abs(label.size.y - .070f) > .0001f ||
                Mathf.Abs(label.min.y - a.min.y + .1584f) > .0002f ||
                (a.center - b.center).sqrMagnitude > .00001f ||
                (label.center - a.center).sqrMagnitude > .08f) continue;
            omit.Add(i); omit.Add(i + 1); omit.Add(i + 2);
        }
        if (omit.Count == 0) return 0;
        var copy = UnityEngine.Object.Instantiate(m);
        copy.name = m.name;
        copy.triangles = m.triangles.Where(i => !omit.Contains(i / 36)).ToArray();
        f.sharedMesh = Save(copy);
        return omit.Count / 3;
    }

    // The strand ran beyond the concrete plinth at the height of its top.
    // End the free tail at the last full ring still supported by the plinth.
    static void Cable(MeshFilter f)
    {
        var src = f.sharedMesh;
        var vertices = src.vertices;
        var tri = src.triangles;
        var keep = new List<int>();
        for (int j = 0; j < tri.Length; j += 3) {
            V center = (vertices[tri[j]] + vertices[tri[j + 1]] + vertices[tri[j + 2]]) / 3;
            if (f.transform.TransformPoint(center).z < -12.45f) continue;
            keep.AddRange(new[] {tri[j], tri[j + 1], tri[j + 2]});
        }
        if (keep.Count == 0 || keep.Count == tri.Length) throw new InvalidOperationException("Cable changed");
        var copy = UnityEngine.Object.Instantiate(src);
        copy.name = src.name;
        copy.triangles = keep.ToArray();
        f.sharedMesh = Save(copy);
    }

    // The old machines were replaced, but their buttons and vent slats
    // are in separate, spatially batched meshes. Remove only faces in the
    // narrow control strips of disabled 1.58 x 0.96 m machine placeholders.
    static int Controls(Transform[] objects)
    {
        var strips = new List<Bounds>();
        foreach (var t in objects) {
            if (!t.TryGetComponent<MeshFilter>(out var f) || !f.sharedMesh || f.sharedMesh.vertexCount != 1116 ||
                !f.sharedMesh.name.EndsWith("|part") || !t.TryGetComponent<MeshRenderer>(out var r) || r.enabled)
                continue;
            Bounds b = r.bounds;
            bool along = b.size.x > b.size.z;
            if (Mathf.Abs(Mathf.Max(b.size.x, b.size.z) - 1.58f) > .001f ||
                Mathf.Abs(Mathf.Min(b.size.x, b.size.z) - .96f) > .001f) continue;
            V side = along ? V.forward : V.right;
            V center = new V(b.center.x, b.min.y + .68f, b.center.z);
            V size = along ? new V(.365f, .72f, .10f) : new V(.10f, .72f, .365f);
            strips.Add(new Bounds(center + .528f * side, size));
            strips.Add(new Bounds(center - .528f * side, size));
        }
        int panels = 0;
        foreach (var t in objects) {
            if (!t.TryGetComponent<MeshFilter>(out var f) || !f.sharedMesh) continue;
            var m = f.sharedMesh;
            if (!(m.name.StartsWith("13_iron_") || m.name.StartsWith("13_green_") ||
                  m.name.StartsWith("13_rust_") || m.name.StartsWith("13_zinc_"))) continue;
            V[] pts = m.vertices.Select(t.TransformPoint).ToArray();
            int[] tri = m.triangles;
            var keep = new List<int>();
            for (int j = 0; j < tri.Length; j += 3) {
                int a = tri[j], b = tri[j+1], c = tri[j+2];
                if (strips.Exists(s => s.Contains(pts[a]) && s.Contains(pts[b]) && s.Contains(pts[c]))) continue;
                keep.Add(a); keep.Add(b); keep.Add(c);
            }
            if (keep.Count == tri.Length) continue;
            if (m.name.StartsWith("13_iron_")) panels += (tri.Length - keep.Count) / 36;
            if (keep.Count == 0) {
                t.GetComponent<Renderer>().enabled = false;
                continue;
            }
            var clean = UnityEngine.Object.Instantiate(m);
            clean.name = m.name;
            clean.triangles = keep.ToArray();
            f.sharedMesh = Save(clean);
        }
        return panels;
    }

    static void Navigation()
    {
        var bounds = new Bounds(new V(0, 4, 0), new V(150, 24, 150));
        Physics.SyncTransforms();
        var sources = new List<NavMeshBuildSource>();
        var mask = LayerMask.GetMask("Terrain", "LowPolyCollider", "DoorLowPolyCollider");
        UnityEngine.AI.NavMeshBuilder.CollectSources(bounds, ~0, NavMeshCollectGeometry.PhysicsColliders, 0,
            new List<NavMeshBuildMarkup>(), sources);
        sources.RemoveAll(item => {
            var c = item.component as Collider;
            if (!c || (mask & (1 << c.gameObject.layer)) == 0 || !c.enabled || c.isTrigger || !c.gameObject.activeInHierarchy ||
                c.GetComponentInParent<EFT.Interactive.Door>()) return true;
            var path = PathOf(c.transform);
            // Preserve the original bake exclusions for moving doors and two narrow decorative jambs.
            return path.Contains("/Д170 ") || path.Contains("/Д171 ") ||
                (c.name == "door" && (path.Contains("/Д098 ") || path.Contains("/Д156 ")));
        });
        var settings = NavMesh.GetSettingsByID(0);
        settings.agentRadius = .30f;
        settings.agentHeight = 1.77f;
        settings.agentSlope = 46;
        settings.agentClimb = .32f;
        settings.minRegionArea = 1.5f;
        settings.overrideVoxelSize = true;
        // With the market posts present the old grid exhausted the path
        // search on long cross-map routes to the tyre shop. Keep agent size.
        settings.voxelSize = .1025f;
        settings.overrideTileSize = true;
        settings.tileSize = 320;
        var baked = UnityEngine.AI.NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, V.zero, Quaternion.identity);
        if (!baked) throw new InvalidOperationException("Navigation bake failed");
        const string file = "Assets/Maps/passazh/Navigation128.asset";
        var old = AssetDatabase.LoadAssetAtPath<NavMeshData>(file);
        if (!old) throw new InvalidOperationException("Missing navigation asset");
        NavMesh.RemoveAllNavMeshData();
        baked.name = old.name;
        EditorUtility.CopySerialized(baked, old);
        EditorUtility.SetDirty(old);
        NavMesh.AddNavMeshData(old);
        var path = new NavMeshPath();
        if (!NavMesh.CalculatePath(new V(37, .05f, 4.4f), new V(41, .05f, 4.4f), 1, path) ||
            path.status != NavMeshPathStatus.PathComplete || !path.corners.Any(v => v.z < 3.75f))
            throw new InvalidOperationException("Bad path around the post office cart");
    }

    public static void Apply(Scene scene)
    {
        if (AssetDatabase.LoadMainAssetAtPath(MeshFile))
            throw new InvalidOperationException("Use a fresh build copy of the scene.");
        var objects = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
        int covers = 0, vans = 0, scales = 0, clutter = 0, cartons = 0, cables = 0;
        var decks = new List<MeshCollider>();
        var weights = objects.Where(t => t.name.EndsWith(" · Old_Mechanical_Weigh"))
            .Select(t => t.GetComponent<BoxCollider>()).Where(c => c).ToArray();
        foreach (var t in objects) {
            if (t.name.EndsWith("Bag_cement_01") && t.TryGetComponent<BoxCollider>(out var bag)) {
                var size = bag.size;
                float height = .145f / Mathf.Abs(t.lossyScale.y);
                bag.center += V.up * ((height - size.y) * .5f);
                bag.size = new V(size.x, height, size.z);
            }
            if (t.name == "Contact s:09-02 service" || t.name == "Contact s:09-03 service") {
                OpenVan(t); vans++;
            }
            if (t.name == "V19_s:02_0012 · trolley_util" || t.name == "V19_s:02_0014 · cardboard_box") {
                if (!t.TryGetComponent<BoxCollider>(out var c) || !c.enabled) throw new InvalidOperationException(t.name);
                t.gameObject.layer = LayerMask.NameToLayer("LowPolyCollider");
                clutter++;
            }
            if (!t.TryGetComponent<MeshFilter>(out var f) || !f.sharedMesh) continue;
            string key = f.sharedMesh.name;
            if (key == "a:04-04|a:04|part" || key == "a:17-02|a:17|part" || key == "a:17-03|a:17|part") {
                // Low sacks replacing tall placeholder blocks.
                var old = f.GetComponent<MeshCollider>();
                var shape = UnityEngine.Object.Instantiate(old.sharedMesh);
                var v = shape.vertices;
                for (int i = 0; i < v.Length; i++) {
                    var world = t.TransformPoint(v[i]);
                    world.y *= .18f / .56f;
                    v[i] = t.InverseTransformPoint(world);
                }
                shape.vertices = v;
                shape.RecalculateBounds();
                old.sharedMesh = Save(shape);
            }
            if ((key.EndsWith("|floor") || key.EndsWith("|cap")) &&
                t.TryGetComponent<MeshCollider>(out var slab) && slab.enabled) {
                decks.Add(slab);
            }
            // The individual posts and rails belong to these meshes. Their
            // combined bounds would block the whole market and several exits.
            if (key == "site-fence|s:00|line" || (key.StartsWith("s:14-") && key.EndsWith("|s:14|top")) ||
                key == "s:15-04|s:15|part" || key == "s:15-04|s:15|top") {
                t.gameObject.AddComponent<MeshCollider>().sharedMesh = f.sharedMesh;
                Steel(t.gameObject);
                covers++;
            }
            if (key == "s:10-11|s:10|part" || key == "1:06-01|1:06|part" || key == "a:16-01|a:16|part") {
                var center = f.GetComponent<Renderer>().bounds.center;
                ScaleBody(f, weights.Single(c => c.enabled && (c.bounds.center - center).sqrMagnitude < 1));
                scales++;
            }
            if (key.EndsWith("|paper08")) cartons += Paper(f);
            if (key == "47trim|Площадка связиста|cast") { Cable(f); cables++; }
        }
        int panels = Controls(objects);
        Debug.Log($"PASSAZH CONTROL PANELS removed={panels}");
        int slabs = decks.Count;
        Debug.Log($"PASSAZH CONTACTS slabs={slabs} covers={covers} vans={vans} scales={scales} clutter={clutter} cartons={cartons} cables={cables}");
        if (slabs != 234 || covers != 19 || vans != 2 || scales != 3 || clutter != 2 || cartons != 86 || cables != 1 || panels != 18)
            throw new InvalidOperationException("Unexpected scene geometry");
        Navigation();
        // The extra downward triangles only affect physics, not walkable surfaces.
        foreach (var slab in decks) CloseSlab(slab);
        EditorSceneManager.MarkSceneDirty(scene);
    }
}
