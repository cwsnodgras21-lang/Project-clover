using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ProjectClover.Editor
{
    // Authoring geometry is baked into ordinary Mesh assets; none runs on the device.
    public sealed class ArtMesh
    {
        readonly List<Vector3> vertices = new();
        readonly List<Vector3> normals = new();
        readonly List<Color> colors = new();
        readonly List<int> triangles = new();
        public int Detail = 1;
        public static Color Hex(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out var c); return c; }
        public Mesh Bake(string name)
        {
            var mesh = new Mesh { name = name, indexFormat = vertices.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(vertices); mesh.SetNormals(normals); mesh.SetColors(colors); mesh.SetTriangles(triangles, 0); mesh.RecalculateBounds();
            return mesh;
        }
        void Vertex(Vector3 p, Vector3 n, Color c) { vertices.Add(p); normals.Add(n); colors.Add(c.linear); }
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd, Color color)
        {
            int i=vertices.Count; Vertex(a,na,color); Vertex(b,nb,color); Vertex(c,nc,color); Vertex(d,nd,color);
            if(Vector3.Dot(Vector3.Cross(b-a,c-a),na+nb+nc)>=0) triangles.AddRange(new[]{i,i+1,i+2,i,i+2,i+3});
            else triangles.AddRange(new[]{i,i+2,i+1,i,i+3,i+2});
        }
        public void Sphere(Vector3 p, Vector3 radius, Color c, Quaternion rotation=default, int segments=16, int rings=10)
        {
            if(rotation==default) rotation=Quaternion.identity;
            segments=Math.Max(6,segments/Detail); rings=Math.Max(3,rings/Detail);
            Vector3 Point(float u,float v) => new(Mathf.Sin(v)*Mathf.Cos(u),Mathf.Cos(v),Mathf.Sin(v)*Mathf.Sin(u));
            int start=vertices.Count;
            for(int y=0;y<=rings;y++) for(int x=0;x<=segments;x++)
            {
                var q=Point(x*Mathf.PI*2/segments,y*Mathf.PI/rings);
                Vertex(p+rotation*Vector3.Scale(q,radius),rotation*new Vector3(q.x/radius.x,q.y/radius.y,q.z/radius.z).normalized,c);
            }
            for(int y=0;y<rings;y++)for(int x=0;x<segments;x++)
            {int a=start+y*(segments+1)+x,b=a+segments+1;triangles.AddRange(new[]{a,a+1,b,a+1,b+1,b});}
        }
        public void Box(Vector3 p,Vector3 size,float bevel,Color c,Quaternion rotation=default)
        {
            if(rotation==default)rotation=Quaternion.identity;
            Vector3 half=size*.5f; bevel=Mathf.Min(bevel,Mathf.Min(half.x,Mathf.Min(half.y,half.z))*.95f);
            int steps=Detail==1?3:2;
            for(int axis=0;axis<3;axis++)for(int sign=-1;sign<=1;sign+=2)
            {
                int u=(axis+1)%3,v=(axis+2)%3;
                (Vector3,Vector3) Point(int a,int b)
                {
                    var q=Vector3.zero;q[axis]=half[axis]*sign;q[u]=Mathf.Lerp(-half[u],half[u],(float)a/steps);q[v]=Mathf.Lerp(-half[v],half[v],(float)b/steps);
                    var inner=new Vector3(Mathf.Clamp(q.x,-half.x+bevel,half.x-bevel),Mathf.Clamp(q.y,-half.y+bevel,half.y-bevel),Mathf.Clamp(q.z,-half.z+bevel,half.z-bevel));
                    var n=(q-inner).normalized;return(p+rotation*(inner+n*bevel),rotation*n);
                }
                for(int y=0;y<steps;y++)for(int x=0;x<steps;x++){var a=Point(x,y);var b=Point(x+1,y);var cc=Point(x+1,y+1);var d=Point(x,y+1);Quad(a.Item1,b.Item1,cc.Item1,d.Item1,a.Item2,b.Item2,cc.Item2,d.Item2,c);}
            }
        }
        public void Lathe(Vector3 p,Vector2[] profile,Color color,int segments=20,Quaternion rotation=default)
        {
            if(rotation==default)rotation=Quaternion.identity; segments=Math.Max(8,segments/Detail);
            int start=vertices.Count;
            for(int y=0;y<profile.Length;y++)
            {
                var tangent=profile[Mathf.Min(y+1,profile.Length-1)]-profile[Mathf.Max(0,y-1)];
                for(int x=0;x<=segments;x++)
                {
                    float t=x*Mathf.PI*2/segments;var n=new Vector3(Mathf.Cos(t)*tangent.y,-tangent.x,Mathf.Sin(t)*tangent.y).normalized;
                    Vertex(p+rotation*new Vector3(Mathf.Cos(t)*profile[y].x,profile[y].y,Mathf.Sin(t)*profile[y].x),rotation*n,color);
                }
            }
            for(int y=0;y<profile.Length-1;y++)for(int x=0;x<segments;x++){int a=start+y*(segments+1)+x,b=a+segments+1;triangles.AddRange(new[]{a,b,a+1,a+1,b,b+1});}
        }
        public void Tube(Vector3[] points,float radius,Color color,int segments=8)
        {
            segments=Math.Max(5,segments/Detail);int start=vertices.Count;
            for(int y=0;y<points.Length;y++)
            {
                Vector3 dir=(points[Mathf.Min(y+1,points.Length-1)]-points[Mathf.Max(0,y-1)]).normalized;
                var right=Vector3.Cross(dir,Mathf.Abs(dir.y)>.9f?Vector3.forward:Vector3.up).normalized;var up=Vector3.Cross(right,dir);
                for(int x=0;x<=segments;x++){float t=x*Mathf.PI*2/segments;var n=right*Mathf.Cos(t)+up*Mathf.Sin(t);Vertex(points[y]+n*radius,n,color);}
            }
            for(int y=0;y<points.Length-1;y++)for(int x=0;x<segments;x++){int a=start+y*(segments+1)+x,b=a+segments+1;triangles.AddRange(new[]{a,b,a+1,a+1,b,b+1});}
        }
        public void Beam(Vector3 a,Vector3 b,float width,Color color) => Box((a+b)*.5f,new Vector3(width,(b-a).magnitude,width),width*.18f,color,Quaternion.FromToRotation(Vector3.up,b-a));
        public void Leaf(Vector3 p,Vector3 scale,Color color,Quaternion rotation)
        {
            // A thick pointed leaf with a raised central ridge, opaque on both sides.
            int along=Detail==1?4:2,across=2;
            for(int side=-1;side<=1;side+=2)
            {
                Vector3 P(int x,int y){float t=(float)y/along,s=(float)x/across*2-1;float w=Mathf.Sin(t*Mathf.PI);return p+rotation*Vector3.Scale(new Vector3(s*w*.5f,side*(1-s*s)*w*.13f+Mathf.Sin(t*Mathf.PI)*.16f,t),scale);}
                for(int y=0;y<along;y++)for(int x=0;x<across;x++)
                {var a=P(x,y);var b=P(x+1,y);var cc=P(x+1,y+1);var d=P(x,y+1);var n=rotation*Vector3.up*side;Quad(a,b,cc,d,n,n,n,n,color);}
            }
        }
        public void Petal(Vector3 p,Vector3 radius,Color color,Quaternion rotation)
        {
            int segments=Detail==1?10:6;
            for(int side=-1;side<=1;side+=2)
            {
                int start=vertices.Count;Vertex(p+rotation*new Vector3(0,0,radius.z*side),rotation*Vector3.forward*side,color);
                for(int i=0;i<=segments;i++){float t=i*Mathf.PI*2/segments;var n=new Vector3(Mathf.Cos(t)/radius.x,Mathf.Sin(t)/radius.y,0).normalized;Vertex(p+rotation*new Vector3(Mathf.Cos(t)*radius.x,Mathf.Sin(t)*radius.y,0),rotation*n,color);}
                for(int i=0;i<segments;i++)if(side>0)triangles.AddRange(new[]{start,start+i+1,start+i+2});else triangles.AddRange(new[]{start,start+i+2,start+i+1});
            }
        }
        public void Gable(float width,float wallHeight,float peak,float depth,Color color)
        {
            var profile=new[]{new Vector2(-width/2,0),new Vector2(width/2,0),new Vector2(width/2,wallHeight),new Vector2(0,peak),new Vector2(-width/2,wallHeight)};
            for(int side=-1;side<=1;side+=2)
            {
                var n=Vector3.forward*side;int start=vertices.Count;
                foreach(var q in profile)Vertex(new Vector3(q.x,q.y,side*depth/2),n,color);
                for(int i=1;i<profile.Length-1;i++)if(side>0)triangles.AddRange(new[]{start,start+i,start+i+1});else triangles.AddRange(new[]{start,start+i+1,start+i});
            }
            for(int i=0;i<profile.Length;i++)
            {var a=profile[i];var b=profile[(i+1)%profile.Length];var n=new Vector3(b.y-a.y,a.x-b.x,0).normalized;Quad(new(a.x,a.y,-depth/2),new(b.x,b.y,-depth/2),new(b.x,b.y,depth/2),new(a.x,a.y,depth/2),n,n,n,n,color);}
        }
    }
}
