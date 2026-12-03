using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using static ProjectClover.Editor.VillageAssets;

namespace ProjectClover.Editor
{
    public static class VillageBuilder
    {
        public const string ScenePath="Assets/Scenes/CloverVillage.unity";
        public const string Root="Assets/ProjectClover/Art";
        static Material material;
        static readonly Dictionary<string,GameObject> assets=new();
        static readonly Dictionary<string,int> counts=new();
        static Vector3 V(float x,float y,float z)=>new(x,y,z);
        static void Folder(string path){if(AssetDatabase.IsValidFolder(path))return;Folder(Path.GetDirectoryName(path).Replace('\\','/'));AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\','/'),Path.GetFileName(path));}
        static T Save<T>(T asset,string path) where T:UnityEngine.Object
        {
            var old=AssetDatabase.LoadAssetAtPath<T>(path);
            if(old){EditorUtility.CopySerialized(asset,old);UnityEngine.Object.DestroyImmediate(asset);EditorUtility.SetDirty(old);return old;}
            AssetDatabase.CreateAsset(asset,path);return asset;
        }
        static GameObject MeshObject(string name,ArtMesh data)
        {
            var mesh=Save(data.Bake(name),$"{Root}/Meshes/{name}.asset");counts[name]=mesh.triangles.Length/3;
            var go=new GameObject(name);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=material;return go;
        }
        static GameObject Model(string name,Action<ArtMesh> draw,bool lod=true)
        {
            var root=new GameObject(name);
            var m=new ArtMesh();draw(m);var near=MeshObject(name+"_LOD0",m);near.transform.SetParent(root.transform,false);
            if(lod)
            {var low=new ArtMesh{Detail=2};draw(low);var far=MeshObject(name+"_LOD1",low);far.transform.SetParent(root.transform,false);var group=root.AddComponent<LODGroup>();group.SetLODs(new[]{new LOD(.16f,new[]{near.GetComponent<Renderer>()}),new LOD(.025f,new[]{far.GetComponent<Renderer>()})});group.RecalculateBounds();}
            var prefab=PrefabUtility.SaveAsPrefabAsset(root,$"{Root}/Prefabs/{name}.prefab");UnityEngine.Object.DestroyImmediate(root);assets[name]=prefab;return prefab;
        }
        static GameObject Place(string name,Vector3 position,float yaw=0,float scale=1,Transform parent=null)
        {var go=(GameObject)PrefabUtility.InstantiatePrefab(assets[name]);go.transform.SetParent(parent,false);go.transform.localPosition=position;go.transform.localRotation=Quaternion.Euler(0,yaw,0);go.transform.localScale=Vector3.one*scale;return go;}
        static void Collision(GameObject go,Vector3 center,Vector3 size)
        {var box=go.AddComponent<BoxCollider>();box.center=center;box.size=size;}
        static GameObject Building(bool shop)
        {
            var root=new GameObject(shop?"Bluebell Store":"Rose Cottage");
            Place("HouseShell",Vector3.zero,parent:root.transform);Place(shop?"RoofBlue":"RoofRose",Vector3.zero,parent:root.transform);
            Place(shop?"DoorBlue":"DoorRose",V(0,.16f,-1.84f),parent:root.transform);
            Place("Chimney",V(1.1f,3.7f,.7f),parent:root.transform);
            Place("RoundWindow",V(-1.1f,1.6f,-1.82f),scale:.72f,parent:root.transform);
            Place("RoundWindow",V(1.1f,1.6f,-1.82f),scale:.72f,parent:root.transform);
            Place("RoundWindow",V(1.84f,1.8f,0),-90,parent:root.transform);
            Place("Planter",V(1.1f,1.05f,-1.99f),scale:.8f,parent:root.transform);
            Place("Planter",V(-1.1f,1.05f,-1.99f),scale:.8f,parent:root.transform);
            Place("Lantern",V(.75f,1.65f,-2.04f),scale:.8f,parent:root.transform);
            if(shop)
            {
                Place("Awning",V(0,.25f,-1.95f),parent:root.transform);
                Place("ProduceCrate",V(-1.15f,.1f,-2.8f),parent:root.transform);Place("ProduceCrate",V(1.15f,.1f,-2.8f),parent:root.transform);
                Place("Barrel",V(2.15f,.1f,-1.8f),parent:root.transform);
            }
            Collision(root,V(0,1.55f,0),V(3.65f,3.1f,3.5f));
            var name=shop?"Shop":"Cottage";var prefab=PrefabUtility.SaveAsPrefabAsset(root,$"{Root}/Prefabs/{name}.prefab");UnityEngine.Object.DestroyImmediate(root);assets[name]=prefab;return prefab;
        }
        static void Rabbit()
        {
            var rabbit=new GameObject("Clover Rabbit");
            Place("RabbitBody",Vector3.zero,parent:rabbit.transform);
            var head=Place("RabbitHead",V(0,1.85f,0),parent:rabbit.transform);head.name="Head";
            Place("StrawHat",V(0,.45f,0),parent:head.transform);
            var left=Place("RabbitEar",V(-.57f,.1f,0),parent:head.transform);left.name="EarLeft";left.transform.localRotation=Quaternion.Euler(0,0,-15);
            var right=Place("RabbitEar",V(.57f,.1f,0),parent:head.transform);right.name="EarRight";right.transform.localRotation=Quaternion.Euler(0,0,15);
            Place("Backpack",V(0,1,.32f),180,parent:rabbit.transform);
            var armL=Place("RabbitArm",V(-.38f,1.2f,0),parent:rabbit.transform);armL.name="ArmLeft";armL.transform.localRotation=Quaternion.Euler(0,0,-20);
            var armR=Place("RabbitArm",V(.38f,1.2f,0),parent:rabbit.transform);armR.name="ArmRight";armR.transform.localRotation=Quaternion.Euler(0,0,20);
            var clip=new AnimationClip{name="Rabbit_Idle",legacy=true,wrapMode=WrapMode.Loop};
            clip.SetCurve("Head",typeof(Transform),"localPosition.y",new AnimationCurve(new Keyframe(0,1.85f),new Keyframe(1.5f,1.88f),new Keyframe(3,1.85f)));
            clip.SetCurve("Head/EarLeft",typeof(Transform),"localEulerAnglesRaw.z",new AnimationCurve(new Keyframe(0,-15),new Keyframe(1.5f,-11),new Keyframe(3,-15)));
            clip.SetCurve("Head/EarRight",typeof(Transform),"localEulerAnglesRaw.z",new AnimationCurve(new Keyframe(0,15),new Keyframe(1.5f,11),new Keyframe(3,15)));
            clip=Save(clip,$"{Root}/Animations/Rabbit_Idle.anim");var anim=rabbit.AddComponent<Animation>();anim.AddClip(clip,"Idle");anim.clip=clip;anim.playAutomatically=true;
            var collider=rabbit.AddComponent<CapsuleCollider>();collider.center=V(0,1.1f,0);collider.height=2.2f;collider.radius=.4f;
            var prefab=PrefabUtility.SaveAsPrefabAsset(rabbit,$"{Root}/Prefabs/Rabbit.prefab");assets["Rabbit"]=prefab;UnityEngine.Object.DestroyImmediate(rabbit);
        }
        [MenuItem("Project Clover/Art/Build Village Milestone")]
        public static void Build()
        {
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            foreach(var sub in new[]{"Meshes","Materials","Prefabs","Animations"})Folder(Root+"/"+sub);
            material=Save(new Material(Shader.Find("Project Clover/Storybook")){name="Storybook Palette"},Root+"/Materials/Storybook.mat");
            assets.Clear();counts.Clear();
            Model("HouseShell",HouseShell,false);Model("RoofRose",m=>Roof(m,Pink));Model("RoofBlue",m=>Roof(m,Blue));
            Model("DoorRose",m=>Door(m,Pink));Model("DoorBlue",m=>Door(m,Blue));Model("RoundWindow",m=>Window(m,Vector3.zero,1));Model("Chimney",Chimney);
            Model("Awning",m=>Awning(m,Blue));Model("Planter",Planter);Model("Fence",Fence);Model("Bridge",Bridge);Model("Barrel",Barrel);Model("ProduceCrate",Crate);Model("Bench",Bench);Model("Lantern",Lantern);
            Model("TreeGreen",m=>Tree(m,false));Model("TreeBlossom",m=>Tree(m,true));Model("BushRose",m=>Bush(m,Pink));Model("BushWhite",m=>Bush(m,White));
            Model("FlowersWhite",m=>FlowerPatch(m,White));Model("FlowersRose",m=>FlowerPatch(m,Pink));Model("FlowersLavender",m=>FlowerPatch(m,ArtMesh.Hex("BA9AD2")));
            Model("RockMoss",m=>Rock(m,3));Model("GrassClump",GrassClump);Model("Lily",Lily);
            Model("SteppingStone",m=>m.Sphere(V(0,.04f,0),V(.49f,.1f,.36f),Color.Lerp(Stone,Cream,.55f),Quaternion.Euler(0,17,0),12,6));
            Model("CloverPickup",m=>
            {
                m.Tube(new[]{V(0,.05f,0),V(0,.42f,0)},.025f,LeafGreen,7);
                foreach(var p in new[]{V(-.13f,.44f,0),V(.13f,.44f,0),V(0,.44f,-.13f),V(0,.44f,.13f)})
                    m.Sphere(p,V(.15f,.07f,.15f),LeafGreen,segments:10,rings:5);
                m.Sphere(V(0,.45f,0),V(.07f,.07f,.07f),Gold,segments:8,rings:4);
            },false);
            var pickupPath=$"{Root}/Prefabs/CloverPickup.prefab";var pickupPrefab=PrefabUtility.LoadPrefabContents(pickupPath);
            var pickupTrigger=pickupPrefab.AddComponent<SphereCollider>();pickupTrigger.center=V(0,.42f,0);pickupTrigger.radius=.46f;pickupTrigger.isTrigger=true;pickupPrefab.AddComponent<CloverCollectible>();
            PrefabUtility.SaveAsPrefabAsset(pickupPrefab,pickupPath);PrefabUtility.UnloadPrefabContents(pickupPrefab);assets["CloverPickup"]=AssetDatabase.LoadAssetAtPath<GameObject>(pickupPath);
            Model("ShopkeeperCat",CatShopkeeper);Model("DaisyPin",m=>Flower(m,Vector3.zero,1,White),false);
            Model("RabbitBody",RabbitBody,false);Model("RabbitHead",RabbitHead,false);Model("RabbitEar",RabbitEar,false);Model("RabbitArm",RabbitArm,false);Model("StrawHat",Hat,false);Model("Backpack",Backpack,false);
            Building(false);Building(true);Rabbit();ExportRabbitSource();
            var rigged=AssetDatabase.LoadAssetAtPath<GameObject>($"{Root}/Prefabs/RabbitRigged.prefab");if(rigged)assets["Rabbit"]=rigged;
            BuildScene();
            AssetDatabase.SaveAssets();
            var report=new System.Text.StringBuilder("# Generated asset geometry\n\nTriangle counts are authoring measurements, not iPhone performance results.\n\n| Mesh | Triangles |\n|---|---:|\n");
            foreach(var kv in counts.OrderBy(x=>x.Key))report.AppendLine($"| {kv.Key} | {kv.Value} |");
            Directory.CreateDirectory("Artifacts");File.WriteAllText("Artifacts/village-geometry.md",report.ToString());
            Debug.Log("CLOVER_VILLAGE_BUILD_OK");
        }
        static void BuildScene()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var terrain=new ArtMesh();terrain.Sphere(V(0,-.85f,4),V(18,.9f,19),Grass,segments:64,rings:14);
            var land=MeshObject("VillageGround",terrain);Collision(land,V(0,-.23f,3),V(30,.4f,32));
            var random=new System.Random(64);
            float Rand(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
            var root=new GameObject("Village • reusable prefab instances").transform;
            Place("Cottage",V(-5,.05f,3),8,parent:root);Place("Shop",V(.1f,.05f,9),-8,parent:root);
            var player=Place("Rabbit",V(-1,.08f,-3.5f),-12,CloverCameraFollow.CharacterScale,parent:root);
            var capsule=player.GetComponent<CapsuleCollider>();if(capsule)capsule.enabled=false;
            if(!player.TryGetComponent<CharacterController>(out var character)){character=player.AddComponent<CharacterController>();character.center=V(0,1.1f,0);character.height=2.2f;character.radius=.4f;character.stepOffset=.22f;}
            if(!player.TryGetComponent<CloverPlayerController>(out _))player.AddComponent<CloverPlayerController>();
            int pickupIndex=0;foreach(var position in new[]{V(-2,.1f,-.4f),V(-6.4f,.1f,1.1f),V(3.2f,.1f,5.2f),V(7.7f,.1f,5.6f),V(2.3f,.1f,-1.3f)})
            {var pickup=Place("CloverPickup",position,scale:1.25f,parent:root);pickup.GetComponent<CloverCollectible>().collectibleId=$"village-clover-{++pickupIndex}";}
            var reward=Place("DaisyPin",V(0,2.37f,-.47f),scale:.7f,parent:player.transform);reward.name="Daisy Pin Reward";reward.SetActive(false);
            var shopkeeper=Place("ShopkeeperCat",V(.8f,.08f,6.15f),0,CloverCameraFollow.CharacterScale,root);shopkeeper.name="Saffron • Bluebell shopkeeper";
            var npcCollider=shopkeeper.AddComponent<CapsuleCollider>();npcCollider.center=V(0,1,0);npcCollider.height=2;npcCollider.radius=.45f;
            shopkeeper.AddComponent<CloverShopkeeper>().rewardVisual=reward;
            var pond=new ArtMesh();pond.Sphere(V(5,.06f,2),V(3.5f,.065f,4.4f),ArtMesh.Hex("69BCC6"),segments:64,rings:6);MeshObject("PondSurface",pond);
            var water=new ArtMesh();
            for(int i=0;i<45;i++){float x=Rand(-3,3),z=Rand(-4,4);if(x*x/9+z*z/16>1)continue;water.Sphere(V(5+x,.13f,2+z),V(Rand(.06f,.19f),.008f,.018f),ArtMesh.Hex("BAE2DA"),segments:8,rings:4);}
            MeshObject("WaterHighlights",water);
            for(int i=0;i<28;i++){float t=i*Mathf.PI*2/28;Place("RockMoss",V(5+Mathf.Cos(t)*3.55f,.06f,2+Mathf.Sin(t)*4.4f),Rand(0,360),Rand(.6f,1),root);}
            Place("Bridge",V(5,.04f,2),0,parent:root);
            for(int i=0;i<8;i++)Place("Lily",V(5+Rand(-2.8f,2.8f),.12f,2+Rand(-3.7f,3.7f)),Rand(0,360),Rand(.7f,1.1f),root);
            // A continuous main path, with a cottage branch and bridge approach.
            for(int i=0;i<27;i++){float z=-9+i*.68f;float x=-1.7f+Mathf.Sin(z*.32f)*.7f;for(int j=0;j<2;j++)Place("SteppingStone",V(x+j*.85f,.08f,z+Rand(-.12f,.12f)),Rand(0,360),Rand(.8f,1.1f),root);}
            for(int i=0;i<6;i++)Place("SteppingStone",V(-2.3f-i*.55f,.09f,.6f),Rand(0,180),1,root);
            for(int i=0;i<8;i++)Place("SteppingStone",V(.1f+i*.66f,.1f,-1.1f-i*.04f),Rand(0,180),.9f,root);
            Place("Bench",V(-3.2f,.08f,-.7f),-18,parent:root);Place("Bench",V(2,.08f,5.8f),-55,parent:root);
            foreach(var p in new[]{V(-7.1f,0,-.5f),V(-4.9f,0,-.9f),V(7.9f,0,7.3f),V(5.9f,0,7.4f),V(-6.8f,0,6)})Place("Fence",p,parent:root);
            Place("ProduceCrate",V(-3.4f,.08f,1),-15,parent:root);Place("Barrel",V(-7.3f,.08f,1.3f),parent:root);
            var treePoints=new[]{V(-9,0,4),V(-7.8f,0,9),V(-4.8f,0,11),V(5,0,11),V(9,0,8),V(11,0,5),V(-9,0,-3),V(-1,0,15),V(7,0,15),V(-11,0,13)};
            for(int i=0;i<treePoints.Length;i++)Place(i%3==0?"TreeBlossom":"TreeGreen",treePoints[i],Rand(0,360),Rand(.9f,1.3f),root);
            // Larger background masses retain a soft enclosing valley silhouette.
            var hills=new ArtMesh();
            for(int i=0;i<9;i++)hills.Sphere(V(-15+i*4,-.3f,17+Rand(-1,2)),V(3.8f,Rand(1.6f,3),4),Color.Lerp(Grass,LeafGreen,.25f),segments:16,rings:8);
            MeshObject("BackgroundHills",hills);
            var meadow=new ArtMesh();
            meadow.Sphere(V(22,-1.05f,8),V(16,1.05f,13),Grass,segments:48,rings:12);
            meadow.Sphere(V(12,-.75f,3),V(8,.75f,8),Grass,segments:28,rings:10);
            var meadowGround=MeshObject("MeadowGround",meadow);Collision(meadowGround,V(20,-.15f,7),V(30,.5f,22));
            for(int i=0;i<16;i++)Place("SteppingStone",V(6.2f+i*1.05f,.1f,-.4f+i*.55f),Rand(0,180),Rand(.85f,1.05f),root);
            Place("Cottage",V(24,.05f,11),24,parent:root);
            Place("Bench",V(20.5f,.08f,8.2f),110,parent:root);
            Place("ProduceCrate",V(26.2f,.08f,9.4f),20,parent:root);Place("Barrel",V(27f,.08f,10.6f),parent:root);
            foreach(var p in new[]{V(18.5f,0,13.5f),V(28.5f,0,13.2f),V(29.2f,0,6.5f)})Place("Fence",p,parent:root);
            foreach(var p in new[]{V(16,0,12),V(29,0,12),V(27,0,3),V(15,0,-1)})Place(p.x>24?"TreeBlossom":"TreeGreen",p,Rand(0,360),Rand(.95f,1.25f),root);
            foreach(var center in new[]{V(21,0,6.2f),V(25.5f,0,8.4f)})
            for(int i=0;i<4;i++)Place(i%2==0?"FlowersWhite":"FlowersLavender",center+V(i*.42f,.08f,Mathf.Sin(i)*.3f),Rand(0,360),.85f,root);
            for(int i=0;i<95;i++)
            {
                float x=Rand(-10,10),z=Rand(-7,12);float pathX=-1.3f+Mathf.Sin(z*.32f)*.7f;
                if(Mathf.Abs(x-pathX)<1.4f || (x-5)*(x-5)/17+(z-2)*(z-2)/25<1 || (x<-2.8f&&x>-7.4f&&z>.6f&&z<5.5f) || (Mathf.Abs(x)<2.7f&&z>5.8f))continue;
                string name=i%5==0?"BushRose":i%5==1?"BushWhite":i%5==2?"FlowersLavender":i%5==3?"FlowersWhite":"FlowersRose";
                Place(name,V(x,.08f,z),Rand(0,360),Rand(.65f,1.2f),root);
                Place("GrassClump",V(x+.35f,.06f,z-.3f),Rand(0,360),Rand(.7f,1.1f),root);
            }
            // Deliberately composed flower beds around the two facades.
            foreach(var center in new[]{V(-7,0,1),V(-3,0,3),V(-2.2f,0,7),V(2.6f,0,7.3f),V(-5.2f,0,-1.5f)})
            for(int i=0;i<4;i++)Place(i%2==0?"BushRose":"BushWhite",center+V(i*.48f,.08f,Mathf.Sin(i)*.35f),Rand(0,360),.8f,root);
            var sun=new GameObject("Warm afternoon sun").AddComponent<Light>();sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(46,-35,0);sun.color=new Color(1,.94f,.82f);sun.intensity=1.3f;sun.shadows=LightShadows.Soft;sun.shadowBias=.04f;sun.shadowNormalBias=.3f;
            RenderSettings.sun=sun;RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=ArtMesh.Hex("CDE3EA");RenderSettings.ambientEquatorColor=ArtMesh.Hex("D9D5C0");RenderSettings.ambientGroundColor=ArtMesh.Hex("A5A581");
            RenderSettings.fog=true;RenderSettings.fogColor=ArtMesh.Hex("CAE4DC");RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=40;RenderSettings.fogEndDistance=85;
            var cam=new GameObject("Village Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.transform.position=V(10,8,-17);cam.transform.LookAt(V(0,1.7f,3));cam.orthographic=true;cam.orthographicSize=9.4f;cam.nearClipPlane=.1f;cam.farClipPlane=100;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=ArtMesh.Hex("CEE7E3");cam.allowHDR=false;cam.allowMSAA=true;cam.AdditionalCameraData().renderPostProcessing=false;
            cam.gameObject.AddComponent<CloverCameraFollow>().target=player.transform;
            cam.gameObject.AddComponent<AudioListener>();
            var interfaceRoot=new GameObject("Clover Village Interface");interfaceRoot.AddComponent<CloverVillageHUD>();interfaceRoot.AddComponent<CloverPauseMenu>();interfaceRoot.AddComponent<CloverPhoneChrome>();
            CloverVillageContent.PlaceIfMissing();
            QualitySettings.SetQualityLevel(0,true);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),ScenePath);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        }
        [MenuItem("Project Clover/Art/Capture Village Previews")]
        public static void Capture()
        {
            EditorSceneManager.OpenScene(ScenePath);var camera=Camera.main;
            string output=Environment.GetEnvironmentVariable("CLOVER_PREVIEW_DIR");if(string.IsNullOrWhiteSpace(output))output="Artifacts/Previews";Directory.CreateDirectory(output);
            Shot(camera,Path.Combine(output,"clover-village.png"),1600,1100);
            camera.transform.position=V(2,3.2f,-8.5f);camera.transform.LookAt(V(-1,1.5f,-3.5f));camera.orthographicSize=2.15f;
            Shot(camera,Path.Combine(output,"clover-rabbit.png"),1000,1100);
            camera.transform.position=V(0,4,-6);camera.transform.LookAt(V(-5,2,3));camera.orthographicSize=4.8f;
            Shot(camera,Path.Combine(output,"clover-cottage.png"),1200,1000);
            Debug.Log("CLOVER_PREVIEWS_OK");
        }
        static void Shot(Camera camera,string path,int width,int height)
        {
            var rt=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32){antiAliasing=4};camera.targetTexture=rt;camera.Render();
            var prior=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(width,height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());RenderTexture.active=prior;camera.targetTexture=null;UnityEngine.Object.DestroyImmediate(image);rt.Release();UnityEngine.Object.DestroyImmediate(rt);
        }
        [MenuItem("Project Clover/Art/Integrate Blender Rabbit")]
        public static void IntegrateRabbit()
        {
            string path=$"{Root}/Models/CloverRabbit.fbx";
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(ModelImporter)AssetImporter.GetAtPath(path);
            importer.animationType=ModelImporterAnimationType.Generic;
            importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importCameras=false;importer.importLights=false;importer.importBlendShapes=true;
            importer.importNormals=ModelImporterNormals.Import;
            importer.materialImportMode=ModelImporterMaterialImportMode.None;
            var takes=importer.defaultClipAnimations;
            foreach(var take in takes){take.name=take.name.Split('|').Last();take.loopTime=take.name=="Idle"||take.name=="Walk"||take.name=="Run";}
            importer.clipAnimations=takes;importer.SaveAndReimport();
            var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var go=(GameObject)PrefabUtility.InstantiatePrefab(model);go.name="Clover Rabbit";
            foreach(var renderer in go.GetComponentsInChildren<Renderer>())renderer.sharedMaterials=Enumerable.Repeat(AssetDatabase.LoadAssetAtPath<Material>($"{Root}/Materials/Storybook.mat"),renderer.sharedMaterials.Length).ToArray();
            string ctrlPath=$"{Root}/Animations/Rabbit.controller";
            var controller=AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(ctrlPath);
            if(!controller)controller=UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
            if(controller.layers.Length==0)controller.AddLayer("Base Layer");
            var machine=controller.layers[0].stateMachine;
            foreach(var state in machine.states)machine.RemoveState(state.state);
            var clips=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")).ToArray();
            foreach(var clip in clips){var state=machine.AddState(clip.name);state.motion=clip;if(clip.name=="Idle")machine.defaultState=state;}
            EditorUtility.SetDirty(machine);EditorUtility.SetDirty(controller);AssetDatabase.SaveAssets();
            var animator=go.GetComponent<Animator>();if(!animator)animator=go.AddComponent<Animator>();animator.runtimeAnimatorController=controller;animator.applyRootMotion=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            var collider=go.AddComponent<CapsuleCollider>();collider.center=V(0,1.1f,0);collider.height=2.2f;collider.radius=.4f;collider.enabled=false;
            var character=go.AddComponent<CharacterController>();character.center=V(0,1.1f,0);character.height=2.2f;character.radius=.4f;character.stepOffset=.22f;
            go.AddComponent<CloverPlayerController>();
            PrefabUtility.SaveAsPrefabAsset(go,$"{Root}/Prefabs/RabbitRigged.prefab");UnityEngine.Object.DestroyImmediate(go);
            EditorSceneManager.OpenScene(ScenePath);
            var old=UnityEngine.Object.FindObjectsByType<CapsuleCollider>(FindObjectsSortMode.None).Select(c=>c.gameObject).FirstOrDefault(g=>PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(g).Contains("Rabbit"));if(!old)throw new InvalidOperationException("Rabbit instance missing in village scene.");
            var position=old.transform.position;var rotation=old.transform.rotation;var parent=old.transform.parent;
            UnityEngine.Object.DestroyImmediate(old);
            var replacement=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Root}/Prefabs/RabbitRigged.prefab"));replacement.transform.SetParent(parent);replacement.transform.SetPositionAndRotation(position,rotation);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());AssetDatabase.SaveAssets();
            Debug.Log("CLOVER_RABBIT_INTEGRATED: "+string.Join(", ",clips.Select(c=>c.name)));
        }
        public static void LogRabbitAnimationBindings()
        {
            string path=$"{Root}/Models/CloverRabbit.fbx";
            foreach(var clip in AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")))
            {
                var bindings=AnimationUtility.GetCurveBindings(clip);
                Debug.Log($"CLOVER_CLIP {clip.name} {clip.length:F3}s bindings={bindings.Length}: "+string.Join(" | ",bindings.Take(12).Select(b=>$"{b.path}:{b.propertyName}")));
                if(clip.name=="Walk")foreach(var binding in bindings.Where(b=>b.path.EndsWith("Foot.L")&&b.propertyName.Contains("Rotation")))
                {
                    var curve=AnimationUtility.GetEditorCurve(clip,binding);Debug.Log($"CLOVER_WALK_CURVE {binding.path}:{binding.propertyName} keys={curve.length} range={curve.keys.Min(k=>k.value):F4}..{curve.keys.Max(k=>k.value):F4}");
                }
            }
        }
        [Serializable] public class SourcePart { public string name; public Vector3[] vertices; public Vector3[] normals; public Color[] colors; public int[] triangles; }
        [Serializable] public class SourceModel { public SourcePart[] parts; }
        static void ExportRabbitSource()
        {
            var root=UnityEngine.Object.Instantiate(assets["Rabbit"]);
            var data=new SourceModel{parts=root.GetComponentsInChildren<MeshFilter>().Select(f=>new SourcePart{
                name=f.sharedMesh.name,
                vertices=f.sharedMesh.vertices.Select(p=>f.transform.TransformPoint(p)).ToArray(),
                normals=f.sharedMesh.normals.Select(n=>f.transform.TransformDirection(n)).ToArray(),
                colors=f.sharedMesh.colors,triangles=f.sharedMesh.triangles}).ToArray()};
            Directory.CreateDirectory("ArtSource/Rabbit");File.WriteAllText("ArtSource/Rabbit/rabbit-mesh.json",JsonUtility.ToJson(data));UnityEngine.Object.DestroyImmediate(root);
        }
        static UniversalAdditionalCameraData AdditionalCameraData(this Camera camera)=>camera.GetUniversalAdditionalCameraData();
    }
}
