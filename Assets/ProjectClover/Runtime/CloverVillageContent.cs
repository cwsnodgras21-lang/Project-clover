using System.Collections.Generic;
using UnityEngine;

namespace ProjectClover
{
    public static class CloverVillageContent
    {
        static readonly Color Berry = new(0.78f, 0.28f, 0.38f);
        static readonly Color Leaf = new(0.45f, 0.62f, 0.34f);
        static readonly Color Cream = new(0.98f, 0.94f, 0.86f);
        static readonly Color Cocoa = new(0.41f, 0.32f, 0.24f);
        static readonly Color Blossom = new(0.91f, 0.66f, 0.73f);
        static readonly Color Timber = new(0.72f, 0.52f, 0.32f);

        public static void PlaceIfMissing()
        {
            if (GameObject.Find("Garden Gate")) return;
            var material = Object.FindFirstObjectByType<MeshRenderer>()?.sharedMaterial;
            var player = Object.FindFirstObjectByType<CloverPlayerController>();
            if (!material || !player) return;
            var root = new GameObject("Village Errands").transform;
            var spots = new[] { new Vector3(16.5f, .15f, 5.2f), new Vector3(18.2f, .15f, 7.4f), new Vector3(20.4f, .15f, 5.8f) };
            var bush = Template("BushRose");
            if (!bush)
                foreach (var spot in spots) Hedge(spot, material, root);
            for (var i = 0; i < 3; i++)
            {
                var berry = new GameObject($"village-berry-{i + 1}");
                berry.transform.SetParent(root, false);
                berry.transform.position = new Vector3(16.8f + i * 1.7f, .35f, 6.2f + (i == 1 ? 1.1f : 0f));
                AddMesh(berry, Cluster(Berry, Leaf), material);
                var trigger = berry.AddComponent<SphereCollider>();
                trigger.center = new Vector3(0f, .2f, 0f);
                trigger.radius = .45f;
                trigger.isTrigger = true;
                berry.AddComponent<CloverCollectible>().collectibleId = berry.name;
            }
            var pip = new GameObject("Pip • berry hedge");
            pip.transform.SetParent(root, false);
            pip.transform.position = new Vector3(17.2f, .08f, 3.4f);
            AddMesh(pip, Neighbor(), material);
            var body = pip.AddComponent<CapsuleCollider>();
            body.center = new Vector3(0f, .7f, 0f);
            body.height = 1.4f;
            body.radius = .35f;
            var neighbor = pip.AddComponent<CloverNeighbor>();
            var ribbon = new GameObject("Berry Ribbon Reward");
            ribbon.transform.SetParent(player.transform, false);
            ribbon.transform.localPosition = new Vector3(.15f, 2.15f, -.2f);
            ribbon.transform.localScale = Vector3.one * .45f;
            AddMesh(ribbon, Cluster(Blossom, Cream), material);
            ribbon.SetActive(false);
            neighbor.rewardVisual = ribbon;
            var gate = new GameObject("Garden Gate");
            gate.transform.SetParent(root, false);
            gate.transform.position = new Vector3(6f, 0f, 16.6f);
            AddMesh(gate, Gate(), material);
            var block = gate.AddComponent<BoxCollider>();
            block.center = new Vector3(0f, .8f, 0f);
            block.size = new Vector3(3.2f, 1.6f, .35f);
            var approach = new GameObject("Garden Gate Approach");
            approach.transform.SetParent(gate.transform, false);
            approach.transform.localPosition = new Vector3(0f, .6f, -1.1f);
            var feel = approach.AddComponent<BoxCollider>();
            feel.isTrigger = true;
            feel.size = new Vector3(3.4f, 1.6f, 1.2f);
            approach.AddComponent<CloverGate>();
            Dress(root, spots, bush);
        }

