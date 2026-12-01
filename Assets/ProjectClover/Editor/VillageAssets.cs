using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectClover.Editor
{
    public static class VillageAssets
    {
        public static readonly Color Cream=ArtMesh.Hex("FFF0CC"), Wood=ArtMesh.Hex("BA7846"), Trim=ArtMesh.Hex("DEA267"), DarkWood=ArtMesh.Hex("795235"), Pink=ArtMesh.Hex("ED94A8"), Blue=ArtMesh.Hex("7BBACD"), Sage=ArtMesh.Hex("AEC67E"), LeafGreen=ArtMesh.Hex("7EAD4B"), Grass=ArtMesh.Hex("9AB95C"), Stone=ArtMesh.Hex("ABA2B0"), Gold=ArtMesh.Hex("FFD56B"), White=ArtMesh.Hex("FFF9EB");
        static Vector3 V(float x,float y,float z)=>new(x,y,z);
        static Quaternion R(float x=0,float y=0,float z=0)=>Quaternion.Euler(x,y,z);
        public static void Flower(ArtMesh m,Vector3 p,float scale,Color color,Quaternion rotation=default)
        {
            if(rotation==default)rotation=Quaternion.identity;
            for(int j=0;j<5;j++)
            {float t=j*Mathf.PI*2/5;var offset=V(Mathf.Cos(t)*.12f,Mathf.Sin(t)*.12f,0)*scale;m.Petal(p+rotation*offset,V(.14f,.105f,.045f)*scale,color,rotation*R(0,0,t*Mathf.Rad2Deg));}
            m.Sphere(p+rotation*V(0,0,-.038f)*scale,V(.075f,.075f,.05f)*scale,Gold,rotation,8,4);
        }
        public static void Window(ArtMesh m,Vector3 p,float scale,bool round=true)
        {
            // Front-facing ornaments point toward -Z.
            m.Sphere(p,V(.43f,.48f,.09f)*scale,Trim,segments:20,rings:12);
            m.Sphere(p+V(0,0,-.065f)*scale,V(.34f,.39f,.055f)*scale,Blue,segments:20,rings:10);
            m.Box(p+V(0,0,-.13f)*scale,V(.065f,.77f,.07f)*scale,.02f,Trim);
            m.Box(p+V(0,0,-.13f)*scale,V(.69f,.065f,.07f)*scale,.02f,Trim);
            m.Box(p+V(0,-.48f,-.05f)*scale,V(.96f,.11f,.27f)*scale,.04f,Wood);
        }
        public static void Door(ArtMesh m,Color color)
        {
            m.Box(V(0,.71f,0),V(1.1f,1.42f,.20f),.11f,Trim);
            m.Sphere(V(0,1.4f,0),V(.55f,.55f,.1f),Trim,segments:20,rings:10);
            m.Box(V(0,.73f,-.12f),V(.88f,1.36f,.09f),.09f,color);
            m.Sphere(V(0,1.38f,-.1f),V(.44f,.45f,.1f),color,segments:20,rings:10);
            for(int i=-2;i<=2;i++)m.Box(V(i*.17f,.58f,-.18f),V(.012f,1.05f,.012f),.004f,Color.Lerp(color,Wood,.23f));
            m.Sphere(V(0,1.4f,-.2f),V(.25f,.27f,.04f),Blue,segments:16,rings:8);
            m.Box(V(0,1.4f,-.24f),V(.045f,.55f,.04f),.01f,Trim);m.Box(V(0,1.4f,-.24f),V(.52f,.045f,.04f),.01f,Trim);
            m.Sphere(V(.28f,.77f,-.22f),V(.06f,.06f,.06f),Gold,segments:12,rings:6);
            m.Box(V(0,.03f,-.18f),V(1.3f,.14f,.68f),.08f,Stone);
        }
        static float RoofHeight(float x)=>3.05f+1.45f*Mathf.Pow(1-Mathf.Clamp01(Mathf.Abs(x)/2.05f),1.5f);
        public static void Roof(ArtMesh m,Color color)
        {
            for(int side=-1;side<=1;side+=2)
            for(int row=0;row<5;row++)for(int col=0;col<7;col++)
            {
                float x=side*(.19f+row*.405f),z=-1.69f+col*.55f+(row%2)*.08f;
                float tilt=-Mathf.Atan2(RoofHeight(x+.02f)-RoofHeight(x-.02f),.04f)*Mathf.Rad2Deg;
                var c=Color.Lerp(color,White,((row*3+col*7)%5)*.025f);
                m.Box(V(x,RoofHeight(x),z),V(.61f,.17f,.67f),.12f,c,R(0,0,-tilt));
            }
            for(int i=0;i<8;i++)m.Sphere(V(0,4.51f,-1.8f+i*.5f),V(.19f,.16f,.32f),Color.Lerp(color,White,.1f),segments:12,rings:6);
            foreach(float z in new[]{-1.99f,2.01f})
            {var points=new Vector3[25];for(int i=0;i<25;i++){float x=-2.1f+i*4.2f/24;points[i]=V(x,RoofHeight(x)-.1f,z);}m.Tube(points,.115f,Trim);}
        }
        public static void HouseShell(ArtMesh m)
        {
            m.Gable(3.65f,3.04f,4.35f,3.5f,Cream);
            m.Box(V(0,.1f,0),V(3.85f,.23f,3.75f),.11f,Stone);
            foreach(float x in new[]{-1.8f,1.8f})m.Beam(V(x,.2f,-1.78f),V(x,3,-1.78f),.16f,Trim);
            m.Box(V(0,2.94f,-1.8f),V(3.65f,.16f,.14f),.04f,Trim);
            Window(m,V(0,3.5f,-1.82f),.72f);
            // Side window; model it separately and rotate the resulting prefab module in assembly.
        }
        public static void Chimney(ArtMesh m)
        {
            m.Box(V(0,.65f,0),V(.55f,1.3f,.52f),.08f,Cream);
            for(int i=0;i<4;i++)m.Box(V(0,i*.3f+.15f,-.27f),V(.57f,.035f,.03f),.01f,Stone);
            m.Box(V(0,1.26f,0),V(.75f,.17f,.69f),.05f,Trim);
            m.Box(V(0,1.37f,0),V(.49f,.1f,.43f),.03f,DarkWood);
        }
        public static void Awning(ArtMesh m,Color color)
        {
            for(int i=0;i<8;i++)
            {float x=-1.58f+i*.45f;Color c=i%2==0?color:White;
                m.Box(V(x,2.2f,-.48f),V(.455f,.11f,1.1f),.05f,c,R(-12));
                m.Sphere(V(x,2.02f,-1.01f),V(.23f,.2f,.055f),c,segments:12,rings:6);
            }
            m.Beam(V(-1.7f,0,-.85f),V(-1.7f,2.05f,-.85f),.12f,Wood);m.Beam(V(1.7f,0,-.85f),V(1.7f,2.05f,-.85f),.12f,Wood);
        }
        public static void Planter(ArtMesh m)
        {
            m.Box(V(0,.19f,0),V(1,.38f,.44f),.05f,Wood);
            m.Box(V(0,.38f,0),V(1.08f,.09f,.52f),.025f,Trim);
            for(int i=0;i<5;i++){float x=-.4f+i*.2f;m.Sphere(V(x,.47f,0),V(.21f,.18f,.24f),LeafGreen,segments:10,rings:6);Flower(m,V(x,.61f,-.12f),.6f,i%2==0?White:Pink,R(10,0,i*21));}
        }
        public static void Fence(ArtMesh m)
        {
            for(int side=-1;side<=1;side+=2){m.Box(V(side,.55f,0),V(.17f,1.1f,.18f),.055f,Wood);m.Sphere(V(side,1.1f,0),V(.14f,.11f,.14f),Trim,segments:10,rings:6);}
            foreach(float y in new[]{.32f,.78f})m.Box(V(0,y,0),V(2,.14f,.12f),.04f,Trim);
        }
        public static void Bridge(ArtMesh m)
        {
            float Height(float z)=>.3f+.65f*Mathf.Sin((z+2.2f)/4.4f*Mathf.PI);
            for(int i=0;i<18;i++){float z=-2.2f+i*4.4f/17;m.Box(V(0,Height(z),z),V(2.1f,.14f,.29f),.055f,i%3==0?Trim:Wood,R(Mathf.Cos((z+2.2f)/4.4f*Mathf.PI)*24));}
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<5;i++){float z=-2.2f+i*1.1f,h=Height(z);m.Beam(V(s,h,z),V(s,h+1,z),.15f,Wood);m.Sphere(V(s,h+1,z),V(.13f,.1f,.13f),Trim,segments:10,rings:6);}
                foreach(float y in new[]{.43f,.86f}){var pts=new Vector3[17];for(int i=0;i<pts.Length;i++){float z=-2.2f+i*4.4f/16;pts[i]=V(s,Height(z)+y,z);}m.Tube(pts,.065f,Trim);}
            }
        }
        public static void Tree(ArtMesh m,bool blossom)
        {
            m.Lathe(Vector3.zero,new[]{new Vector2(.55f,0),new(.31f,.3f),new(.24f,1.2f),new(.28f,2.3f),new(.12f,3.2f),new(0,3.4f)},Wood,14);
            for(int i=0;i<5;i++){float t=i*1.256f;var end=V(Mathf.Cos(t)*1.05f,2.9f+Mathf.Sin(t)*.4f,Mathf.Sin(t)*.9f);m.Tube(new[]{V(0,1.3f,0),end*.6f+V(0,.5f,0),end},.13f,Wood);m.Sphere(V(Mathf.Cos(t)*.35f,.12f,Mathf.Sin(t)*.35f),V(.45f,.15f,.18f),Wood,R(0,-t*Mathf.Rad2Deg),10,6);}
            var random=new System.Random(blossom?43:17);
            for(int i=0;i<11;i++)
            {float a=(float)random.NextDouble()*Mathf.PI*2;float rad=i<8?1.05f:.4f;var p=V(Mathf.Cos(a)*rad,3.1f+(float)random.NextDouble()*.85f,Mathf.Sin(a)*rad);var color=blossom?Color.Lerp(Pink,White,(float)random.NextDouble()*.35f):Color.Lerp(LeafGreen,Grass,(float)random.NextDouble());m.Sphere(p,V(.85f,.65f,.85f),color,segments:10,rings:7);
                if(m.Detail==1)for(int j=0;j<(blossom?2:5);j++){float t=j*1.256f;var q=p+V(Mathf.Cos(t)*.65f,.32f,Mathf.Sin(t)*.65f);if(blossom)Flower(m,q,1.1f,Color.Lerp(Pink,White,.25f),R(-65,0,t*Mathf.Rad2Deg));else m.Leaf(q,V(.6f,.7f,.85f),Color.Lerp(color,Gold,.12f),R(-20,-t*Mathf.Rad2Deg));}
            }
        }
        public static void Bush(ArtMesh m,Color flower)
        {
            for(int i=0;i<4;i++){float a=i*Mathf.PI*2/4;var p=V(Mathf.Cos(a)*.28f,.32f,Mathf.Sin(a)*.28f);m.Sphere(p,V(.38f,.33f,.38f),i%2==0?LeafGreen:Grass,segments:8,rings:4);if(i<3)Flower(m,p+V(0,.26f,-.13f),1.1f,flower,R(-35,0,i*43));}
            for(int i=0;i<7;i++)m.Leaf(V(0,.12f,0),V(.4f,.4f,.62f),LeafGreen,R(-12,i*51,0));
        }
        public static void FlowerPatch(ArtMesh m,Color flower)
        {
            for(int i=0;i<3;i++)
            {float a=i*2.4f;var p=V(Mathf.Cos(a)*.24f,.26f+i*.09f,Mathf.Sin(a)*.24f);m.Tube(new[]{new Vector3(p.x,0,p.z),p},.014f,LeafGreen,5);Flower(m,p,.85f,flower,R(-15-i*14,i*19,0));m.Leaf(V(p.x,.05f,p.z),V(.15f,.2f,.27f),LeafGreen,R(-35,i*71));}
        }
        public static void Rock(ArtMesh m,int seed)
        {m.Sphere(V(0,.27f,0),V(.6f,.43f,.47f),Stone,R(8,seed*37,12),12,7);m.Sphere(V(0,.59f,0),V(.43f,.09f,.34f),Grass,segments:12,rings:6);}
        public static void GrassClump(ArtMesh m)
        {for(int i=0;i<7;i++)m.Leaf(V(0,0,0),V(.12f,.3f,.42f),i%2==0?Grass:LeafGreen,R(-55-i%3*6,i*51));}
        public static void Lily(ArtMesh m)
        {m.Sphere(V(0,.02f,0),V(.4f,.035f,.33f),LeafGreen,segments:14,rings:5);Flower(m,V(0,.13f,0),1.1f,Pink,R(90));}
        public static void Barrel(ArtMesh m)
        {
            m.Lathe(Vector3.zero,new[]{new Vector2(0,0),new(.31f,0),new(.39f,.45f),new(.31f,.86f),new(0,.86f)},Wood,16);
            foreach(float h in new[]{.17f,.69f})m.Lathe(Vector3.zero,new[]{new Vector2(.36f,h),new(.38f,h+.025f),new(.38f,h+.09f),new(.36f,h+.11f)},DarkWood,16);
            for(int i=0;i<10;i++){float a=i*Mathf.PI/5;m.Tube(new[]{V(Mathf.Cos(a)*.32f,.05f,Mathf.Sin(a)*.32f),V(Mathf.Cos(a)*.397f,.44f,Mathf.Sin(a)*.397f),V(Mathf.Cos(a)*.32f,.82f,Mathf.Sin(a)*.32f)},.009f,Trim,5);}
        }
        public static void Crate(ArtMesh m)
        {
            m.Box(V(0,.27f,0),V(.8f,.55f,.65f),.04f,DarkWood);
            for(int i=0;i<3;i++)foreach(float z in new[]{-.34f,.34f})m.Box(V(0,.1f+i*.17f,z),V(.83f,.14f,.06f),.015f,Trim);
            foreach(float x in new[]{-.41f,.41f})m.Box(V(x,.28f,0),V(.065f,.6f,.7f),.02f,Wood);
            for(int i=0;i<9;i++)m.Sphere(V(-.25f+i%3*.25f,.6f,-.2f+i/3*.2f),V(.13f,.13f,.13f),i%3==0?Gold:Pink,segments:10,rings:6);
        }
        public static void Bench(ArtMesh m)
        {
            foreach(float x in new[]{-.65f,.65f})foreach(float z in new[]{-.2f,.2f})m.Beam(V(x,0,z),V(x,.52f,z),.11f,Wood);
            for(int i=0;i<3;i++)m.Box(V(0,.53f,-.22f+i*.22f),V(1.7f,.12f,.2f),.04f,Trim);
            foreach(float x in new[]{-.7f,.7f})m.Beam(V(x,.2f,.3f),V(x,1.22f,.38f),.1f,Wood);
            foreach(float y in new[]{.85f,1.12f})m.Box(V(0,y,.37f),V(1.7f,.22f,.09f),.04f,Trim);
        }
        public static void Lantern(ArtMesh m)
        {
            m.Box(V(0,.23f,0),V(.22f,.36f,.22f),.03f,Gold);
            foreach(float x in new[]{-.14f,.14f})foreach(float z in new[]{-.14f,.14f})m.Beam(V(x,.02f,z),V(x,.44f,z),.035f,DarkWood);
            m.Box(V(0,.01f,0),V(.34f,.07f,.34f),.03f,DarkWood);
            m.Lathe(V(0,.42f,0),new[]{new Vector2(.25f,0),new(.07f,.2f),new(0,.22f)},DarkWood,8);
            m.Tube(new[]{V(-.05f,.6f,0),V(-.06f,.72f,0),V(0,.77f,0),V(.06f,.72f,0),V(.05f,.6f,0)},.02f,DarkWood);
        }
        public static void Hat(ArtMesh m)
        {
            var straw=ArtMesh.Hex("E8BB79");
            m.Lathe(Vector3.zero,new[]{new Vector2(0,0),new(.9f,0),new(.98f,.04f),new(.94f,.12f),new(.62f,.16f),new(.58f,.39f),new(.49f,.49f),new(0,.51f)},straw,32);
            m.Lathe(Vector3.zero,new[]{new Vector2(.617f,.18f),new(.60f,.30f)},Pink,32);
            for(int i=0;i<9;i++)
            {float radius=.63f+i*.038f;var pts=new Vector3[41];for(int j=0;j<41;j++){float t=j*Mathf.PI*2/40;pts[j]=V(Mathf.Cos(t)*radius,.13f-(radius-.63f)*.07f,Mathf.Sin(t)*radius);}m.Tube(pts,.006f,Color.Lerp(straw,Wood,.2f),5);}
            Flower(m,V(-.43f,.26f,-.51f),1.3f,White,R(-15,20));
            m.Leaf(V(-.43f,.2f,-.5f),V(.3f,.5f,.45f),Sage,R(-50,-60));
        }
        public static void Backpack(ArtMesh m)
        {
            m.Box(V(0,0,0),V(.6f,.65f,.25f),.12f,Wood);
            m.Box(V(0,.16f,-.14f),V(.59f,.32f,.09f),.09f,Trim);
            m.Box(V(0,-.04f,-.2f),V(.09f,.25f,.05f),.02f,DarkWood);
            m.Box(V(0,-.04f,-.24f),V(.13f,.1f,.05f),.025f,Gold);
            m.Tube(new[]{V(-.1f,.31f,0),V(-.09f,.43f,0),V(.09f,.43f,0),V(.1f,.31f,0)},.035f,Wood);
        }
        public static void RabbitBody(ArtMesh m)
        {
            var fur=ArtMesh.Hex("FFF1D9");
            m.Sphere(V(0,.94f,0),V(.4f,.5f,.29f),Pink,segments:20,rings:12);
            m.Lathe(V(0,.45f,0),new[]{new Vector2(.4f,0),new(.44f,.05f),new(.34f,.35f),new(.25f,.55f)},Sage,24);
            for(int i=0;i<10;i++){float t=i*Mathf.PI/5;m.Sphere(V(Mathf.Cos(t)*.34f,.5f,Mathf.Sin(t)*.34f),V(.13f,.09f,.13f),Sage,segments:10,rings:6);}
            m.Box(V(0,1,-.285f),V(.085f,.56f,.04f),.02f,Cream);
            for(int i=0;i<3;i++)m.Sphere(V(0,.82f+i*.16f,-.32f),V(.045f,.045f,.025f),Gold,segments:10,rings:6);
            foreach(float x in new[]{-.14f,.14f})m.Sphere(V(x,1.3f,-.24f),V(.15f,.12f,.06f),Cream,R(0,0,x*140),12,7);
            foreach(float x in new[]{-.19f,.19f}){m.Tube(new[]{V(x,1.3f,.13f),V(x*1.4f,1.16f,-.18f),V(x*1.6f,.87f,-.23f)},.036f,Wood);m.Sphere(V(x,.22f,-.045f),V(.17f,.22f,.21f),fur,segments:16,rings:9);}
            m.Sphere(V(0,.58f,.31f),V(.16f,.16f,.13f),fur,segments:14,rings:8);
        }
        public static void RabbitHead(ArtMesh m)
        {
            var fur=ArtMesh.Hex("FFF1D9");
            m.Sphere(Vector3.zero,V(.62f,.56f,.49f),fur,segments:28,rings:18);
            foreach(float s in new[]{-1f,1f})
            {m.Sphere(V(s*.25f,-.03f,-.443f),V(.085f,.115f,.035f),ArtMesh.Hex("553A32"),segments:16,rings:10);m.Sphere(V(s*.267f,.01f,-.474f),V(.018f,.025f,.009f),White,segments:10,rings:6);m.Sphere(V(s*.4f,-.18f,-.369f),V(.12f,.06f,.024f),ArtMesh.Hex("F1B7AE"),R(0,s*-28),14,7);}
            m.Sphere(V(0,-.14f,-.492f),V(.04f,.025f,.018f),ArtMesh.Hex("D69D80"),segments:12,rings:7);
            m.Tube(new[]{V(-.12f,-.19f,-.481f),V(-.09f,-.23f,-.488f),V(-.045f,-.24f,-.493f),V(0,-.20f,-.501f),V(.045f,-.24f,-.493f),V(.09f,-.23f,-.488f),V(.12f,-.19f,-.481f)},.014f,ArtMesh.Hex("684835"),6);
        }
        public static void RabbitEar(ArtMesh m)
        {m.Sphere(V(0,-.3f,0),V(.22f,.49f,.15f),ArtMesh.Hex("FFF1D9"),R(0,0,-8),18,12);m.Sphere(V(0,-.35f,-.123f),V(.115f,.28f,.03f),ArtMesh.Hex("EAC8B1"),R(0,0,-8),14,8);}
        public static void RabbitArm(ArtMesh m)
        {m.Sphere(V(0,-.13f,0),V(.16f,.23f,.17f),Pink,segments:14,rings:8);m.Sphere(V(0,-.35f,-.02f),V(.145f,.16f,.15f),ArtMesh.Hex("FFF1D9"),segments:14,rings:9);}
        public static void CatShopkeeper(ArtMesh m)
        {
            var fur=ArtMesh.Hex("D99655");
            m.Sphere(V(0,.78f,0),V(.42f,.55f,.34f),fur,segments:20,rings:12);
            m.Sphere(V(0,1.48f,-.02f),V(.52f,.48f,.43f),fur,segments:24,rings:15);
            m.Lathe(V(-.27f,1.78f,0),new[]{new Vector2(.22f,0),new Vector2(.14f,.22f),new Vector2(0,.43f)},fur,12,R(0,0,12));
            m.Lathe(V(.27f,1.78f,0),new[]{new Vector2(.22f,0),new Vector2(.14f,.22f),new Vector2(0,.43f)},fur,12,R(0,0,-12));
            m.Sphere(V(0,.75f,-.31f),V(.34f,.44f,.05f),Blue,segments:16,rings:9);
            m.Box(V(0,.77f,-.36f),V(.58f,.09f,.05f),.025f,White);
            foreach(float s in new[]{-1f,1f})
            {
                m.Sphere(V(s*.19f,1.52f,-.405f),V(.065f,.085f,.03f),DarkWood,segments:12,rings:7);
                m.Sphere(V(s*.17f,1.32f,-.42f),V(.17f,.11f,.045f),Cream,segments:12,rings:7);
                m.Sphere(V(s*.23f,.18f,-.05f),V(.18f,.21f,.23f),fur,segments:14,rings:8);
            }
            m.Sphere(V(0,1.34f,-.475f),V(.055f,.04f,.025f),Pink,segments:10,rings:6);
            foreach(float y in new[]{1.31f,1.38f})foreach(float s in new[]{-1f,1f})m.Tube(new[]{V(s*.08f,y,-.46f),V(s*.42f,y+(y-1.34f)*.6f,-.49f)},.009f,DarkWood,5);
            m.Tube(new[]{V(.34f,.92f,.12f),V(.63f,.9f,.3f),V(.68f,.58f,.32f),V(.48f,.42f,.3f)},.09f,fur,8);
            m.Sphere(V(-.37f,.72f,-.08f),V(.15f,.25f,.16f),fur,R(0,0,-16),12,8);m.Sphere(V(.37f,.72f,-.08f),V(.15f,.25f,.16f),fur,R(0,0,16),12,8);
        }
    }
}
