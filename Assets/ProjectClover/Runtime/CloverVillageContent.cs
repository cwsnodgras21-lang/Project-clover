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
            foreach (var spot in new[] { new Vector3(16.5f, .15f, 5.2f), new Vector3(18.2f, .15f, 7.4f), new Vector3(20.4f, .15f, 5.8f) })
                Hedge(spot, material, root);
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
            AddBall(vertices, colors, triangles, new Vector3(0f, .55f, 0f), .38f, Cream);
            AddBall(vertices, colors, triangles, new Vector3(0f, .62f, .22f), .16f, Blossom);
            AddBall(vertices, colors, triangles, new Vector3(0f, 1.05f, .05f), .28f, Cream);
            AddBall(vertices, colors, triangles, new Vector3(0f, 1.08f, .28f), .08f, new Color(0.86f, 0.55f, 0.28f));
            AddBall(vertices, colors, triangles, new Vector3(-.1f, 1.14f, .22f), .04f, Cocoa);
            AddBall(vertices, colors, triangles, new Vector3(.1f, 1.14f, .22f), .04f, Cocoa);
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