        static void Dress(Transform root, Vector3[] hedgeSpots, GameObject bush)
        {
            var white = Template("BushWhite");
            var rose = Template("FlowersRose");
            var lavender = Template("FlowersLavender");
            var whiteFlowers = Template("FlowersWhite");
            var grass = Template("GrassClump");
            var stone = Template("SteppingStone");
            var fence = Template("Fence");
            var lantern = Template("Lantern");
            var rock = Template("RockMoss");
            var blossom = Template("TreeBlossom");
            var green = Template("TreeGreen");
            for (var i = 0; i < hedgeSpots.Length; i++)
            {
                var spot = hedgeSpots[i];
                Spawn(bush, spot, 20f * i, 1.15f, root);
                Spawn(i == 1 ? white : bush, spot + new Vector3(.85f, -.05f, .4f), 40f + i * 15f, .8f, root);
                Spawn(rose, spot + new Vector3(-.7f, -.05f, .55f), i * 25f, .9f, root);
                Spawn(grass, spot + new Vector3(.2f, -.06f, -.7f), i * 30f, 1f, root);
            }
            for (var i = 0; i < 5; i++)
            {
                var t = i / 4f;
                Spawn(stone, Vector3.Lerp(new Vector3(18.6f, .1f, 7.6f), new Vector3(17.3f, .1f, 4.15f), t), 15f + i * 20f, .9f, root);
            }
            for (var i = 0; i < 8; i++)
            {
                var t = i / 7f;
                Spawn(stone, Vector3.Lerp(new Vector3(2.1f, .1f, 8.2f), new Vector3(6f, .1f, 15.3f), t), i * 18f, .95f, root);
                if (i % 2 == 0) Spawn(grass, Vector3.Lerp(new Vector3(2.8f, .06f, 8.5f), new Vector3(6.7f, .06f, 15.1f), t), i * 12f, .85f, root);
            }
            Spawn(whiteFlowers, new Vector3(4.4f, .08f, 15.5f), 10f, .9f, root);
            Spawn(lavender, new Vector3(7.5f, .08f, 15.6f), -15f, .9f, root);
            Spawn(fence, new Vector3(3.3f, 0f, 16.6f), 0f, 1f, root);
            Spawn(fence, new Vector3(8.7f, 0f, 16.6f), 0f, 1f, root);
            Spawn(lantern, new Vector3(8.15f, 0f, 15.7f), 0f, .85f, root);
            Spawn(blossom, new Vector3(3.2f, 0f, 17.5f), 25f, 1.05f, root);
            Spawn(green, new Vector3(14.8f, 0f, 8.4f), 40f, 1.1f, root);
            for (var i = 0; i < 6; i++)
            {
                var z = -1f + i * 2.3f;
                Spawn(i % 2 == 0 ? whiteFlowers : lavender, new Vector3(11.6f, .08f, z), i * 22f, .85f, root);
                Spawn(i % 3 == 0 ? rock : grass, new Vector3(12.5f, .06f, z + .6f), i * 17f, i % 3 == 0 ? .7f : .9f, root);
            }
        }

        static GameObject Template(string name)
        {
            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (transform.name != name) continue;
                if (transform.parent && transform.parent.name == "Village Errands") continue;
                return transform.gameObject;
            }
            return null;
        }

        static void Spawn(GameObject template, Vector3 position, float yaw, float scale, Transform parent)
        {
            if (!template) return;
            var copy = Object.Instantiate(template, position, Quaternion.Euler(0f, yaw, 0f), parent);
            copy.name = template.name;
            copy.transform.localScale = Vector3.one * scale;
        }

        static void Hedge(Vector3 spot, Material material, Transform parent)
        {
            var hedge = new GameObject("Berry Hedge");
            hedge.transform.SetParent(parent, false);
            hedge.transform.position = spot;
            AddMesh(hedge, Cluster(Leaf, new Color(0.32f, 0.48f, 0.28f)), material);
            hedge.transform.localScale = Vector3.one * 1.6f;
        }

        static void AddMesh(GameObject go, Mesh mesh, Material material)
        {
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        static Mesh Cluster(Color fruit, Color leaf)
        {
            var mesh = new Mesh { name = "Cluster" };
            var vertices = new List<Vector3>();
            var colors = new List<Color>();
            var triangles = new List<int>();
            AddBall(vertices, colors, triangles, Vector3.up * .15f, .16f, leaf);
            AddBall(vertices, colors, triangles, new Vector3(-.12f, .28f, 0f), .12f, fruit);
            AddBall(vertices, colors, triangles, new Vector3(.12f, .3f, .04f), .11f, fruit);
            AddBall(vertices, colors, triangles, new Vector3(0f, .34f, -.12f), .1f, fruit);
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh Neighbor()
        {
            var mesh = new Mesh { name = "Pip" };
            var vertices = new List<Vector3>();
            var colors = new List<Color>();
            var triangles = new List<int>();
            AddBall(vertices, colors, triangles, new Vector3(0f, .42f, 0f), .34f, Cream);
            AddBall(vertices, colors, triangles, new Vector3(0f, .48f, .22f), .14f, Blossom);
            AddBall(vertices, colors, triangles, new Vector3(-.16f, .22f, .08f), .1f, Cream);
            AddBall(vertices, colors, triangles, new Vector3(.16f, .22f, .08f), .1f, Cream);
            AddBall(vertices, colors, triangles, new Vector3(0f, .92f, .04f), .26f, Cream);
            AddBall(vertices, colors, triangles, new Vector3(-.16f, 1.12f, 0f), .1f, Cream);
            AddBall(vertices, colors, triangles, new Vector3(.16f, 1.12f, 0f), .1f, Cream);
            AddBall(vertices, colors, triangles, new Vector3(0f, .96f, .24f), .07f, new Color(0.86f, 0.55f, 0.28f));
            AddBall(vertices, colors, triangles, new Vector3(-.08f, 1.02f, .2f), .035f, Cocoa);
            AddBall(vertices, colors, triangles, new Vector3(.08f, 1.02f, .2f), .035f, Cocoa);
            AddBall(vertices, colors, triangles, new Vector3(0f, .78f, .18f), .08f, Leaf);
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh Gate()
        {
            var mesh = new Mesh { name = "Gate" };
            var vertices = new List<Vector3>();
            var colors = new List<Color>();
            var triangles = new List<int>();
            AddBox(vertices, colors, triangles, new Vector3(-1.35f, .7f, 0f), new Vector3(.16f, 1.4f, .16f), Timber);
            AddBox(vertices, colors, triangles, new Vector3(1.35f, .7f, 0f), new Vector3(.16f, 1.4f, .16f), Timber);
            AddBox(vertices, colors, triangles, new Vector3(0f, .4f, 0f), new Vector3(2.5f, .14f, .08f), Timber);
            AddBox(vertices, colors, triangles, new Vector3(0f, .85f, 0f), new Vector3(2.5f, .14f, .08f), Timber);
            AddBox(vertices, colors, triangles, new Vector3(0f, 1.25f, 0f), new Vector3(2.5f, .14f, .08f), Timber);
            AddBox(vertices, colors, triangles, new Vector3(0f, 1.7f, .04f), new Vector3(1.3f, .42f, .06f), Cream);
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        static void AddBall(List<Vector3> vertices, List<Color> colors, List<int> triangles, Vector3 center, float radius, Color color)
        {
            const int seg = 8;
            const int rings = 6;
            var start = vertices.Count;
            for (var y = 0; y <= rings; y++)
            {
                var phi = y / (float)rings * Mathf.PI;
                for (var x = 0; x <= seg; x++)
                {
                    var theta = x / (float)seg * Mathf.PI * 2f;
                    vertices.Add(center + new Vector3(Mathf.Sin(phi) * Mathf.Cos(theta), Mathf.Cos(phi), Mathf.Sin(phi) * Mathf.Sin(theta)) * radius);
                    colors.Add(color);
                }
            }
            for (var y = 0; y < rings; y++)
            for (var x = 0; x < seg; x++)
            {
                var i = start + y * (seg + 1) + x;
                triangles.Add(i);
                triangles.Add(i + seg + 1);
                triangles.Add(i + 1);
                triangles.Add(i + 1);
                triangles.Add(i + seg + 1);
                triangles.Add(i + seg + 2);
            }
        }

        static void AddBox(List<Vector3> vertices, List<Color> colors, List<int> triangles, Vector3 center, Vector3 size, Color color)
        {
            var start = vertices.Count;
            var half = size * .5f;
            Vector3[] corners =
            {
                new(-1, -1, -1), new(1, -1, -1), new(1, -1, 1), new(-1, -1, 1),
                new(-1, 1, -1), new(1, 1, -1), new(1, 1, 1), new(-1, 1, 1)
            };
            for (var i = 0; i < corners.Length; i++)
            {
                vertices.Add(center + Vector3.Scale(corners[i], half));
                colors.Add(color);
            }
            int[] faces = { 0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7, 0, 1, 5, 0, 5, 4, 3, 6, 2, 3, 7, 6, 0, 4, 7, 0, 7, 3, 1, 2, 6, 1, 6, 5 };
            for (var i = 0; i < faces.Length; i++) triangles.Add(start + faces[i]);
        }
    }
}
